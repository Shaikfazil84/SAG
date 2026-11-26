using Sperry.MxS.CoordSys.Common.Constants.Routes.DataProvider;
using Sperry.MxS.CoordSys.Common.Interfaces;
using Sperry.MxS.CoordSys.Common.Interfaces.IServiceManager;
using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using Sperry.MxS.CoordSys.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Sperry.MxS.CoordSys.Service
{
    public class MxSMagneticModelService : IMxSMagneticModelService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly ILogger<MxSMagneticModelService> _logger;
        private readonly int RETRY_COUNT = 5;

        public MxSMagneticModelService(IMxSDataProviderCommunicator dataProviderCommunicator, ILogger<MxSMagneticModelService> logger)
        {
            _dataProviderCommunicator = dataProviderCommunicator;
            _logger = logger;
            
            long mem = GC.GetTotalMemory(false);
            _logger.LogCritical($"[MEMORY] MxSMagneticModelService CONSTRUCTOR - Memory: {mem / 1024 / 1024} MB, Process Memory: {Process.GetCurrentProcess().WorkingSet64 / 1024 / 1024} MB");
        }

        private ResultObject<List<MagneticModel>> GetMagneticModels()
        {
            var sw = Stopwatch.StartNew();
            long memStart = GC.GetTotalMemory(false);
            _logger.LogCritical($"[MEMORY] GetMagneticModels START - Memory: {memStart / 1024 / 1024} MB");
            
            var result = _dataProviderCommunicator.GetServerResponse<List<MagneticModel>>($"{DataProviderRouteConstants.GetMagneticModels}");
            
            long memEnd = GC.GetTotalMemory(false);
            int modelCount = result?.Data?.Count ?? 0;
            long totalDataSize = result?.Data?.Sum(m => m.Data?.Length ?? 0) ?? 0;
            _logger.LogCritical($"[MEMORY] GetMagneticModels END - Duration: {sw.ElapsedMilliseconds}ms, Models: {modelCount}, TotalDataSize: {totalDataSize / 1024 / 1024} MB, Memory Delta: {(memEnd - memStart) / 1024} KB");
            
            return result;
        }

        public ResultObject<bool> AddMagneticModel(MagneticModel magneticModel)
        {
            var sw = Stopwatch.StartNew();
            long memStart = GC.GetTotalMemory(false);
            long processMemStart = Process.GetCurrentProcess().WorkingSet64;
            int dataSize = magneticModel?.Data?.Length ?? 0;
            _logger.LogCritical($"[MEMORY] AddMagneticModel START - Model: {magneticModel?.Name}, DataSize: {dataSize / 1024} KB, GC Memory: {memStart / 1024 / 1024} MB, Process Memory: {processMemStart / 1024 / 1024} MB");
            
            try
            {
                long memBeforeCreate = GC.GetTotalMemory(false);
                CreateMagneticModel(magneticModel);
                long memAfterCreate = GC.GetTotalMemory(false);
                _logger.LogCritical($"[MEMORY] AddMagneticModel - CreateMagneticModel completed, Memory Delta: {(memAfterCreate - memBeforeCreate) / 1024} KB");

                long memBeforePost = GC.GetTotalMemory(false);
                var result = _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.AddMagneticModel}", magneticModel);
                long memAfterPost = GC.GetTotalMemory(false);
                _logger.LogCritical($"[MEMORY] AddMagneticModel - PostToServer completed, Success: {result.Success}, Memory Delta: {(memAfterPost - memBeforePost) / 1024} KB");
                
                long memEnd = GC.GetTotalMemory(false);
                long processMemEnd = Process.GetCurrentProcess().WorkingSet64;
                sw.Stop();
                _logger.LogCritical($"[MEMORY] AddMagneticModel END - Duration: {sw.ElapsedMilliseconds}ms, GC Memory Delta: {(memEnd - memStart) / 1024} KB, Process Memory Delta: {(processMemEnd - processMemStart) / 1024 / 1024} MB");
                
                return result;
            }
            catch (Exception ex)
            {
                long memError = GC.GetTotalMemory(false);
                _logger.LogCritical(ex, $"[MEMORY] AddMagneticModel EXCEPTION - Type: {ex.GetType().Name}, Message: {ex.Message}, Memory: {memError / 1024 / 1024} MB, StackTrace: {ex.StackTrace}");
                throw;
            }
            finally
            {
                // Clear the large byte array to help GC
                if (magneticModel?.Data != null)
                {
                    long memBeforeClear = GC.GetTotalMemory(false);
                    int clearedSize = magneticModel.Data.Length;
                    magneticModel.Data = null;
                    
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    
                    long memAfterClear = GC.GetTotalMemory(false);
                    _logger.LogCritical($"[MEMORY] AddMagneticModel - Data cleared and GC forced, Cleared: {clearedSize / 1024} KB, Memory Before: {memBeforeClear / 1024 / 1024} MB, After: {memAfterClear / 1024 / 1024} MB, Reclaimed: {(memBeforeClear - memAfterClear) / 1024} KB");
                }
            }
        }

        private void CreateMagneticModel(MagneticModel model)
        {
            var sw = Stopwatch.StartNew();
            long memStart = GC.GetTotalMemory(false);
            _logger.LogCritical($"[MEMORY] CreateMagneticModel START - Model: {model?.Name}, DataSize: {model?.Data?.Length / 1024 ?? 0} KB, Memory: {memStart / 1024 / 1024} MB");
            
            try
            {
                string directoryPath = GetMagneticModelPath();
                _logger.LogCritical($"[MEMORY] CreateMagneticModel - Target directory: {directoryPath}");
                
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                    _logger.LogCritical($"[MEMORY] CreateMagneticModel - Created directory: {directoryPath}");
                }

                string filePath = Path.Combine(directoryPath, model.Name + ".DAT");
                
                long memBeforeWrite = GC.GetTotalMemory(false);
                File.WriteAllBytes(filePath, model.Data);
                long memAfterWrite = GC.GetTotalMemory(false);
                
                FileInfo fi = new FileInfo(filePath);
                _logger.LogCritical($"[MEMORY] CreateMagneticModel - File written: {filePath}, Size: {fi.Length / 1024} KB, Exists: {fi.Exists}, Memory Delta: {(memAfterWrite - memBeforeWrite) / 1024} KB");
                
                long memEnd = GC.GetTotalMemory(false);
                sw.Stop();
                _logger.LogCritical($"[MEMORY] CreateMagneticModel END - Duration: {sw.ElapsedMilliseconds}ms, Total Memory Delta: {(memEnd - memStart) / 1024} KB");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"[MEMORY] CreateMagneticModel EXCEPTION - Type: {ex.GetType().Name}, Message: {ex.Message}, StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        public ResultObject GenerateMagneticModelFiles()
        {
            var sw = Stopwatch.StartNew();
            long memStart = GC.GetTotalMemory(false);
            long processMemStart = Process.GetCurrentProcess().WorkingSet64;
            _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles START - GC Memory: {memStart / 1024 / 1024} MB, Process Memory: {processMemStart / 1024 / 1024} MB, Thread: {Thread.CurrentThread.ManagedThreadId}");
            
            ResultObject result = new ResultObject();
            
            try
            {
                for (int i = 0; i < RETRY_COUNT; i++)
                {
                    _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - Attempt {i + 1}/{RETRY_COUNT}");
                    
                    long memBeforeGet = GC.GetTotalMemory(false);
                    ResultObject<List<MagneticModel>> magneticModels = GetMagneticModels();
                    long memAfterGet = GC.GetTotalMemory(false);
                    _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - GetMagneticModels completed, Success: {magneticModels.Success}, Memory Delta: {(memAfterGet - memBeforeGet) / 1024} KB");
                    
                    if (magneticModels.Success)
                    {
                        string directoryPath = GetMagneticModelPath();
                        _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - Target directory: {directoryPath}, Exists: {Directory.Exists(directoryPath)}");
                        
                        if (!Directory.Exists(directoryPath))
                        {
                            Directory.CreateDirectory(directoryPath);
                            _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - Created directory: {directoryPath}");

                            int fileIndex = 0;
                            foreach (MagneticModel model in magneticModels.Data)
                            {
                                fileIndex++;
                                long memBeforeWrite = GC.GetTotalMemory(false);
                                string filePath = Path.Combine(directoryPath, model.Name + ".DAT");
                                File.WriteAllBytes(filePath, model.Data);
                                long memAfterWrite = GC.GetTotalMemory(false);
                                
                                _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - Written [{fileIndex}/{magneticModels.Data.Count}]: {model.Name}.DAT, Size: {model.Data.Length / 1024} KB, Memory Delta: {(memAfterWrite - memBeforeWrite) / 1024} KB");
                                
                                // Clear data immediately after writing
                                model.Data = null;
                            }
                        }
                        else
                        {
                            List<string> fileNames = GetFileNames(directoryPath);
                            _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - Directory exists, Existing files: {fileNames.Count}");
                            
                            int fileIndex = 0;
                            foreach (MagneticModel model in magneticModels.Data)
                            {
                                if (!fileNames.Contains(model.Name))
                                {
                                    fileIndex++;
                                    long memBeforeWrite = GC.GetTotalMemory(false);
                                    string filePath = Path.Combine(directoryPath, model.Name + ".DAT");
                                    File.WriteAllBytes(filePath, model.Data);
                                    long memAfterWrite = GC.GetTotalMemory(false);
                                    
                                    _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - Written new file [{fileIndex}]: {model.Name}.DAT, Size: {model.Data.Length / 1024} KB, Memory Delta: {(memAfterWrite - memBeforeWrite) / 1024} KB");
                                }
                                
                                // Clear data regardless
                                model.Data = null;
                            }
                        }
                        
                        long memBeforeMagUTM = GC.GetTotalMemory(false);
                        CreateMagUTMFiles(directoryPath);
                        long memAfterMagUTM = GC.GetTotalMemory(false);
                        _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - CreateMagUTMFiles completed, Memory Delta: {(memAfterMagUTM - memBeforeMagUTM) / 1024} KB");
                        
                        // Clear models list
                        magneticModels.Data?.Clear();
                        magneticModels.Data = null;
                        
                        long memEnd = GC.GetTotalMemory(false);
                        long processMemEnd = Process.GetCurrentProcess().WorkingSet64;
                        sw.Stop();
                        _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles SUCCESS - Duration: {sw.ElapsedMilliseconds}ms, GC Memory Delta: {(memEnd - memStart) / 1024 / 1024} MB, Process Memory Delta: {(processMemEnd - processMemStart) / 1024 / 1024} MB");
                        
                        return result;
                    }
                    else
                    {
                        _logger.LogCritical($"[MEMORY] GenerateMagneticModelFiles - Attempt {i + 1} failed: {magneticModels.Message}");
                        
                        if (i == RETRY_COUNT - 1)
                        {
                            Thread.Sleep(200);
                            result.AddError(magneticModels.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                long memError = GC.GetTotalMemory(false);
                long processMemError = Process.GetCurrentProcess().WorkingSet64;
                _logger.LogCritical(ex, $"[MEMORY] GenerateMagneticModelFiles EXCEPTION - Type: {ex.GetType().Name}, Message: {ex.Message}, GC Memory: {memError / 1024 / 1024} MB, Process Memory: {processMemError / 1024 / 1024} MB, StackTrace: {ex.StackTrace}");
                result.AddError(ex.Message);
            }
            
            return result;
        }

        private void CreateMagUTMFiles(string directoryPath)
        {
            var sw = Stopwatch.StartNew();
            long memStart = GC.GetTotalMemory(false);
            string magUtmPath = Path.Combine(Directory.GetCurrentDirectory(), "MagUTMForWindows");
            
            _logger.LogCritical($"[MEMORY] CreateMagUTMFiles START - Source: {magUtmPath}, Destination: {directoryPath}, Memory: {memStart / 1024 / 1024} MB");
            
            if (!Directory.Exists(magUtmPath))
            {
                _logger.LogCritical($"[MEMORY] CreateMagUTMFiles - Source directory NOT FOUND: {magUtmPath}");
                return;
            }

            try
            {
                string[] files = Directory.GetFiles(magUtmPath);
                _logger.LogCritical($"[MEMORY] CreateMagUTMFiles - Found {files.Length} files in source directory");
                
                int copiedCount = 0;
                long totalBytesCopied = 0;
                
                foreach (string file in files)
                {
                    try
                    {
                        string fileName = Path.GetFileName(file);
                        string destinationPath = Path.Combine(directoryPath, fileName);
                        FileInfo fileInfo = new FileInfo(file);
                        
                        long memBeforeCopy = GC.GetTotalMemory(false);
                        File.Copy(file, destinationPath, true);
                        long memAfterCopy = GC.GetTotalMemory(false);
                        
                        copiedCount++;
                        totalBytesCopied += fileInfo.Length;
                        
                        string ext = Path.GetExtension(fileName).ToLower();
                        if (ext == ".exe" || fileInfo.Length > 100 * 1024) // Log large files (>100KB) or .exe files
                        {
                            _logger.LogCritical($"[MEMORY] CreateMagUTMFiles - Copied LARGE FILE [{copiedCount}/{files.Length}]: {fileName}, Size: {fileInfo.Length / 1024} KB, Extension: {ext}, Memory Delta: {(memAfterCopy - memBeforeCopy) / 1024} KB");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogCritical(ex, $"[MEMORY] CreateMagUTMFiles - Failed to copy file: {file}, Exception: {ex.Message}");
                    }
                }
                
                long memEnd = GC.GetTotalMemory(false);
                sw.Stop();
                _logger.LogCritical($"[MEMORY] CreateMagUTMFiles END - Duration: {sw.ElapsedMilliseconds}ms, Copied: {copiedCount}/{files.Length} files, Total Size: {totalBytesCopied / 1024 / 1024} MB, Memory Delta: {(memEnd - memStart) / 1024 / 1024} MB");
            }
            catch (Exception ex)
            {
                long memError = GC.GetTotalMemory(false);
                _logger.LogCritical(ex, $"[MEMORY] CreateMagUTMFiles EXCEPTION - Type: {ex.GetType().Name}, Message: {ex.Message}, Memory: {memError / 1024 / 1024} MB, StackTrace: {ex.StackTrace}");
            }
        }

        private static string GetMagneticModelPath()
        {
            return Path.Combine(Path.GetTempPath(), "MxSMagneticModels");
        }

        private static List<string> GetFileNames(string path)
        {
            List<string> existingFiles = Directory.GetFiles(path).ToList();
            return existingFiles.Select(filePath => Path.GetFileName(filePath)).ToList();
        }
    }
}
