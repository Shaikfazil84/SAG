using Halliburton.INSITE.ClassAdi;
using Sperry.FE.ToolConversion;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Sag_Correction_MaxBHA.Services
{
    /// <summary>
    /// Singleton service helper for managing internal offset tool data.
    /// Centralises internal-offset dictionary building
    /// </summary>
    public class InternalOffsetToolsServiceHelper : IDisposable
    {
        private static InternalOffsetToolsServiceHelper _instance;
        private static readonly object _lock = new object();

        private static readonly ToolID[] InternalOffsetTools =
        {
            ToolID.DM_ID,
            ToolID.PCDC_ID,
            ToolID.EVADER_ID
        };

        private Dictionary<string, double> _internalOffsets;
        private HashSet<int> _internalOffsetToolIndexes;
        private List<string> _surveySourceOptionNames;
        private readonly object _surveySourceOptionsLock = new object();
        private bool _isInitialized = false;
        private bool _disposed = false;

        // ------------------------------------------------------------------ //
        // Singleton
        // ------------------------------------------------------------------ //

        /// <summary>Gets the singleton instance.</summary>
        public static InternalOffsetToolsServiceHelper Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new InternalOffsetToolsServiceHelper();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>Private constructor — use <see cref="Instance"/>.</summary>
        private InternalOffsetToolsServiceHelper()
        {
            _internalOffsets = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        }

        // ------------------------------------------------------------------ //
        // Base properties
        // ------------------------------------------------------------------ //

        /// <summary>
        /// The current internal-offset lookup dictionary.
        /// Keyed by <c>well|run|toolName</c> (case-insensitive).
        /// Populated by <c>BuildInternalOffsets()</c> (to be added).
        /// </summary>
        public Dictionary<string, double> InternalOffsets => _internalOffsets;

        /// <summary>
        /// Holds survey-source indexes for tools that support internal offset.
        /// Populated from the Survey Source option list.
        /// </summary>
        public HashSet<int> InternalOffsetToolIndexes => _internalOffsetToolIndexes;

        // ------------------------------------------------------------------ //
        // Public methods
        // ------------------------------------------------------------------ //

        /// <summary>
        /// Initializes helper state. Safe to call multiple times.
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }

            // Add any necessary initialization logic here.
            // Currently, no initialization logic is required
            // but this method can be expanded in the future if needed.
            _isInitialized = true;
        }

        public void BuildInternalOffsets(AdiDB adiDB, string well, int run)
        {
            EnsureInitialized();

            if (adiDB == null) throw new ArgumentNullException(nameof(adiDB));
            if (string.IsNullOrEmpty(well)) throw new ArgumentException("Well name cannot be null or empty.", nameof(well));

            GetSurveySourceOptionNames(adiDB);

            foreach (ToolID tool in InternalOffsetTools)
            {
                string toolName = GetToolName(tool);
                if (string.IsNullOrEmpty(toolName))
                {
                    continue;
                }

                if (!RecordExists(adiDB, well, run, tool))
                {
                    continue; // If record does not exist, skip it.
                }

                int toolIndex = _surveySourceOptionNames.FindIndex(optionName =>
                    string.Equals(optionName, toolName, StringComparison.OrdinalIgnoreCase));

                string key = GetInternalOffsetKey(well, run, toolName);
                if (_internalOffsets.ContainsKey(key))
                {
                    // Ensure index-based cache is also available for fast int lookup.
                    if (toolIndex >= 0)
                    {
                        string existingIndexKey = GetInternalOffsetIndexKey(well, run, toolIndex);
                        if (!_internalOffsets.ContainsKey(existingIndexKey))
                        {
                            _internalOffsets[existingIndexKey] = _internalOffsets[key];
                        }
                    }

                    continue; // If offset already cached, skip it.
                }

                double offset = GetInternalOffset(adiDB, well, run, toolName);
                _internalOffsets[key] = offset;

                // Cache by tool index as well to avoid repeated tool-name lookups in tight loops.
                if (toolIndex >= 0)
                {
                    string indexKey = GetInternalOffsetIndexKey(well, run, toolIndex);
                    _internalOffsets[indexKey] = offset;
                }
            }
        }

        public bool IsToolExists(int toolIndex)
        {
            return toolIndex >= 0 && _internalOffsetToolIndexes.Contains(toolIndex);
        }

        // ------------------------------------------------------------------ //
        // Cache helpers
        // ------------------------------------------------------------------ //

        private List<string> GetSurveySourceOptionNames(AdiDB adiDB)
        {
            if (_surveySourceOptionNames == null)
            {
                lock (_surveySourceOptionsLock)
                {
                    if (_surveySourceOptionNames == null)
                    {
                        var optionNames = adiDB.QueryOptionListNames("Survey Source");
                        _surveySourceOptionNames = new List<string>();
                        if (optionNames != null)
                        {
                            foreach (string optionName in optionNames)
                            {
                                _surveySourceOptionNames.Add(optionName);
                            }
                        }
                    }
                }

                BuildInternalOffsetToolIndexes();
            }

            return _surveySourceOptionNames;
        }

        private void BuildInternalOffsetToolIndexes()
        {
            if (_internalOffsetToolIndexes == null)
            {
                _internalOffsetToolIndexes = new HashSet<int>();
            }

            _internalOffsetToolIndexes.Clear();

            if (_surveySourceOptionNames == null || _surveySourceOptionNames.Count == 0)
            {
                return;
            }

            foreach (ToolID toolId in InternalOffsetTools)
            {
                string toolName = GetToolName(toolId);
                if (string.IsNullOrEmpty(toolName))
                {
                    continue;
                }

                int toolIndex = _surveySourceOptionNames.FindIndex(optionName =>
                    string.Equals(optionName, toolName, StringComparison.OrdinalIgnoreCase));

                if (toolIndex >= 0)
                {
                    _internalOffsetToolIndexes.Add(toolIndex);
                }
            }
        }

        // ------------------------------------------------------------------ //
        // Tool and offset helpers
        // ------------------------------------------------------------------ //

        private void EnsureInitialized()
        {
            if (!_isInitialized)
            {
                Initialize();
            }
        }

        private bool RecordExists(AdiDB adiDB, string well, int run, ToolID toolID)
        {
            List<string> recordList = adiDB.QueryRecordList(well, Constants.GetRunFromInt(run));
            if (recordList == null)
            {
                return false;
            }

            string recordName = GetToolRecordName(toolID);
            if (string.IsNullOrEmpty(recordName))
            {
                return false;
            }

            foreach (string record in recordList)
            {
                if (string.Equals(record, recordName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private string GetToolName(ToolID toolId)
        {
            try
            {
                string toolName = ToolConversions.RetrieveToolNameBasedOnToolID(toolId);
                return toolName;
            }
            catch
            {
                return string.Empty; // Return empty string if tool name cannot be retrieved
            }
        }

        private string GetToolRecordName(ToolID toolId)
        {
            try
            {
                string toolName = ToolConversions.RetrieveToolInfoNameBasedOnToolID(toolId);
                return toolName;
            }
            catch
            {
                return string.Empty; // Return empty string if tool name cannot be retrieved
            }
        }

        private double GetInternalOffset(AdiDB adiDB, string well, int run, string record)
        {
            double result = 0;
            AdiDataSet ads = new AdiDataSet(adiDB, record + " Info", "",
        AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);

            ads.Well = well;
            ads.Run = Constants.GetRunFromInt(run);
            ads.RealTimeMode = false;
            ads.BagDataMode = true;
            AdiDataSet.OpenMode mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);
            ads.Mode = mode;

            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Read);
                StringCollection ar = new StringCollection();
                ar.Add("Internal Offset");
                bd.AddVariables(ar);

                if (bd.Open())
                {
                    if (bd.Read())
                    {
                        bd.GetValue(0, 0, ref result);
                    }
                }
            }

            ads.Dispose();

            return result;// * m_utDepth;
        }

        /// <summary>Builds the lookup key used in <see cref="InternalOffsets"/>.</summary>
        private string GetInternalOffsetKey(string well, int run, string tool)
        {
            return well + "|" + run + "|" + tool;
        }

        /// <summary>Builds the index-based lookup key used in <see cref="InternalOffsets"/>.</summary>
        private string GetInternalOffsetIndexKey(string well, int run, int toolIndex)
        {
            return well + "|" + run + "|idx|" + toolIndex;
        }

        public double GetInternalOffsetForSelectedTool(string well, int run, string toolName)
        {
            if (string.IsNullOrEmpty(toolName) || InternalOffsets == null)
            {
                return 0.0;
            }

            double internalOffset;
            string key = GetInternalOffsetKey(well, run, toolName);
            return InternalOffsets.TryGetValue(key, out internalOffset) ? internalOffset : 0.0;
        }

        public double GetInternalOffsetForSelectedTool(string well, int run, int toolIndex)
        {
            if (toolIndex < 0 || InternalOffsets == null)
            {
                return 0.0;
            }

            double internalOffset;
            string indexKey = GetInternalOffsetIndexKey(well, run, toolIndex);
            if (InternalOffsets.TryGetValue(indexKey, out internalOffset))
            {
                return internalOffset;
            }

            return 0.0;

            //// Undo below for backward compatibility if index-key entries are not found.
            //// Not required if we ensure BuildInternalOffsets always caches by index for supported tools
            //if (_surveySourceOptionNames == null || toolIndex >= _surveySourceOptionNames.Count)
            //{
            //    return 0.0;
            //}

            //string toolName = _surveySourceOptionNames[toolIndex];
            //string key = GetInternalOffsetKey(well, run, toolName);
            //return InternalOffsets.TryGetValue(key, out internalOffset) ? internalOffset : 0.0;
        }

        // ------------------------------------------------------------------ //
        // Disposal
        // ------------------------------------------------------------------ //

        /// <inheritdoc/>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>Protected implementation of the dispose pattern.</summary>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _internalOffsets?.Clear();
                    _internalOffsetToolIndexes?.Clear();
                    _surveySourceOptionNames?.Clear();
                    _internalOffsets = null;
                    _internalOffsetToolIndexes = null;
                    _surveySourceOptionNames = null;
                    _isInitialized = false;
                }
                _disposed = true;
            }
        }

        /// <summary>Destructor for safety cleanup.</summary>
        ~InternalOffsetToolsServiceHelper()
        {
            Dispose(false);
        }
    }
}
