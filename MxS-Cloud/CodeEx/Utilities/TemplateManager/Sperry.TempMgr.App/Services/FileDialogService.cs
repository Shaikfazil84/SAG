using System;
using System.ComponentModel.Composition;
using System.Windows.Forms;
using MaxSurvey.Client.Common.Interfaces;
using MaxSurvey.Core.Common.Interfaces;

namespace Sperry.TempMgr.App.Services
{
    [Export("TempFileDialogService", typeof(IFileDialogService)), PartCreationPolicy(CreationPolicy.NonShared)]

    //[Export("TempBusyIndicatorService", typeof(IBusyIndicatorService))]
    internal class FileDialogService : IFileDialogService
    {
        private static readonly string Title = "Select a folder";

        public FileDialogService()
        {
         #if DEBUG
            //Console.WriteLine("FileDialogService: Default constructor invoked");
          #endif
        }

        public string ShowFolderDialog(string defaultFolder = "", bool showNewFolderButton = true)
        {
            var envFolder = Environment.CurrentDirectory;
            try
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    dialog.Description = Title;
                    dialog.ShowNewFolderButton = showNewFolderButton;
                    //dialog.RootFolder = Environment.SpecialFolder.MyComputer;
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        return dialog.SelectedPath;
                    }
                }
            }
            finally
            {
                Environment.CurrentDirectory = envFolder;
            }
            return string.Empty;
        }

        public string ShowSaveFileDialog(string filter, string fileName = "", int defaultIndex = 0,
            string defaultFolder = "",
            bool restoreDirectory = true)
        {
            using (var fileDialog = new SaveFileDialog())
            {
                if (!string.IsNullOrEmpty(defaultFolder)) fileDialog.InitialDirectory = defaultFolder;
                fileDialog.Filter = filter;

                fileDialog.FileName = fileName;
                fileDialog.FilterIndex = defaultIndex;
                fileDialog.RestoreDirectory = restoreDirectory;

                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    return fileDialog.FileName;
                }
            }
            return string.Empty;
        }

        public string[] ShowOpenFileDialog(string filter, int defaultIndex = 0, string defaultFolder = "",
            bool restoreDirectory = false, bool multiselect = false)
        {
            using (var fileDialog = new OpenFileDialog())
            {
                if (!string.IsNullOrEmpty(defaultFolder)) fileDialog.InitialDirectory = defaultFolder;
                fileDialog.Filter = filter;

                fileDialog.FilterIndex = defaultIndex;
                fileDialog.RestoreDirectory = restoreDirectory;
                fileDialog.Multiselect = multiselect;

                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    return fileDialog.FileNames;
                }
            }
            //return new string[0];
            return Array.Empty<string>();
        }
    }
}
