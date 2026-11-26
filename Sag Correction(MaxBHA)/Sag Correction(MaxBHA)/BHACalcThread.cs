using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using GenericBHAModel; 
//using CoAdi;
using Halliburton.INSITE.ClassAdi;
using C1.Win.C1FlexGrid;

namespace Sag_Correction_MaxBHA
{
    public delegate void GetOrigBHA(ref ComplexModel bm);
    //public delegate void SaveCalcResults();

    class BHACalcThread
    {
        public CalculationOption calcOption = CalculationOption.CALC_OPT_FORCE;
        public GetOrigBHA getOriginalBHA;
        //public SaveCalcResults saveCalculationResults;
        public ToolType toolType = ToolType.MOTOR_ROT;
        public ComplexModel bhaModel;
        public SurveyCorrectionCalc SurveyCalc;
        public CalcParams calcResults;
        public UpdateCalcResults updateFlexGrid;
        public UpdateCalcResults updateFinalResults;
        //public IUnitTypes m_uts;
        public Dictionary<string, AdiUnitInfo> m_units;
        private double m_utDepth;//

        public BHACalcThread(Dictionary<string, AdiUnitInfo> Units)
        {
            //xiaobin this.m_uts = m_uts;
            m_units = Units;
            m_utDepth = m_units[Constants.Units.Depth].FromBase(1.0);
        }

        public void CalcModel()
        {
            switch (toolType)
            {
                case ToolType.EZPILOT:
                    bhaModel.ToolType = BHAToolType.EZPilot;
                    break;
                case ToolType.GEOPILOT:
                    bhaModel.ToolType = BHAToolType.GeoPilot;
                    break;
                case ToolType.MOTOR:
                    bhaModel.ToolType = BHAToolType.Motor;
                    bhaModel.Motor.RotaryMode = false;
                    break;
                case ToolType.MOTOR_ROT:
                    bhaModel.ToolType = BHAToolType.Motor;
                    bhaModel.Motor.RotaryMode = true;
                    break;
                case ToolType.ROTARY:
                    bhaModel.ToolType = BHAToolType.None;
                    break;
                case ToolType.VPILOT:
                    bhaModel.ToolType = BHAToolType.VPilot;
                    break;
                case ToolType.REGULUS:
                    bhaModel.ToolType = BHAToolType.Regulus;
                    break;
            }

            SurveyCalc.CalcSurveyCorrect();

            updateFinalResults(calcResults);

            //saveCalculationResults();
        }

        public void ShutdownThreads()
        {
            if(SurveyCalc != null)
            SurveyCalc.ShutdownThreads();
        }
    }




    public class DATA
    {
        public const double INVALID = -999.25;
    }
    public delegate void UpdateCalcResults(CalcParams calcResults);
    public class CalcParams
    {
        public CalculationOption ResultsType;
        public CalculationResult CalcStatus;
        //TODO replace public PredictAheadDataWrap PredictAheadData = new PredictAheadDataWrap();
        public double turnRate = -999.25;
        //Sensitivity Analysis
        //TODO replace public SensitivityArg SensArg = new SensitivityArg();
        public double[] dataSensSource;
	    public double[]	dataSensResult;
        public double[] dataSensResult_pad;
        //Formation Index Log
        //public RtFiLogArg rtFiLogArg = new RtFiLogArg();
        //public bool bAppend = true; 

        public bool UpdateEqRate = false;
        public int progressBarVal = 0;
        public int counter = 0;
        public double[] EQrates = new double[3];
        //Survey Correction
        public List<SurveyCorrectionData> surveyList = new List<SurveyCorrectionData>();
        public bool showSurveyData = true;
        public int surveynumber = 0;
     
        public CalcParams(CalculationOption type)
        {
            ResultsType = type;
            EQrates = new double[3];
        }
        public CalcParams(CalculationOption type, List<SurveyCorrectionData> list, int count)
        {
            ResultsType = type;
            surveyList = list; 
            counter = count;
        }
        public CalcParams(CalculationOption type, List<SurveyCorrectionData> list, int count, int surveynumber, Boolean showsurvey)
        {
            ResultsType = type;
            surveyList = list; 
            counter = count;
            this.surveynumber = surveynumber;
            this.showSurveyData = showsurvey;
        }
    }
     
}
