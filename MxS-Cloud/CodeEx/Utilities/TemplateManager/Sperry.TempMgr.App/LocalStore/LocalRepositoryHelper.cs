using Sperry.TempMgr.App;
using Sperry.TempMgr.App.Utilities;
using MaxSurvey.Core.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using MaxSurvey.Client.Infrastructure.Utilities.Interface;
using Newtonsoft.Json;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Infrastructure.Models.Odisseus;
using Formatting = Newtonsoft.Json.Formatting;
using MaxSurvey.Client.Infrastructure.Utilities;
using MaxSurvey.Client.Infrastructure;

namespace Sperry.TempMgr.App.LocalStore
{
    public class LocalRepositoryHelper : ILocalRepositoryHelper
    {
        private readonly string _localRepoFolder =
            Environment.GetFolderPath(System.Environment.SpecialFolder.CommonApplicationData) +
            "\\Halliburton\\MaxSurvey\\LocalStore\\";

        JsonSerializerSettings _settings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Serialize,
            PreserveReferencesHandling = PreserveReferencesHandling.Objects
        };

        private readonly ILocalFileHelper _localFileHelper;

        private readonly string _localToolCodeRepoFolder =
            Environment.GetFolderPath(System.Environment.SpecialFolder.CommonApplicationData) + OdisseusToolCodeConstants.ToolCodeFilesPath;

        private void CheckFolder(string folder)
        {
            if (Directory.Exists(folder))
            {
                return;
            }
            Directory.CreateDirectory(folder);
        }


        public LocalRepositoryHelper()
        {
            CheckFolder(_localRepoFolder);
            _localFileHelper = new LocalFileHelper();
        }

        public LocalRepositoryHelper(ILocalFileHelper localFileHelper)
        {
            _localFileHelper = localFileHelper;
        }

        public void DeleteLocalWell(string wellName)
        {
            var fileLocation = GetWellFileLocation(wellName.ToString());
            _localFileHelper.DeleteFile(fileLocation);
        }

        private void DeleteLocalObs(string wellName)
        {
            var fileLocation = GetObsFileLocation(wellName.ToString());
            _localFileHelper.DeleteFile(fileLocation);
        }

        public string PersistWellToLocalFile(Well dataToPersist)
        {
            DeleteExistingLocalWell(dataToPersist);
            WriteObs(dataToPersist, _settings);
            return WriteWell(dataToPersist, _settings);
        }

        private string WriteWell(Well dataToPersist, JsonSerializerSettings settings)
        {
            dataToPersist.ResetState();
            var fileLocation = GetWellSaveFileLocation(dataToPersist.Name + "_" + dataToPersist.Id.ToString());
            var data = JsonConvert.SerializeObject(dataToPersist, Formatting.Indented, settings);
            File.WriteAllText(fileLocation, data);
            return fileLocation;
        }

        private string WriteObs(Well dataToPersist, JsonSerializerSettings settings)
        {
            if (dataToPersist.Observatories != null && dataToPersist.Observatories.Any())
            {
                var fileLocation = GetObsSaveFileLocation(dataToPersist.Name + "_" + dataToPersist.Id.ToString());
                var data = JsonConvert.SerializeObject(dataToPersist.Observatories, Formatting.Indented, settings);
                File.WriteAllText(fileLocation, data);
                return fileLocation;
            }
            return "";
        }

        private void DeleteExistingLocalWell(Well dataToPersist)
        {
            if (!string.IsNullOrEmpty(GetWellFileLocation(dataToPersist.Id.ToString())))
            {
                DeleteLocalWell("_" + dataToPersist.Id);
            }

            if (!string.IsNullOrEmpty(GetObsFileLocation(dataToPersist.Id.ToString())))
            {
                DeleteLocalObs("_" + dataToPersist.Id);
            }
        }

        private string ReplaceSpecialCharacters(string inputName)
        {
            string newString = inputName.Replace("\\", "_");

            newString = newString.Replace("/", "_");
            newString = newString.Replace(":", "_");
            newString = newString.Replace("*", "_");
            newString = newString.Replace("?", "_");
            newString = newString.Replace("<", "_");
            newString = newString.Replace(">", "_");
            newString = newString.Replace(".", "_");
            newString = newString.Replace("|", "_");
            newString = newString.Replace(",", "_");
            newString = newString.Replace("'", "_");
            newString = newString.Replace("`", "_");
            newString = newString.Replace("\"", "_");

            return newString;
        }

        private string GetWellSaveFileLocation(string fileName)
        {
            return Path.Combine(_localRepoFolder, ReplaceSpecialCharacters(fileName)) + ".Json";
        }

        private string GetObsSaveFileLocation(string fileName)
        {
            return Path.Combine(_localRepoFolder, ReplaceSpecialCharacters(fileName)) + ".Obs";
        }

        private string GetWellFileLocation(string fileName)
        {
            string[] files = Directory.GetFiles(_localRepoFolder, "*" + ReplaceSpecialCharacters(fileName) + "*.Json");
            if (files != null && files.Length > 0)
                return files[0];
            else
                return "";
        }

