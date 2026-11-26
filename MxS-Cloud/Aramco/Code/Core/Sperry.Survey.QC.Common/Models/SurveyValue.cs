using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models
{
    public class SurveyValue
    {
        private double? _Value;

        private string _Error;

        public double? Value
        {
            get
            {
                return _Value;
            }
            set
            {
                _Value = value;
            }
        }

        public string Error
        {
            get
            {
                return _Error;
            }
            set
            {
                _Error = value;
            }
        }

        public SurveyValue(double? value, string error)
        {
            _Value = value;
            _Error = error;
        }
    }
}
