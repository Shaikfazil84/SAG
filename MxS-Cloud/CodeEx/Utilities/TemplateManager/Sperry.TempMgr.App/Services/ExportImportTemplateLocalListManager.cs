using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Interfaces;
using Microsoft.Practices.Prism.Events;
using MaxSurvey.Core.Infrastructure.Events;
using MaxSurvey.Core.Infrastructure.Extensions;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models.Template;
using System.Windows.Shapes;

using IOFile = System.IO.File;
using IOPath = System.IO.Path;
using System.Windows;

namespace Sperry.TempMgr.App.Services
{
    [Export(typeof(IExportImportTemplateLocalListManager))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class ExportImportTemplateLocalListManager : IExportImportTemplateLocalListManager
    {

        private readonly IEventAggregator _eventAggregator;
        private object _lock = new object();

        [ImportingConstructor]
        public ExportImportTemplateLocalListManager(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            //Console.WriteLine("ExportImportTemplateLocalListManager instance created");
            
        }

        #region PublicMethods

        public List<TemplateDisplayInformation> GetTemplatesDisplayInformation(TemplateType templateType)
        {
            //Console.WriteLine("ExportImportLocalManager::GetTemplatesDisplayInformation()::template type::"+ templateType);
            lock (_lock)
            {
                return GetTemplates(templateType, GetWellTemplatePathName(templateType));
            }
        }

        public TemplateConfigurationResponse SaveTemplate<T>(T template, TemplateType templateType) where T : TemplateConfigurationBase
        {
            lock (_lock)
            {
                if (template.Id == Guid.Empty)
                {
                    template.Id = Guid.NewGuid();
                }
                bool isSuccess = SaveTemplateFile(template, templateType);
                if (isSuccess)
                {
                    _eventAggregator.GetEvent<LocalExportImportTemplateListChangeEvent>().Publish(templateType);
                }
                return new TemplateConfigurationResponse { Succeeded = isSuccess, TemplateId = template.Id };
            }
        }

        public TemplateConfigurationResponse DeleteTemplate(TemplateDisplayInformation template, TemplateType templateType)
        {
            lock (_lock)
            {
                var response = new TemplateConfigurationResponse { Succeeded = false };
                if (template == null)
                {
                    response.errMsg = "Failed to delete template. The template is NULL.";
                    return response;
                }

                string filePath = string.Format(TemplateConstant.FileFormat, GetWellTemplatePathName(templateType), template.TemplateName, GetTemplateExtention(templateType));
                if (!IOFile.Exists(filePath))
                {
                    response.errMsg = "Failed to delete template. This Template is not available.";
                    return response;
                }

                IOFile.Delete(filePath);
                response.Succeeded = true;
                response.TemplateId = template.Id;
                _eventAggregator.GetEvent<LocalExportImportTemplateListChangeEvent>().Publish(templateType);
                return response;
            }
        }

        public string GetTemplateExtention(TemplateType templateType)
        {
            lock (_lock)
            {
                if (TemplateType.Import == templateType)
                {
                    return TemplateConstant.ImportFileExtension;
                }
                else
                {
                    return TemplateConstant.ExportFileExtension;
                }
            }
        }

        public bool IsTemplateNameSameAsDefaultTemplateName(string templateName, TemplateType templateType)
        {
            lock (_lock)
            {
                List<TemplateDisplayInformation> templates = GetTemplatesDisplayInformation(templateType);
                if (templates.Exists(x => x.TemplateName.Equals(templateName)) && templates.Find(x => x.TemplateName.Equals(templateName)).IsDefault)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool IsValidTemplateName(string filename, ref string errorMessage)
        {
            lock (_lock)
            {
                errorMessage = "";
                if (string.IsNullOrEmpty(filename))
                {
                    errorMessage = TemplateConstant.TemplateNameEmptyValidationMessage;
                    return false;
                }
                if (!Regex.IsMatch(filename, TemplateConstant.AlphaNumericCharacters))
                {
                    errorMessage = TemplateConstant.TemplateNameValidationMessage;
                    return false;
                }
                return true;
            }
        }

        public bool IsTemplateNameExists(string templateName, TemplateType templateType)
        {
            lock (_lock)
            {
                List<TemplateDisplayInformation> templates = GetTemplatesDisplayInformation(templateType);
                if (templates.Exists(x => x.TemplateName.Equals(templateName, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public List<string> GetAvailableTemplateNames(TemplateType templateType)
        {
            lock (_lock)
            {
                List<string> templateNames = new List<string>();
                string exportTemplateFolder = GetWellTemplatePathName(templateType);
                string[] templateFilePaths = GetTemplateFilePaths(exportTemplateFolder, templateType);
                for (int i = 0; i < templateFilePaths.Length; i++)
                {
                    templateNames.Add(IOPath.GetFileNameWithoutExtension(templateFilePaths[i]));
                }
                return templateNames;
            }
        }

        public T GetTemplateConfiguration<T>(string templateName, TemplateType templateType) where T : TemplateConfigurationBase
        {
            lock (_lock)
            {
                return GetTemplate<T>(templateType, GetWellTemplatePathName(templateType), templateName);
            }
        }

        #endregion PublicMethods

        #region SupportMethods

        private string[] GetTemplateFilePaths(string filePath, TemplateType templateType)
        {
            //Console.WriteLine("ExportImportListManager::GetTemplateFilePaths()::filePath::" + filePath);
            //Console.WriteLine("ExportImportListManager::GetTemplateFilePaths()::templateType::" + templateType);
            if (templateType == TemplateType.Import)
            {
                var files = Directory.GetFiles(filePath, TemplateConstant.ScaleSign + TemplateConstant.ImportFileExtension, SearchOption.AllDirectories);
                return GetFilesWithoutGuid(files, TemplateConstant.ImportFileExtension);
            }
            else
            {
                var files = Directory.GetFiles(filePath, TemplateConstant.ScaleSign + TemplateConstant.ExportFileExtension, SearchOption.AllDirectories);
                //Console.WriteLine("ExportImportTemplateListManager::GetTemplateFilePaths()::files count::" + files.Length);
                return GetFilesWithoutGuid(files, TemplateConstant.ExportFileExtension);
            }
        }

        private string[] GetFilesWithoutGuid(string[] files, string extension)
        {
            //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::files length::" + files.Length);
            //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::files extension::" + extension);
            string[] filePaths = new string[files.Length];
            int index = 0;
            try
            {
                foreach (var file in files)
                {
                    var filepath = file;
                    var fileName = IOPath.GetFileNameWithoutExtension(file);
                    //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::filePath::" + filepath);
                    //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::fileName::" + fileName);
                    string pattern = @"([a-z0-9]{8}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{4}[-][a-z0-9]{12})";
                    var match = Regex.Match(fileName, pattern);
                    if (match.Success)
                    {
                        //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::match found:");
                        string newValue = fileName.Substring(0, match.Index - 1);
                        //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::newName:"+ newValue);
                        var fileValues = filepath.Split('\\');
                        fileValues[fileValues.Length - 1] = string.Format("{0}{1}",newValue , extension);
                        string newfilepath = string.Join("\\", fileValues);
                        //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::new FilePath:"+ newfilepath);
                        if (!IOFile.Exists(newfilepath))
                        {
                            IOFile.Move(filepath, newfilepath);
                            IOFile.Delete(filepath);
                            filepath = newfilepath;
                            filePaths[index++] = filepath;
                            //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::file moving from :" + filepath + " to " + newfilepath);
                        }
                    }
                    else
                        filePaths[index++] = filepath;

                }
                // Remove empty or null arrays from filePaths[]
                filePaths = filePaths.Where(x => !string.IsNullOrEmpty(x)).ToArray();

            }
            catch { }
            //Console.WriteLine("ExportImportTemplateListManager::GetFilesWithoutGuid()::filePaths Array::" + filePaths.Length);
           return filePaths;
        }

        private List<TemplateDisplayInformation> GetTemplates(TemplateType templateType, string wellTemplatePath)
        {
            List<TemplateDisplayInformation> templates = new List<TemplateDisplayInformation>();
            CreateIfFolderNotExist(wellTemplatePath);

            //Console.WriteLine("ExportImportLocalManager::GetTemplates()::Template type::" + templateType);
            //Console.WriteLine("ExportImportLocalManager::GetTemplates()::Template Path::" + wellTemplatePath);

            string[] paths = GetTemplateFilePaths(wellTemplatePath, templateType);
            //Console.WriteLine("ExportImportLocalManager::GetTemplates()::paths count::" + paths.Length);

            for (int i = 0; i < paths.Length; i++)
            {
                //Console.WriteLine("ExportImportLocalManager::GetTemplates()::pathInfo::" + paths[i]);
                var template = LoadFile<TemplateConfigurationBase>(paths[i]);
                //Console.WriteLine("ExportImportLocalManager::GetTemplates()::templateInfo::" + template.Description);
                
                if (CheckTemplateValid(template, templateType))
                {
                    templates.Add(new TemplateDisplayInformation()
                    {
                        Description = template.Description,
                        Id = template.Id,
                        ImportFileName = template.ImportFileName,
                        TemplateName = template.TemplateName,
                        IsDefault = template.IsDefault,
                        TemplateType = templateType
                    });
                }
            }
            return templates.OrderBy(o => o.TemplateName).Distinct().ToList();
        }

        private T GetTemplate<T>(TemplateType templateType, string wellTemplatePath, string fileName) where T : TemplateConfigurationBase
        {
            var templates = new List<T>();
            CreateIfFolderNotExist(wellTemplatePath);
            string[] paths = GetTemplateFilePaths(wellTemplatePath, templateType);
            for (int i = 0; i < paths.Length; i++)
            {
                if (IOPath.GetFileNameWithoutExtension(paths[i]).Equals(fileName))
                {
                    var template = LoadFile<T>(paths[i]);
                    if (CheckTemplateValid(template, templateType))
                    {
                        template.TemplateType = templateType;
                        return template;
                    }
                }
            }
            return null;
        }

        private bool CheckTemplateValid<T>(T template, TemplateType templateType)
        {
            //Console.WriteLine("ExpImpLocalMgr::CheckTemplateValid()::templateType:"+ templateType);
            if (templateType == TemplateType.Export)
            {
                //Console.WriteLine("ExpImpLocalMgr::CheckTemplateValid()::trying to checkForExportTemp:");
                return CheckForExportTemplate(template as ExportTemplateConfiguration);
            }
            else
            {
                //Console.WriteLine("ExpImpLocalMgr::CheckTemplateValid()::trying to checkForImportTemp:");
                return CheckForImportTemplate(template as ImportTemplateConfiguration);
            }
        }

        private bool CheckForExportTemplate(ExportTemplateConfiguration template)
        {
            if (template == null || template.Id == Guid.Empty || string.IsNullOrEmpty(template.TemplateName) ||
                string.IsNullOrEmpty(template.TemplateContent))
            {
                //Console.WriteLine("ExpImpLocalMgr::CheckForExportTemplate()::returning false for:" + template.TemplateName);
                //Console.WriteLine("ExpImpLocalMgr::CheckForExportTemplate()::template content:" + template?.TemplateContent);
                return false;
            }
            return true;
        }

        private bool CheckForImportTemplate(ImportTemplateConfiguration template)
        {
            if (template == null || template.Id == Guid.Empty || string.IsNullOrEmpty(template.TemplateName))
            {
                return false;
            }
            return true;
        }


        private void CreateIfFolderNotExist(string path)
        {
           
            if (!Directory.Exists(path))
            {
               //Console.WriteLine("ExpImpLocalManager::CreateIfFolderNotExist()::creating directory::"+path);
               Directory.CreateDirectory(path);
            }
        }

        private void CopyDirectory(string sourcePath, string destPath)
        {
            if (!Directory.Exists(destPath))
            {
                Directory.CreateDirectory(destPath);
            }

            foreach (string file in Directory.GetFiles(sourcePath))
            {
                string dest = IOPath.Combine(destPath, IOPath.GetFileName(file));
                IOFile.Copy(file, dest);
            }

            foreach (string folder in Directory.GetDirectories(sourcePath))
            {
                string dest = IOPath.Combine(destPath, IOPath.GetFileName(folder));
                CopyDirectory(folder, dest);
            }
        }

        private string GetWellTemplatePathName(TemplateType templateType)
        {
            //Console.WriteLine("ExportImportLocalManager::GetWellTemplatePathName()::template type::" + templateType);
            string filePath;
            if (templateType == TemplateType.Export)
            {
                filePath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + TemplateConstant.ExportTemplateConfigurationPath;
            }
            else
            {
                filePath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + TemplateConstant.ImportTemplateConfigurationPath;
            }
            //Console.WriteLine("ExportImportTemplateLocalListManager::GetWellTemplatePathName()::filePath::" + filePath);
            CreateIfFolderNotExist(filePath);
            return filePath;
        }

        private T LoadFile<T>(string fileName) where T : class
        {
            //Console.WriteLine("ExportImportLocalManager::LoadFile()::fileName::" + fileName);
            var returnValue = default(T);
            if (!IOFile.Exists(fileName))
            {
                //return returnValue;
                //Console.WriteLine("ExportImportLocalManager::LoadFile()::no fileExists::" + fileName + " returning "  + returnValue);
                return returnValue;
            }
            using (var stream = IOFile.Open(fileName, FileMode.Open))
            {
                var tips = string.Format("{0} is empty or invalid.", IOPath.GetFileName(fileName));
                 //Console.WriteLine("ExportImportLocalManager::LoadFile()::trying to open the file::" + tips);
                 returnValue = DeserializeItem<T>(stream, tips);
                //Console.WriteLine("ExportImportLocalManager::LoadFile()::return Value::" + returnValue);
                return returnValue;
            }
        }

        private T DeserializeItem<T>(Stream stream, string tips) where T : class
        {
            return stream.Deserialize<T>(tips);
        }

        private bool SaveTemplateFile<T>(T template, TemplateType templateType) where T : TemplateConfigurationBase
        {
            CreateIfFolderNotExist(GetWellTemplatePathName(templateType));
            string fileName = string.Format(TemplateConstant.FileFormat,
                GetWellTemplatePathName(templateType),
                template.TemplateName,
                GetTemplateExtention(templateType));
            try
            {
                using (var stream = IOFile.Create(fileName))
                {
                    template.Serialize(stream);
                }
                return true;
            }
            catch (Exception ex)
            {
                string message = "SaveTemplate failed. " + ex.Message;
                throw new Exception(message);
            }
        }

        #endregion SupportMethods
    }
}