        private string GetObsFileLocation(string fileName)
        {
            string[] files = Directory.GetFiles(_localRepoFolder, "*" + ReplaceSpecialCharacters(fileName) + "*.Obs");
            if (files != null && files.Length > 0)
                return files[0];
            else
                return "";
        }

        public Well ReadWellFromFile(Guid id)
        {
            var wellFileName = GetWellFileLocation(id.ToString());
            return ReadWellFromFile(wellFileName);
        }

        private Well ReadWellFromFile(string wellFileName)
        {
            try
            {
                var data = File.ReadAllText(wellFileName);
                Well offlineWell = JsonConvert.DeserializeObject<Well>(data);
                PopulateObservatoryData(wellFileName, ref offlineWell);
                offlineWell.Locked = true;
                offlineWell.LockedBy = Global.User.EmailId;
                return offlineWell;
            }
            catch (Exception ex)
            {
                //Current requirement is to ignore all the invalid offline wells
            }
            return null;
        }

        private void PopulateObservatoryData(string wellFileName, ref Well offlineWell)
        {
            var obsFileName = wellFileName.Replace(".Json", ".Obs");
            if (File.Exists(obsFileName))
            {
                var obsData = File.ReadAllText(obsFileName);
                Dictionary<Guid, List<ObservatoryReading>> observatories = JsonConvert.DeserializeObject<Dictionary<Guid, List<ObservatoryReading>>>(obsData);
                foreach (Guid stationId in observatories.Keys)
                {
                    if (!offlineWell.Observatories.ContainsKey(stationId))
                    {
                        offlineWell.Observatories.Add(stationId, observatories[stationId]);
                    }
                }
            }
        }

        public List<Well> ReadAllWellSummaries()
        {
            var files = Directory.GetFiles(_localRepoFolder, "*.Json");
            //default should order by well name
            return files.Select(DeserializeWell).Where(well => well != null)
                    .OrderBy(well => well.Name)
                    .ToList();
        }

        private Well DeserializeWell(string fileName)
        {
            return !_localFileHelper.IsDataFileExists(fileName) ? null : ReadWellFromFile(fileName);
        }

        public List<OdisseusToolCode> ReadAllToolCodeFiles()
        {
            if (Directory.Exists(_localToolCodeRepoFolder))
            {

                var files = Directory.GetFiles(_localToolCodeRepoFolder, "*.xml");
                //default should order by file name
                return files.Select(DeserializeToolCode).Where(toolCode => toolCode != null).OrderBy(toolCodeFile => toolCodeFile.FileName).ToList();
            }
            else
            {
                return null;
            }
        }

        private OdisseusToolCode DeserializeToolCode(string filePath)
        {
            return !_localFileHelper.IsDataFileExists(filePath) ? null : ReadToolCodeFromFile(filePath);
        }

        private OdisseusToolCode ReadToolCodeFromFile(string toolCodeFilePath)
        {

            OdisseusToolCode offlineToolCode = new OdisseusToolCode();
            offlineToolCode.FilePath = toolCodeFilePath;
            string fileName = Path.GetFileNameWithoutExtension(toolCodeFilePath);
            var actualFileName = Regex.Split(fileName, @"__");
            offlineToolCode.FileName = actualFileName[0];
            Guid fileId;
            if (Guid.TryParse(actualFileName[1], out fileId))
            {
                offlineToolCode.Id = fileId;
            }
               
            return offlineToolCode;
        }


        private List<OdisseusToolCodeParams> PopulateToolCodeParamaters(string filePath)
        {
            List<OdisseusToolCodeParams> odisseusToolCodeFileParams = null;
            if (!string.IsNullOrEmpty(filePath))
            {
                XmlSerializer deserializer = new XmlSerializer(typeof(OdisseusToolCodes));
                using (StreamReader reader = new StreamReader(filePath))
                {
                    odisseusToolCodeFileParams = PopulateToolCodeParamaters((OdisseusToolCodes)deserializer.Deserialize(reader));
                }
            }
            return odisseusToolCodeFileParams;
        }

        private List<OdisseusToolCodeParams> PopulateToolCodeParamaters(OdisseusToolCodes odisseusToolCodes)
        {
            List<OdisseusToolCodeParams> odisseusToolCodesList = new List<OdisseusToolCodeParams>();
            if ((odisseusToolCodes.ToolCode != null))
            {
                foreach (var toolCode in odisseusToolCodes.ToolCode)
                {
                    OdisseusToolCodeParams toolCodeParams = new OdisseusToolCodeParams(toolCode);
                    odisseusToolCodesList.Add(toolCodeParams);
                }
            }
            return odisseusToolCodesList;
        }

       
        public List<OdisseusToolCodeParams> GetAllToolCodeParamsByToolCodeId(Guid toolCodeId)
        {
            var filePath = Directory.GetFiles(_localToolCodeRepoFolder, "*.xml", SearchOption.AllDirectories)
                .Where(s => s.EndsWith(toolCodeId.ToString() + ".xml"));
            return !_localFileHelper.IsDataFileExists(filePath.FirstOrDefault()) ? null : PopulateToolCodeParamaters(filePath.FirstOrDefault());
        }
    }
}
