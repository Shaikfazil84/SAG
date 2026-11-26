using System;
using System.Collections.Generic;
using Halliburton.INSITE.ClassAdi;
using GenericBHAModel;

namespace Spery.MxS.SagCorrection.InsiteReader
{
    /// <summary>Context describing which per-station records to read for a given tool.</summary>
    internal sealed class SurveyReadContext
    {
        public string Well;
        public int Run;
        public string SurveyDesc;      // the "Survey" record description (First Survey > Input)
        public string ToolfaceDesc;    // separate toolface dataset (First Survey > Sensor), non-RSS
        public bool Rss;               // GeoPilot / Regulus => read GP toolface + deflection
        public string ToolfaceRec;     // GP toolface record (e.g. "GP Toolface")
        public string GpToolfaceDesc;  // GP toolface description
        public string DeflectionRec;   // GP deflection record (e.g. "GP Deflection")
        public string GpDeflectionDesc;// GP deflection description
        public string HoleSizeDesc;    // ACAL hole-size description (null => not used)
        public double StartDepth;      // inclusive; <=0 => no lower bound
        public double EndDepth;        // inclusive; <=0 => no upper bound
    }

    /// <summary>
    /// Ports the old app's survey-reading pipeline (CreateSurveyDataSet + GetDataInput + ReadCache +
    /// GetValueFromClosestDepth + LoadSurveyToolFaceData) into a UI-free reader. Produces survey
    /// stations identical to the desktop app, including internal tool offset, GP toolface/deflection,
    /// ACAL hole size, separate-toolface-dataset lookup and start/end depth filtering.
    /// </summary>
    internal sealed class SurveyReader
    {
        private readonly AdiDB _db;

        private List<double[]> _tfValues = new List<double[]>();   // GP toolface cache
        private List<double[]> _dfValues = new List<double[]>();   // GP deflection cache
        private List<double[]> _hsValues = new List<double[]>();   // ACAL hole-size cache

        public SurveyReader(AdiDB db) => _db = db;

        public List<SagStation> Read(SurveyReadContext ctx)
        {
            var stations = new List<SagStation>();

            // Internal-offset lookup (toolface correction) — same as the desktop app.
            try { InternalOffsetToolsServiceHelper.Instance.BuildInternalOffsets(_db, ctx.Well, ctx.Run); }
            catch { /* best-effort; offset defaults to 0 */ }

            // Pre-cache GP toolface/deflection and ACAL records (read once, matched by depth).
            if (ctx.Rss)
            {
                if (!string.IsNullOrEmpty(ctx.GpToolfaceDesc))
                    ReadCache(ctx.Well, RunStr(ctx.Run), ctx.ToolfaceRec, ctx.GpToolfaceDesc, ref _tfValues, true);
                if (!string.IsNullOrEmpty(ctx.GpDeflectionDesc))
                    ReadCache(ctx.Well, RunStr(ctx.Run), ctx.DeflectionRec, ctx.GpDeflectionDesc, ref _dfValues, false);
            }
            if (!string.IsNullOrEmpty(ctx.HoleSizeDesc))
                ReadCache(ctx.Well, RunStr(ctx.Run), InsiteConstants.SurveyRecord.ACALTool, ctx.HoleSizeDesc, ref _hsValues);

            // Separate toolface dataset (non-RSS motor toolface) if provided.
            List<SagStation> svToolFaceData = null;
            if (!string.IsNullOrEmpty(ctx.ToolfaceDesc))
                svToolFaceData = LoadSurveyToolFaceData(ctx.Well, ctx.Run, ctx.ToolfaceDesc);

            AdiDataSet ds = CreateSurveyReadDataSet(ctx.Well, ctx.Run, ctx.SurveyDesc);
            try
            {
                if (ds.Open())
                {
                    int recordcount = 0;
                    ds.SeekToBeginning();
                    while (ds.Read(10, ref recordcount) && recordcount > 0)
                    {
                        for (int i = 0; i < recordcount; i++)
                        {
                            double depth = 0;
                            ds.GetValue(0, i, ref depth);

                            if (ctx.StartDepth > 0 && (depth - ctx.StartDepth) < -0.005) continue;
                            if (ctx.EndDepth > 0 && (depth - ctx.EndDepth) > 0.005) break;

                            SagStation st = GetDataInput(ctx, i, ds, svToolFaceData);
                            if (st != null) stations.Add(st);
                        }
                    }
                    ds.Close();
                }
            }
            finally
            {
                ds.Dispose();
            }

            return stations;
        }

