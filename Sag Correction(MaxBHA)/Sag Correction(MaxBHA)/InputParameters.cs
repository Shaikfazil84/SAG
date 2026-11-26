using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using System.IO;

using GenericBHAModel;
using Halliburton.INSITE.ClassAdi;


namespace Sag_Correction_MaxBHA
{
    public class InputParameters
    {
        string _name = "";
        double _mudWt = 0.0;
        List<HoleConfigData> _holeConfig = new List<HoleConfigData>();

        RSTToolParam _rstParam;

        bool _singleSurvey;
        string _inputDesc1;
        string _outputDesc1;
        string _sensorDesc1;
        double _svyToBit1;
        double _startDepth1;
        double _endDepth1;
        string _inputDesc2;
        string _outputDesc2;
        string _sensorDesc2;
        double _svyToBit2;
        double _startDepth2;
        double _endDepth2;

        bool _useAcal;
        string _acalDesc;

        string _gpToolfaceRec;
        string _gpDeflectionRec;
        string _gpToolfaceDesc;
        string _gpDeflectionDesc;

        bool _useTimeLimit;
        double _timeLimit;
        bool _reprocessAll;
        double _numToReprocess;

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }
        public double MudWeight
        {
            get
            {
                return _mudWt;
            }
            set
            {
                _mudWt = value;
            }
        }
        public List<HoleConfigData> HoleConfig
        {
            get
            {
                return _holeConfig;
            }
            set
            {
                _holeConfig = value;
            }
        }
        //EZPILOT
        public RSTToolParam RSTParameters
        {
            get
            {
                return _rstParam;
            }
            set
            {
                _rstParam = value;
            }
        }
        //SURVEY
        public bool SingleSurvey
        {
            get
            {
                return _singleSurvey;
            }
            set
            {
                _singleSurvey = value;
            }
        }
        public string InputDesc1
        {
            get
            {
                return _inputDesc1;
            }
            set
            {
                _inputDesc1 = value;
            }
        }
        public string OutputDesc1
        {
            get
            {
                return _outputDesc1;
            }
            set
            {
                _outputDesc1 = value;
            }
        }
        public string SensorDesc1
        {
            get
            {
                return _sensorDesc1;
            }
            set
            {
                _sensorDesc1 = value;
            }
        }
        public double SvyToBit1
        {
            get
            {
                return _svyToBit1;
            }
            set
            {
                _svyToBit1 = value;
            }
        }
        public double StartDepth1
        {
            get
            {
                return _startDepth1;
            }
            set
            {
                _startDepth1 = value;
            }
        }
        public double EndDepth1
        {
            get
            {
                return _endDepth1;
            }
            set
            {
                _endDepth1 = value;
            }
        }
        public string InputDesc2
        {
            get
            {
                return _inputDesc2;
            }
            set
            {
                _inputDesc2 = value;
            }
        }
        public string OutputDesc2
        {
            get
            {
                return _outputDesc2;
            }
            set
            {
                _outputDesc2 = value;
            }
        }
        public string SensorDesc2
        {
            get
            {
                return _sensorDesc2;
            }
            set
            {
                _sensorDesc2 = value;
            }
        }
        public double SvyToBit2
        {
            get
            {
                return _svyToBit2;
            }
            set
            {
                _svyToBit2 = value;
            }
        }
        public double StartDepth2
        {
            get
            {
                return _startDepth2;
            }
            set
            {
                _startDepth2 = value;
            }
        }
        public double EndDepth2
        {
            get
            {
                return _endDepth2;
            }
            set
            {
                _endDepth2 = value;
            }
        }
        //ACAL
        public bool UseACAL
        {
            get
            {
                return _useAcal;
            }
            set
            {
                _useAcal = value;
            }
        }
        public string ACALDesc
        {
            get
            {
                return _acalDesc;
            }
            set
            {
                _acalDesc = value;
            }
        }
        //GEOPILOT
        public string GPToolfaceRec
        {
            get
            {
                return _gpToolfaceRec;
            }
            set
            {
                _gpToolfaceRec = value;
            }
        }
        public string GPDeflectionRec
        {
            get
            {
                return _gpDeflectionRec;
            }
            set
            {
                _gpDeflectionRec = value;
            }
        }
        public string GPToolfaceDesc
        {
            get
            {
                return _gpToolfaceDesc;
            }
            set
            {
                _gpToolfaceDesc = value;
            }
        }
        public string GPDeflectionDesc
        {
            get
            {
                return _gpDeflectionDesc;
            }
            set
            {
                _gpDeflectionDesc = value;
            }
        }
        // misc
        public bool UseTimeLimit
        {
            get
            {
                return _useTimeLimit;
            }
            set
            {
                _useTimeLimit = value;
            }
        }
        public double TimeLimit
        {
            get
            {
                return _timeLimit;
            }
            set
            {
                _timeLimit = value;
            }
        }
        public bool ReprocessAll
        {
            get
            {
                return _reprocessAll;
            }
            set
            {
                _reprocessAll = value;
            }
        }
        public double NumToReprocess
        {
            get
            {
                return _numToReprocess;
            }
            set
            {
                _numToReprocess = value;
            }
        }
        

