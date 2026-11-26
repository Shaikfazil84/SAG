using Mapster;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.WorkBench.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    public class CazandraDataAnalyzerBase
    {
        private const short dBxOutLimitFlagBit = 1;
        private const short dByOutLimitFlagBit = 2;

        public static CazandraSurvey GetCazandraData(List<object> inputSurveys, double depth,DateTime dateTime)
        {
            foreach (CorrectedSurvey item in inputSurveys)
            {
                CazandraSurvey survey = new CazandraSurvey(item);
                if (survey.Depth.CompareDouble(depth) && survey.DateTime == dateTime)
                    return survey;
            }
            return null;
        }

        public static MxSWorkBenchSpecialDataStatus GetdBxStatus(int flag)
        {
            return GetGeneralStatusByBitGet(flag, dBxOutLimitFlagBit);
        }

        public static MxSWorkBenchSpecialDataStatus GetdByStatus(int flag)
        {
            return GetGeneralStatusByBitGet(flag, dByOutLimitFlagBit);
        }

        public static MxSWorkBenchSpecialDataStatus GetGeneralStatusByBitGet(int flag, int flagBit)
        {
            return CalcHelper.BitGet(flag, flagBit)
                ? MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral
                : MxSWorkBenchSpecialDataStatus.Normal;
        }

        public static MxSWorkBenchSpecialDataStatus GetRefStatusByRange(double first, double second, double range)
        {
            return Math.Abs(first - second) > range
                ? MxSWorkBenchSpecialDataStatus.OutOfLimitRef
                : MxSWorkBenchSpecialDataStatus.Normal;
        }

        public static MxSWorkBenchSpecialDataStatus GetRefStatusByRange(double? value, double range)
        {
            var returnValue = MxSWorkBenchSpecialDataStatus.Normal;
            if (value != null)
            {
                returnValue = Math.Abs(value.Value) > range
                    ? MxSWorkBenchSpecialDataStatus.OutOfLimitRef
                    : MxSWorkBenchSpecialDataStatus.Normal;
            }
            return returnValue;
        }

        public static MxSWorkBenchSpecialDataStatus GetDataStatusBaseOnCazandraSurvey(GetDataStatusBaseOnCazandraSurveyParameter parameter)
        {
            var returnValue = MxSWorkBenchSpecialDataStatus.Normal;
            if (parameter != null)
            {
                if (parameter.Depth != null && parameter.ValueToCheck != null)
                {
                    var cazData = GetCazandraData(parameter.InputSurveys, (double)parameter.Depth, parameter.DateTime);
                    if (cazData != null)
                    {
                        var targetValue = parameter.Selector(cazData);
                        if (targetValue != null)
                        {
                            returnValue = GetRefStatusByRange(targetValue.Value, parameter.ValueToCheck.Value,
                                parameter.Range);
                        }
                    }
                }
            }
            return returnValue;
        }
    }
}