        private AdiDataSet CreateSurveyReadDataSet(string well, int run, string desc)
        {
            var ds = new AdiDataSet(_db, InsiteConstants.SurveyRecord.Survey, desc,
                AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared | AdiRecord.OpenMode.DepthIndex, true, false);

            var variables = new[]
            {
                new AdiVarInfo("Depth", InsiteConstants.GetShortOptionUnit("Depth", _db), AdiVariable.VariableType.VT_DOUBLE),
                new AdiVarInfo("Inclination", InsiteConstants.GetShortOptionUnit("Inclination", _db), AdiVariable.VariableType.VT_DOUBLE),
                new AdiVarInfo("Azimuth", InsiteConstants.GetShortOptionUnit("Azimuth", _db), AdiVariable.VariableType.VT_DOUBLE),
                new AdiVarInfo("Toolface Grav", InsiteConstants.GetShortOptionUnit("Toolface Grav", _db), AdiVariable.VariableType.VT_DOUBLE),
                new AdiVarInfo("Toolface Offset", InsiteConstants.GetShortOptionUnit("Toolface Offset", _db), AdiVariable.VariableType.VT_DOUBLE),
                new AdiVarInfo("Survey Source", "", AdiVariable.VariableType.VT_INT),
                new AdiVarInfo("Time & Date", InsiteConstants.GetShortOptionUnit("Toolface Offset", _db), AdiVariable.VariableType.VT_DOUBLE),
            };
            ds.SetVariables(variables);
            ds.Well = well;
            ds.Run = Convert.ToString(run);
            return ds;
        }

        /// <summary>Port of the old app's GetDataInput (per-station read + toolface correction).</summary>
        private SagStation GetDataInput(SurveyReadContext ctx, int index, AdiDataSet dataset, List<SagStation> svToolFaceData)
        {
            var st = new SagStation();
            double depth = 0, incl = 0, azimuth = 0, time = 0, tfGrav = double.NaN, tfOffset = 0;
            int source = 0;

            try
            {
                dataset.GetValue(0, index, ref depth);
                dataset.GetValue(1, index, ref incl);
                dataset.GetValue(2, index, ref azimuth);
                dataset.GetValue(3, index, ref tfGrav);
                dataset.GetValue(4, index, ref tfOffset);
                dataset.GetValue(5, index, ref source);
                dataset.GetValue(6, index, ref time);

                st.Depth = depth;
                st.RawInclination = incl;   // Survey record inclination is already in degrees.
                st.Azimuth = azimuth;
                st.SurveySource = source;
                st.Time = time;

                if (!double.IsNaN(tfGrav))
                {
                    double internalOffset = InternalOffsetToolsServiceHelper.Instance
                        .GetInternalOffsetForSelectedTool(ctx.Well, ctx.Run, source);
                    double tf = (((360 - internalOffset) + tfOffset) % 360) + tfGrav;
                    if (tf >= 360.0) tf -= 360;
                    st.Toolface = tf;
                }
                else
                {
                    st.Toolface = 0.0;
                }

                if (ctx.Rss)
                {
                    if (!string.IsNullOrEmpty(ctx.GpToolfaceDesc))
                    {
                        double v = GetValueFromClosestDepth(ctx.ToolfaceRec, st.Depth, true);
                        st.GpToolface = double.IsNaN(v) ? InsiteConstants.Invalid : v;
                    }
                    if (!string.IsNullOrEmpty(ctx.GpDeflectionDesc))
                    {
                        double v = GetValueFromClosestDepth(ctx.DeflectionRec, st.Depth, false);
                        st.GpDeflection = double.IsNaN(v) ? InsiteConstants.Invalid : v;
                    }
                }
                else if (svToolFaceData != null)
                {
                    double dep = st.Depth;
                    SagStation sv = svToolFaceData.Find(s => Math.Abs(s.Depth - dep) < 0.01);
                    if (sv != null && sv.Toolface != 0)
                        st.Toolface = sv.Toolface;
                }

                if (!string.IsNullOrEmpty(ctx.HoleSizeDesc))
                {
                    double v = GetValueFromClosestDepth(InsiteConstants.SurveyRecord.ACALTool, st.Depth, true);
                    st.HoleSize = double.IsNaN(v) ? InsiteConstants.Invalid : v;
                }
            }
            catch
            {
                return null;
            }

            return st;
        }

        /// <summary>Port of the old app's LoadSurveyToolFaceData (separate toolface dataset, non-RSS).</summary>
        private List<SagStation> LoadSurveyToolFaceData(string well, int run, string desc)
        {
            var result = new List<SagStation>();
            AdiDataSet ds = CreateSurveyReadDataSet(well, run, desc);
            try
            {
                if (ds.Open())
                {
                    while (ds.Read())
                    {
                        double dep = 0, tfGrav = 0, tfOffset = 0;
                        int source = 0;
                        if (ds.GetValue(0, 0, ref dep) && ds.GetValue(3, 0, ref tfGrav) && ds.GetValue(4, 0, ref tfOffset))
                        {
                            ds.GetValue(5, 0, ref source);
                            double internalOffset = InternalOffsetToolsServiceHelper.Instance
                                .GetInternalOffsetForSelectedTool(ds.Well, _db.ConvertToRunNumber(ds.Run), source);
                            double tf = (((360 - internalOffset) + tfOffset) % 360) + tfGrav;
                            if (tf >= 360.0) tf -= 360;
                            result.Add(new SagStation { Depth = dep, Toolface = tf, SurveySource = source });
                        }
                    }
                    ds.Close();
                }
            }
            finally
            {
                ds.Dispose();
            }
            return result;
        }

