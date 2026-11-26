using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.Odisseus.Models
{  
    public class OdisseusSurvey : RawSurvey
    {
        #region Fields

        private double _highside;
        private double _north;
        private double _east;
        private double _vertical;
        private double _vS;
        private string _message;

        #endregion

        public OdisseusSurvey(RawSurvey rawSurvey):base(rawSurvey)
        {

        }

        #region Properties

        public new double HighSide
        {
            get { return _highside; }
            set
            {
                if (value != _highside)
                {
                    _highside = value;
                }
            }
        }
        public double North
        {
            get { return _north; }
            set
            {
                if (value != _north)
                {
                    _north = value;
                }
            }
        }
        public double East
        {
            get { return _east; }
            set
            {
                if (value != _east)
                {
                    _east = value;
                }
            }
        }
        public double Vertical
        {
            get { return _vertical; }
            set
            {
                if (value != _vertical)
                {
                    _vertical = value;
                }
            }
        }
        public double VS
        {
            get { return _vS; }
            set
            {
                if (value != _vS)
                {
                    _vS = value;
                }
            }
        }
        public string Message
        {
            get { return _message; }
            set
            {
                if (value != _message)
                {
                    _message = value;
                }
            }
        }

        #endregion
    }
}
