using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models.Template;
using Microsoft.Practices.Prism.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Sperry.TempMgr.App.Properties;
using MaxSurvey.Core.Infrastructure.Models;


namespace Sperry.TempMgr.App.Services
{
    [Export(typeof(ITemplatePreviewVerification))]
    public class TemplatePreviewVerificationService : NotificationObject, ITemplatePreviewVerification
    {
        PreviewTemplateValidationModel _validationModel = null;
        Dictionary<string, List<Object>> _duplicates = new Dictionary<string, List<object>>();

        [ImportingConstructor]
        public TemplatePreviewVerificationService()
        {
            ClearData();
            string excelStr  = Resources.ExcelImportValidation;
            Console.WriteLine("TemplatePreviewVerificationService()::excel String:"+ excelStr);

            using (XmlTextReader reader = new XmlTextReader(new System.IO.StringReader(excelStr)))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(PreviewTemplateValidationModel));
                _validationModel = (PreviewTemplateValidationModel)serializer.Deserialize(reader);
            }
        }

        #region InterfaceMethods

        public PreviewCellModel ValidateCellData(object cellValue, string headerName)
        {
            PreviewCellModel cellModel = new PreviewCellModel();
            cellModel.CellValue = cellValue;
            if (cellValue != null)
            {
                if (IsCellValueDataTypeValid(headerName, cellValue, ref cellModel))
                {
                    if (IsCellValueRangeValid(headerName, cellValue, ref cellModel))
                    {
                        if (IsCellValueOptionListValid(headerName, cellValue, ref cellModel))
                        {
                            IsCellValueDuplicateValid(headerName, cellValue, ref cellModel);
                        }
                    }
                }
            }
            return cellModel;
        }

        public bool ClearData()
        {
            if (_duplicates != null)
            {
                _duplicates.Clear();
            }
            return true;
        }

        #endregion InterfaceMethods

        #region HelperMethods

        private bool IsCellValueDuplicateValid(string headerName, object cellValue, ref PreviewCellModel cellModel)
        {
            DuplicateCellValueValidation duplicateValidation =
                _validationModel.DuplicateValidation.FirstOrDefault(duplicate => duplicate.HeaderName.Equals(headerName));
            if (duplicateValidation != null && !DBNull.Value.Equals(cellValue) &&
                !string.IsNullOrEmpty(cellValue.ToString()))
            {
                if (!_duplicates.ContainsKey(headerName))
                {
                    _duplicates.Add(headerName, new List<object>());
                }
                if (_duplicates[headerName].Contains(cellValue))
                {
                    cellModel.CellBackground = duplicateValidation.BackgroundColor;
                    cellModel.CellToolTip = duplicateValidation.ErrorMessage;
                    cellModel.CellForeground = duplicateValidation.ForegroundColor;
                    return false;
                }
                else
                {
                    _duplicates[headerName].Add(cellValue);
                }
            }
            return true;
        }

        private bool IsCellValueOptionListValid(string headerName, object cellValue, ref PreviewCellModel cellModel)
        {
            OptionListCellValueValidation optionListValidation =
                _validationModel.OptionListValidation.FirstOrDefault(
                    optionList => optionList.HeaderName.Equals(headerName));
            if (optionListValidation != null)
            {
                var optionList = optionListValidation.ListOptions.Select(x => x.ToUpper());
                if (!DBNull.Value.Equals(cellValue) &&
                    (!(cellValue is string) || !optionList.Contains((cellValue as string).ToUpper())))
                {
                    cellModel.CellBackground = optionListValidation.BackgroundColor;
                    cellModel.CellToolTip = optionListValidation.ErrorMessage;
                    cellModel.CellForeground = optionListValidation.ForegroundColor;
                    cellModel.HasError = true;
                    return false;
                }
            }
            return true;
        }

        private bool IsCellValueRangeValid(string headerName, object cellValue, ref PreviewCellModel cellModel)
        {
            RangeCellValueValidation rangeValidation =
                _validationModel.RangeValidation.FirstOrDefault(range => range.HeaderName.Equals(headerName));
            if (rangeValidation != null && !DBNull.Value.Equals(cellValue) &&
                !string.IsNullOrEmpty(cellValue.ToString()))
            {
                float convertedVal = System.Convert.ToSingle(cellValue);
                if (convertedVal < rangeValidation.StartValue || convertedVal > rangeValidation.EndValue)
                {
                    cellModel.CellBackground = rangeValidation.BackgroundColor;
                    cellModel.CellToolTip = rangeValidation.ErrorMessage;
                    cellModel.CellForeground = rangeValidation.ForegroundColor;
                    return false;
                }
            }
            return true;
        }

        private bool IsCellValueDataTypeValid(string headerName, object cellValue, ref PreviewCellModel cellModel)
        {
            if (headerName == TemplateConstant.DateTimeVariableName)
            {
                TypeCheckCellValueValidation dateTimeValidator =
                    _validationModel.TypeCheckValidation.FirstOrDefault(
                        validator => validator.HeaderName.Equals(TemplateConstant.DateTimeVariableName));
                if (dateTimeValidator != null && !DBNull.Value.Equals(cellValue) &&
                    !string.IsNullOrEmpty(cellValue.ToString()))
                {
                    DateTime newDateTimeValue = DateTime.MinValue;
                    if (
                        !DateTime.TryParseExact(cellValue.ToString(), MaxSurveyConstants.DefaultDateTimeFormat, null,
                            System.Globalization.DateTimeStyles.None, out newDateTimeValue))
                    {
                        cellModel.CellBackground = dateTimeValidator.BackgroundColor;
                        cellModel.CellForeground = dateTimeValidator.ForegroundColor;
                        cellModel.CellToolTip = dateTimeValidator.ErrorMessage;
                        cellModel.HasError = true;
                        return false;
                    }
                }
            }
            else
            {
                TypeCheckCellValueValidation typeValidator =
                    _validationModel.TypeCheckValidation.FirstOrDefault(
                        validator => validator.HeaderName.Equals(headerName));
                if (typeValidator != null && !DBNull.Value.Equals(cellValue) &&
                    !string.IsNullOrEmpty(cellValue.ToString()) && !TypeChecker(cellValue, typeValidator))
                {
                    cellModel.CellBackground = typeValidator.BackgroundColor;
                    cellModel.CellForeground = typeValidator.ForegroundColor;
                    cellModel.CellToolTip = typeValidator.ErrorMessage;
                    cellModel.HasError = true;
                    return false;
                }
            }
            return true;
        }

        private bool TypeChecker(object value, TypeCheckCellValueValidation typeValidator)
        {
            try
            {
                object o = System.Convert.ChangeType(value, Type.GetType(typeValidator.ValueDataType));
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion HelperMethods

        public string GetOutRangeBackgroundColor()
        {
            var rangeValidation = _validationModel.RangeValidation.First();
            return rangeValidation.BackgroundColor;
        }

        public string GetOutRangeForegroundColor()
        {
            var rangeValidation = _validationModel.RangeValidation.First();
            return rangeValidation.ForegroundColor;
        }


        public string GetChangedValueForegroundColor()
        {
            var valueChangedValidation = _validationModel.ValueChangedValidation.First();
            return valueChangedValidation.ForegroundColor;
        }

        public string GetChangedValueBackgroundColor()
        {
            var valueChangedValidation = _validationModel.ValueChangedValidation.First();
            return valueChangedValidation.BackgroundColor;
        }


        public string GetChangedValueToolTip()
        {
            var valueChangedValidation = _validationModel.ValueChangedValidation.First();
            return valueChangedValidation.ErrorMessage;
        }

        private static bool _listen = true;

        public static bool Listen
        {
            get { return _listen; }
            set { _listen = value; }
        }

        protected override void RaisePropertyChanged(string propertyName)
        {
            if (Listen)
            {
                base.RaisePropertyChanged(propertyName);
            }
        }
    }
}
