using Halliburton.INSITE.ClassAdi;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;

namespace Sperry.SurveyCombiner.ADI.Processor.DataReader
{
    public class AdiDBConnection : IAdiDBConnection
    {
        private const string EnglishUnitSet = "English";
        private AdiDB _adiDB = null;
        private AdiEventHandler _adiEvent = null;
        private string _unitset = EnglishUnitSet;
        private object _lock = new object();

        public string UnitSetName => _unitset;
        public AdiDB ADIConnection
        {
            get
            {
                if (_adiDB == null || !_adiDB.IsConnected())
                {
                    InitADIConnection();
                }
                return _adiDB;
            }
        }

        public AdiDBConnection()
        {   }

        public bool IsConnected()
        {
            return _adiDB != null && _adiDB.IsConnected();
        }
        public bool Intialize()
        {
            InitADIConnection();
            return true;
        }

        public bool QueryVarInfo(string variableName, AdiVariable adiVar)
        {
            return _adiDB.QueryVarInfo(variableName, adiVar);
        }

        private void InitADIConnection()
        {
            _adiDB = new AdiDB(true);
            _adiDB.SilentMode = true;
            _adiDB.Initialize();
            _adiEvent = new AdiEventHandler();
            _adiEvent.UnitSetChangeEvent += new AdiEventHandler.OnUnitSetChangeHandler(adiEvent_UnitSetChangeEvent);
            _adiDB.EventHandler = _adiEvent;
            _unitset = _adiDB.UnitSetName;
        }

        private void adiEvent_UnitSetChangeEvent()
        {
            lock (_lock)
            {
                _unitset = _adiDB.UnitSetName;
            }
        }
    }
}