        /// <summary>Port of the old app's ReadCache (depth/value pairs for GP/ACAL records).</summary>
        private void ReadCache(string well, string run, string record, string description, ref List<double[]> list, bool rgConfigrecTF = true)
        {
            list = new List<double[]>();

            var ds = new AdiDataSet(_db, record, description,
                AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared, true, true);
            try
            {
                ds.Well = well;
                ds.Run = run;

                var variables = new AdiVarInfo[2];
                variables[0] = new AdiVarInfo("Depth", InsiteConstants.GetShortOptionUnit("Depth", _db), AdiVariable.VariableType.VT_DOUBLE);

                if (record == InsiteConstants.SurveyRecord.GPRT)
                    variables[1] = new AdiVarInfo("Bit Deflection", InsiteConstants.GetShortOptionUnit("Bit Deflection", _db), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == InsiteConstants.SurveyRecord.GPDeflection)
                    variables[1] = new AdiVarInfo("GP Deflection", InsiteConstants.GetShortOptionUnit("GP Deflection", _db), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == InsiteConstants.SurveyRecord.GPToolFace)
                    variables[1] = new AdiVarInfo("Toolface", InsiteConstants.GetShortOptionUnit("Toolface", _db), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == InsiteConstants.SurveyRecord.ACALTool)
                    variables[1] = new AdiVarInfo("Raw Caliper", InsiteConstants.GetShortOptionUnit("Raw Caliper", _db), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == InsiteConstants.SurveyRecord.GPBitToolface)
                    variables[1] = new AdiVarInfo("Bit Toolface", InsiteConstants.GetShortOptionUnit("Bit Toolface", _db), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == InsiteConstants.SurveyRecord.RGToolFace)
                    variables[1] = new AdiVarInfo("Toolface", InsiteConstants.GetShortOptionUnit("Toolface", _db), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == InsiteConstants.SurveyRecord.RTRG)
                    variables[1] = new AdiVarInfo("Bit Deflection", InsiteConstants.GetShortOptionUnit("Bit Deflection", _db), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == InsiteConstants.SurveyRecord.RGConfig)
                    variables[1] = rgConfigrecTF
                        ? new AdiVarInfo("TF Setting", InsiteConstants.GetShortOptionUnit("TF Setting", _db), AdiVariable.VariableType.VT_DOUBLE)
                        : new AdiVarInfo("Bit Deflection", InsiteConstants.GetShortOptionUnit("Bit Deflection", _db), AdiVariable.VariableType.VT_DOUBLE);
                else
                    variables[1] = new AdiVarInfo("Depth", InsiteConstants.GetShortOptionUnit("Depth", _db), AdiVariable.VariableType.VT_DOUBLE);

                ds.AddVariables(variables);
                int count = 0;
                if (ds.Open())
                {
                    while (ds.Read(1000, ref count) && count > 0)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            double dep = InsiteConstants.Invalid;
                            double value = InsiteConstants.Invalid;
                            ds.GetValue(0, i, ref dep);
                            ds.GetValue(1, i, ref value);
                            list.Add(new double[2] { dep, value });
                        }
                    }
                }
            }
            catch { /* best-effort; missing record => empty cache */ }
            finally
            {
                if (ds.IsOpen) ds.Close();
            }
        }

        /// <summary>Port of the old app's GetValueFromClosestDepth (nearest-depth match within 15 ft).</summary>
        private double GetValueFromClosestDepth(string record, double depth, bool rgConfigTF)
        {
            double value = double.NaN;
            double offset = 15.0;

            List<double[]> list;
            switch (record)
            {
                case InsiteConstants.SurveyRecord.GPRT:
                case InsiteConstants.SurveyRecord.GPDeflection:
                case InsiteConstants.SurveyRecord.RTRG:
                    list = _dfValues; break;
                case InsiteConstants.SurveyRecord.GPToolFace:
                case InsiteConstants.SurveyRecord.GPBitToolface:
                case InsiteConstants.SurveyRecord.RGToolFace:
                    list = _tfValues; break;
                case InsiteConstants.SurveyRecord.ACALTool:
                    list = _hsValues; break;
                case InsiteConstants.SurveyRecord.RGConfig:
                    list = rgConfigTF ? _tfValues : _dfValues; break;
                default:
                    list = new List<double[]>(); break;
            }

            for (int i = 0; i < list.Count; i++)
            {
                double dep = list[i][0];
                if (Math.Abs(dep - depth) < offset)
                {
                    offset = Math.Abs(depth - dep);
                    value = list[i][1];
                }
            }
            return value;
        }

        private static string RunStr(int run) => Convert.ToString(run);
    }
}