        public InputParameters()
        {

        }

        public static void SerializeParameterList(AdiDB db, string desc, List<InputParameters> parList)
        {
            XmlSerializer ser = new XmlSerializer(typeof(List<InputParameters>), new Type[] { typeof(InputParameters) });
            StringWriter w = new StringWriter();
            ser.Serialize(w, parList);

            string xmlString = w.ToString();
            ASCIIEncoding enc = new ASCIIEncoding();
            byte[] byteArr = enc.GetBytes(xmlString);

            AdiDataSet ds = new AdiDataSet(db, "MaxBHA Param", desc, AdiDataSet.OpenMode.Shared | AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Write | AdiRecord.OpenMode.Create | AdiRecord.OpenMode.NoTruncate);
            ds.Well = db.Well;
            ds.Run = db.Run;
            ds.RealTimeMode = false;

            if (ds.Open())
            {
                try
                {
                    AdiPrivateData pd = new AdiPrivateData(ds);
                    pd.Write("SagInputParameters", byteArr, (uint)byteArr.Length, 0, true);
                }
                catch
                {

                }

                ds.Close();
            }

            ds.Dispose();
        }
        public static List<InputParameters> GetParameterList(AdiDB db, string desc)
        {
            List<InputParameters> parList = new List<InputParameters>();

            AdiDataSet ds = new AdiDataSet(db, "MaxBHA Param", desc, AdiDataSet.OpenMode.Shared | AdiRecord.OpenMode.Read);
            ds.Well = db.Well;
            ds.Run = db.Run;
            ds.RealTimeMode = false;

            if (ds.Open())
            {
                byte[] testArr = new byte[2];     // used to test for data size. 2 is just an arbitrary number of bytes.
                uint nReadSize = 0;
                uint nTotalSize = 0;
                uint nBufSize = 0;

                AdiPrivateData pd = new AdiPrivateData(ds);

                /* need to read twice. First time to get totalsize of data, second time to read data */
                // Reading database - First read
                try
                {
                    pd.Read("SagInputParameters", out testArr, nBufSize, 0, out nReadSize, out nTotalSize);
                }
                catch
                {
                    pd.Dispose();
                    ds.Dispose();
                    return parList;
                }

                nBufSize = (uint)nTotalSize;// get actual data size to be retrieved
                byte[] byteArr = new byte[nTotalSize];

                // Reading database - Second read
                try
                {
                    pd.Read("SagInputParameters", out byteArr, nBufSize, 0, out nReadSize, out nTotalSize);
                }
                catch
                {
                    pd.Dispose();
                    ds.Dispose();
                    return parList;
                }

                pd.Dispose();

                System.Text.UTF8Encoding enc = new System.Text.UTF8Encoding();
                string xmlString = enc.GetString(byteArr);

                XmlSerializer ser = new XmlSerializer(typeof(List<InputParameters>), new Type[] { typeof(InputParameters) });
                TextReader r = new StringReader(xmlString);
                try
                {
                    parList = ser.Deserialize(r) as List<InputParameters>;
                }
                catch
                {
                }
            }
            ds.Dispose();

            return parList;
        }
    }
}
