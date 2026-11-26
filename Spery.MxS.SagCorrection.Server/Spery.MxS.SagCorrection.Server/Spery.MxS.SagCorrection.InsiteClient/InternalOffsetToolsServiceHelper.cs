using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Halliburton.INSITE.ClassAdi;
using Sperry.FE.ToolConversion;

namespace Spery.MxS.SagCorrection.InsiteClient
{
    /// <summary>
    /// Vendored from the old app's InternalOffsetToolsServiceHelper. Builds the internal-offset
    /// lookup (per well/run/tool) used to correct survey toolface, reading each tool's
    /// "&lt;record&gt; Info" bag data. Keeps toolface parity with the desktop app.
    /// </summary>
    internal sealed class InternalOffsetToolsServiceHelper
    {
        private static InternalOffsetToolsServiceHelper _instance;
        private static readonly object _lock = new object();

        private static readonly ToolID[] InternalOffsetTools =
        {
            ToolID.DM_ID,
            ToolID.PCDC_ID,
            ToolID.EVADER_ID
        };

        private readonly Dictionary<string, double> _internalOffsets =
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        private HashSet<int> _internalOffsetToolIndexes;
        private List<string> _surveySourceOptionNames;
        private readonly object _surveySourceOptionsLock = new object();

        public static InternalOffsetToolsServiceHelper Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new InternalOffsetToolsServiceHelper();
                    }
                }
                return _instance;
            }
        }

        private InternalOffsetToolsServiceHelper() { }

        public Dictionary<string, double> InternalOffsets => _internalOffsets;

        public void BuildInternalOffsets(AdiDB adiDB, string well, int run)
        {
            if (adiDB == null) throw new ArgumentNullException(nameof(adiDB));
            if (string.IsNullOrEmpty(well)) throw new ArgumentException("Well name cannot be null or empty.", nameof(well));

            GetSurveySourceOptionNames(adiDB);

            foreach (ToolID tool in InternalOffsetTools)
            {
                string toolName = GetToolName(tool);
                if (string.IsNullOrEmpty(toolName)) continue;
                if (!RecordExists(adiDB, well, run, tool)) continue;

                int toolIndex = _surveySourceOptionNames.FindIndex(optionName =>
                    string.Equals(optionName, toolName, StringComparison.OrdinalIgnoreCase));

                string key = GetInternalOffsetKey(well, run, toolName);
                if (_internalOffsets.ContainsKey(key))
                {
                    if (toolIndex >= 0)
                    {
                        string existingIndexKey = GetInternalOffsetIndexKey(well, run, toolIndex);
                        if (!_internalOffsets.ContainsKey(existingIndexKey))
                            _internalOffsets[existingIndexKey] = _internalOffsets[key];
                    }
                    continue;
                }

                double offset = GetInternalOffset(adiDB, well, run, toolName);
                _internalOffsets[key] = offset;

                if (toolIndex >= 0)
                {
                    string indexKey = GetInternalOffsetIndexKey(well, run, toolIndex);
                    _internalOffsets[indexKey] = offset;
                }
            }
        }

        public bool IsToolExists(int toolIndex)
        {
            return toolIndex >= 0 && _internalOffsetToolIndexes != null && _internalOffsetToolIndexes.Contains(toolIndex);
        }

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
                            foreach (string optionName in optionNames)
                                _surveySourceOptionNames.Add(optionName);
                    }
                }

                BuildInternalOffsetToolIndexes();
            }

            return _surveySourceOptionNames;
        }

        private void BuildInternalOffsetToolIndexes()
        {
            if (_internalOffsetToolIndexes == null)
                _internalOffsetToolIndexes = new HashSet<int>();
            _internalOffsetToolIndexes.Clear();

            if (_surveySourceOptionNames == null || _surveySourceOptionNames.Count == 0) return;

            foreach (ToolID toolId in InternalOffsetTools)
            {
                string toolName = GetToolName(toolId);
                if (string.IsNullOrEmpty(toolName)) continue;

                int toolIndex = _surveySourceOptionNames.FindIndex(optionName =>
                    string.Equals(optionName, toolName, StringComparison.OrdinalIgnoreCase));
                if (toolIndex >= 0) _internalOffsetToolIndexes.Add(toolIndex);
            }
        }

        private bool RecordExists(AdiDB adiDB, string well, int run, ToolID toolID)
        {
            List<string> recordList = adiDB.QueryRecordList(well, InsiteConstants.GetRunFromInt(run));
            if (recordList == null) return false;

            string recordName = GetToolRecordName(toolID);
            if (string.IsNullOrEmpty(recordName)) return false;

            foreach (string record in recordList)
                if (string.Equals(record, recordName, StringComparison.OrdinalIgnoreCase))
                    return true;

            return false;
        }

        private string GetToolName(ToolID toolId)
        {
            try { return ToolConversions.RetrieveToolNameBasedOnToolID(toolId); }
            catch { return string.Empty; }
        }

        private string GetToolRecordName(ToolID toolId)
        {
            try { return ToolConversions.RetrieveToolInfoNameBasedOnToolID(toolId); }
            catch { return string.Empty; }
        }

        private double GetInternalOffset(AdiDB adiDB, string well, int run, string record)
        {
            double result = 0;
            AdiDataSet ads = new AdiDataSet(adiDB, record + " Info", "",
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);

            ads.Well = well;
            ads.Run = InsiteConstants.GetRunFromInt(run);
            ads.RealTimeMode = false;
            ads.BagDataMode = true;
            ads.Mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);

            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Read);
                StringCollection ar = new StringCollection();
                ar.Add("Internal Offset");
                bd.AddVariables(ar);

                if (bd.Open() && bd.Read())
                    bd.GetValue(0, 0, ref result);
            }

            ads.Dispose();
            return result;
        }

        private string GetInternalOffsetKey(string well, int run, string tool) => well + "|" + run + "|" + tool;
        private string GetInternalOffsetIndexKey(string well, int run, int toolIndex) => well + "|" + run + "|idx|" + toolIndex;

        public double GetInternalOffsetForSelectedTool(string well, int run, string toolName)
        {
            if (string.IsNullOrEmpty(toolName) || InternalOffsets == null) return 0.0;
            double internalOffset;
            string key = GetInternalOffsetKey(well, run, toolName);
            return InternalOffsets.TryGetValue(key, out internalOffset) ? internalOffset : 0.0;
        }

        public double GetInternalOffsetForSelectedTool(string well, int run, int toolIndex)
        {
            if (toolIndex < 0 || InternalOffsets == null) return 0.0;
            double internalOffset;
            string indexKey = GetInternalOffsetIndexKey(well, run, toolIndex);
            return InternalOffsets.TryGetValue(indexKey, out internalOffset) ? internalOffset : 0.0;
        }
    }
}
