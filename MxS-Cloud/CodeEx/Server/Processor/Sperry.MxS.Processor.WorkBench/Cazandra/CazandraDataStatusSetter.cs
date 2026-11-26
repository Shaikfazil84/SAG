using Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    public class CazandraDataStatusSetter
    {
        public static void UpdateDataStatusAndDecle(CazandraUpdateDataStatusParameter parameter)
        {
            var result = parameter.result;
            foreach (var item in result.CazandraRawData)
            {
                SetRawDataStatus(parameter.input, parameter.well, parameter.TheoreticGravity, item);
            }
            foreach (var item in result.CazandraTfcData)
            {
                SetTfcDataStatus(parameter.input, parameter.well, item);
            }
            foreach (var item in result.CazandraTxyData)
            {
                SetTxyDataStatus(parameter.input, parameter.well, item);
            }
            foreach (var item in result.CazandraSfeData)
            {
                SetSfeDataStatus(parameter.input, parameter.well, item);
            }
            foreach (var item in result.CazandraDiyData)
            {
                SetDiyDataStatus(parameter.input, parameter.well, item);
            }
        }

        public static void SetRawDataStatus(List<object> input, Well well, double? theoreticGravity,
            CazandraRawData item)
        {
            item.HsSpreadStatus = CazandraRawDataAnalyzer.GetHSSpreadcStatus(item.HsSpread);
            item.GtStatus = CazandraRawDataAnalyzer.GetGtStatus(item.Gt, theoreticGravity, well.GtQcLimit);
            SetBcDipcStatusBaseOnCazandraSurvey(input, well, item);
            SetGeneralDataStatus(well, item);
            UpdateResultDecleAndConve(item, input);
        }


        public static void SetTfcDataStatus(List<object> input, Well well, CazandraTfcData item)
        {
            SetTfcTxySfeGeneralDataStatus(input, well, item);
            UpdateResultDecleAndConve(item, input);
        }

        public static void SetTxyDataStatus(List<object> input, Well well, CazandraTxyData item)
        {
            SetTfcTxySfeGeneralDataStatus(input, well, item);
            UpdateResultDecleAndConve(item, input);
        }

        public static void SetSfeDataStatus(List<object> input, Well well, CazandraSfeData item)
        {
            if (item.Sx != null)
                item.SxStatus = CazandraSfeDataAnalyzer.GetSxStatus(item.Flag);
            if (item.SxAcc != null)
                item.SxAccStatus = CazandraSfeDataAnalyzer.GetSxStatus(item.Flag);
            if (item.Sy != null)
                item.SyStatus = CazandraSfeDataAnalyzer.GetSyStatus(item.Flag);
            if (item.SyAcc != null)
                item.SyAccStatus = CazandraSfeDataAnalyzer.GetSyStatus(item.Flag);
            SetTfcTxySfeGeneralDataStatus(input, well, item);
            UpdateResultDecleAndConve(item, input);
        }

        public static void SetDiyDataStatus(List<object> input, Well well, CazandraDiyData item)
        {
            SetBcDipcStatusBaseOnCazandraSurvey(input, well, item);
            SetGeneralDataStatus(well, item);
            UpdateResultDecleAndConve(item, input);
        }

        public static void SetTfcTxySfeGeneralDataStatus(List<object> input, Well well,
            CazandraTfcTxySfeDataBase item)
        {
            if (item.dBx != null)
                item.dBxStatus = CazandraDataAnalyzerBase.GetdBxStatus(item.Flag);
            if (item.dBxAcc != null)
                item.dBxAccStatus = CazandraDataAnalyzerBase.GetdBxStatus(item.Flag);
            if (item.dBy != null)
                item.dByStatus = CazandraDataAnalyzerBase.GetdByStatus(item.Flag);
            if (item.dByAcc != null)
                item.dByAccStatus = CazandraDataAnalyzerBase.GetdByStatus(item.Flag);
            SetBcDipcStatusBaseOnCazandraSurvey(input, well, item);
            SetGeneralDataStatus(well, item);
            UpdateResultDecleAndConve(item, input);
        }

        public static void SetBcDipcStatusBaseOnCazandraSurvey(List<object> input, Well well,
            CazandraDataBase item)
        {
            GetDataStatusBaseOnCazandraSurveyParameter parameter =
                CazandraDataStatusParameterBuilder.GetBcParameters(input, item, well);
            item.BcStatus = CazandraDataAnalyzerBase.GetDataStatusBaseOnCazandraSurvey(parameter);
            parameter = CazandraDataStatusParameterBuilder.GetDipcParameters(input, item, well);
            item.DipcStatus = CazandraDataAnalyzerBase.GetDataStatusBaseOnCazandraSurvey(parameter);
            parameter = CazandraDataStatusParameterBuilder.GetBcMavParameters(input, item, well);
            item.BcMavStatus = CazandraDataAnalyzerBase.GetDataStatusBaseOnCazandraSurvey(parameter);
            parameter = CazandraDataStatusParameterBuilder.GetDipcMavParameters(input, item, well);
            item.DipcMavStatus = CazandraDataAnalyzerBase.GetDataStatusBaseOnCazandraSurvey(parameter);
        }

        public static void SetGeneralDataStatus(Well well, CazandraDataBase item)
        {
            item.dBStatus = CazandraRawDataAnalyzer.GetRefStatusByRange(item.dB, well.BtQcLimit);
            item.dDipStatus = CazandraRawDataAnalyzer.GetRefStatusByRange(item.dDip, well.DipQcLimit);
            item.BtDipStatus = CazandraRawDataAnalyzer.GetRefStatusByRange(item.BtDip, well.BtDipQcLimit);
            item.dBMavStatus = CazandraRawDataAnalyzer.GetRefStatusByRange(item.dBMav, well.BtQcLimit);
            item.dDipMavStatus = CazandraRawDataAnalyzer.GetRefStatusByRange(item.dDipMav, well.DipQcLimit);
            item.BtDipMavStatus = CazandraRawDataAnalyzer.GetRefStatusByRange(item.BtDipMav, well.BtDipQcLimit);
        }

        private static void UpdateResultDecleAndConve(CazandraDataBase item, IList<object> inputs)
        {
            List<CazandraSurvey> cazandraSurveys = new List<CazandraSurvey>();
            foreach (var survey in inputs.ToList())
            {
                cazandraSurveys.Add(new CazandraSurvey((CorrectedSurvey)survey));
            }

            var input = cazandraSurveys.FirstOrDefault(survey => survey.Depth.CompareDouble(item.Depth ?? 0) && survey.DateTime == item.DateTime);
            if (input != null)
            {
                item.Decle = input.Decle;
                item.Conve = input.Conve;
            }
        }

        public static void UpdatedBxdBySxSyOfStatisticsDataByItemFlag<T>(System.Collections.Generic.IList<T> inputList) where T : CazandraTfcTxySfeDataBase
        {
            var baseList = ConvertToListOfNewType<T, CazandraTfcTxySfeDataBase>(inputList);
            var count = baseList.Count;
            for (int i = count; i > count - 2; i--)
            {
                SetCazandraDataStatusByByItemFlag(baseList, baseList[i - 1]);
            }
        }

        public static void UpdatedBxdBySxSyOfStatisticsDataByGeneralFlag<T>(System.Collections.Generic.IList<T> inputList, int flag) where T : CazandraTfcTxySfeDataBase
        {
            var baseList = ConvertToListOfNewType<T, CazandraTfcTxySfeDataBase>(inputList);
            var count = baseList.Count;
            for (int i = count; i > count - 2; i--)
            {
                SetCazandraDataStatusByGeneralFlag(baseList[i - 1], flag);
            }
        }

        public static List<TTarget> ConvertToListOfNewType<TSource, TTarget>(System.Collections.Generic.IList<TSource> inputList) where TSource : CazandraTfcTxySfeDataBase where TTarget : CazandraTfcTxySfeDataBase
        {
            var baseList = new List<TTarget>();
            foreach (var item in inputList)
            {
                AddCazandraDataToList(baseList, item as TTarget);
            }
            return baseList;
        }

        public static void SetCazandraDataStatusByByItemFlag<T>(List<T> baseList, T source)
            where T : CazandraTfcTxySfeDataBase
        {
            SetdBxdByStatusByByItemFlag<T>(baseList, source);

            if (source is CazandraSfeData)
            {
                SetSxSyStatusByByItemFlag<T>(baseList, source);
            }
        }

        public static void SetdBxdByStatusByByItemFlag<T>(List<T> baseList, T source) where T : CazandraTfcTxySfeDataBase
        {
            source.dBxStatus = MxSWorkBenchSpecialDataStatus.Normal;
            source.dByStatus = MxSWorkBenchSpecialDataStatus.Normal;
            var matchResult = baseList.FirstOrDefault(c => c.dBxStatus == MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral);
            if (matchResult != null && source.dBx != null)
            {
                source.dBxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
            }
            matchResult = baseList.FirstOrDefault(c => c.dByStatus == MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral);
            if (matchResult != null && source.dBy != null)
            {
                source.dByStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
            }
        }

        public static void SetSxSyStatusByByItemFlag<T>(List<T> baseList, T source) where T : CazandraTfcTxySfeDataBase
        {
            var transformedSource = source as CazandraSfeData;
            if (transformedSource != null)
            {
                var transformedList = ConvertToListOfNewType<T, CazandraSfeData>(baseList);
                transformedSource.SxStatus = MxSWorkBenchSpecialDataStatus.Normal;
                transformedSource.SyStatus = MxSWorkBenchSpecialDataStatus.Normal;
                var matchResult =
                    transformedList.FirstOrDefault(c => c.SxStatus == MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral);
                if (matchResult != null && transformedSource.Sx != null)
                {
                    transformedSource.SxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
                matchResult =
                    transformedList.FirstOrDefault(c => c.SyStatus == MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral);
                if (matchResult != null && transformedSource.Sy != null)
                {
                    transformedSource.SyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
            }
        }

        public static void SetCazandraDataStatusByGeneralFlag<T>(T source, int flag) where T : CazandraTfcTxySfeDataBase
        {
            if (source.dBx != null)
                source.dBxStatus = CazandraDataAnalyzerBase.GetdBxStatus(flag);
            if (source.dBy != null)
                source.dByStatus = CazandraDataAnalyzerBase.GetdByStatus(flag);
            if (source is CazandraSfeData)
            {
                var transformedSource = source as CazandraSfeData;
                if (transformedSource.Sx != null)
                    transformedSource.SxStatus = CazandraSfeDataAnalyzer.GetSxStatus(flag);
                if (transformedSource.Sy != null)
                    transformedSource.SyStatus = CazandraSfeDataAnalyzer.GetSyStatus(flag);
            }
        }

        public static void AddCazandraDataToList<T>(List<T> baseList, T item) where T : CazandraDataBase
        {
            baseList.Add(item as T);
        }
    }
}
