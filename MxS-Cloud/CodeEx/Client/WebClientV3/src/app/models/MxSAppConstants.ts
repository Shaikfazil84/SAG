
export class MxSAppConstants {
  //ChartTypes

  static readonly Azimuth = 'Azimuth'
  static readonly BtDip = 'BT Dip'
  static readonly BTotal = 'BTotal'
  static readonly Declination = 'Declination'
  static readonly Dip = 'Dip'
  static readonly GtvsHsg = 'Gt vs Hsg'
  static readonly BhandBv = 'Bh & Bv'
  static readonly Inclination = 'Inclination'
  static readonly GTotal = 'GTotal'
  static readonly NEVUncertainities='NEV Uncertainties';
  static readonly HLAUncertainties = 'HLA Uncertainties'
  static readonly EllipsoidSemiAxes = 'Ellipsoid Semi Axes'
  static readonly PumpStatusName = "PumpStatus";
  static readonly Horizontal='Horizontal Ellipse Semi Axes';

  //AzimuthChartConstants
  static readonly MMShortCollarAzimuth = 'MFM SC'
  static readonly MMLongCollarAzimuth = 'MFM LC'
  static readonly IFRShortCollarAzimuth = 'IFR1 SC'
  static readonly IFRLongCollarAzimuth = 'IFR1 LC'
  static readonly IIFRShortCollarAzimuth = 'IFR2 SC'
  static readonly IIFRLongCollarAzimuth = 'IFR2 LC'
  static readonly MWDShortCollarAzimuth = 'MWD SC'
  static readonly MWDLongCollarAzimuth = 'MWD LC'
  static readonly MWDIncAzimuth = 'MWD Inc'
  static readonly GxyzIncAzimuth = 'Gxyz Inc'
  static readonly CazAzimuth = 'Caz Az'
  static readonly SolutionAzimuth = 'Solution Az'
  static readonly AzRSSMin = 'Az_RSS'
  static readonly AzRSSMax = 'Az+RSS'
  static readonly AziRSSLimit = 'Azi RSS Limit'

  //BtDipChartConstants
  static readonly MMBtDipLC = "MFM BtDip LC"
  static readonly MMBtDipSC = "MFM BtDip SC"
  static readonly IFRBtDipSC = "IFR1 BtDip SC"
  static readonly IFRBtDipLC = "IFR1 BtDip LC"
  static readonly IIFRBtDipSC = "IFR2 BtDip SC"
  static readonly IIFRBtDipLC = "IFR2 BtDip LC"
  static readonly CazBtDipCalc = "Caz BtDip"
  static readonly BtDipMMLC = "MFM LC"
  static readonly BtDipMMSC = "MFM SC"
  static readonly BtDipGxyzInc = "Gxyz Inc"
  static readonly BtDipSolution = "Solution BtDip"
  static readonly BtDipNomMax = "Nom BtDip QC"
  static readonly MMBtDipQcSC = "MFM BtDip QC SC"
  static readonly MMBtDipQcLC = "MFM BtDip QC LC"
  static readonly IFRBtDipQcLC = "IFR1 BtDip QC LC"
  static readonly IFRBtDipQcSC = "IFR1 BtDip QC SC"
  static readonly IIFRBtDipQcLC = "IFR2 BtDip QC LC"
  static readonly IIFRBtDipQcSC = "IFR2 BtDip QC SC"


  //BTotalChartConstants 
  static readonly MMBTotalBzC = 'MFM Btotal BzC'
  static readonly IFRBTotalBzC = 'IFR1 Btotal BzC'
  static readonly IIFRBTotalBzC = 'IFR2 Btotal BzC'
  static readonly BTotalMeasured = 'Btotal Measured'
  static readonly CazBTotal = 'Caz Bt'
  static readonly MMBTotalNom = 'MFM Bt'
  static readonly IFRBTotalNom = 'IFR1 Bt'
  static readonly IIFRBTotalNom = 'IFR2 Bt'
  static readonly BTotalGxyzInc = 'Gxyz Inc'
  static readonly BTotalMMSC = 'MFM SC'
  static readonly BTotalMMLC = 'MFM LC'
  static readonly BTotalTemperature = 'Temp'
  static readonly BTotalNomBt = 'Nom Bt'
  static readonly BTotalSolutionBt = 'Solution Bt'
  static readonly BTotalNomBtQCMin = 'Nom Bt _QC'
  static readonly BTotalNomBtQCMax = 'Nom Bt +QC'
  static readonly MMBTotalQCMin = 'MFM Bt _QC'
  static readonly MMBTotalQCMax = 'MFM Bt +QC'
  static readonly IFRBTotalQCMin = 'IFR1 Bt _QC'
  static readonly IFRBTotalQCMax = 'IFR1 Bt +QC'
  static readonly IIFRBTotalQCMin = 'IFR2 Bt _QC'
  static readonly IIFRBTotalQCMax = 'IFR2 Bt +QC'




  //DeclinationConstants
  static readonly DecMFM = 'MFM Dec'
  static readonly DecIFR = 'IFR1 Dec'
  static readonly DecIIFR = 'IFR2 Dec'
  static readonly DecNom = 'Nom Dec'

  //DipConstants
  static readonly MMDipNom = 'MFM Dip'
  static readonly MMDipBzC = 'MFM Dip BzC'
  static readonly DipMeasured = 'Dip Measured'
  static readonly IFRDipNom = 'IFR1 Dip'
  static readonly IFRDipBzC = 'IFR1 Dip BzC'
  static readonly IIFRDipNom = 'IFR2 Dip'
  static readonly IIFRDipBzC = 'IFR2 Dip BzC'
  static readonly CazDipCalc = 'CazDipCalc'
  static readonly CazDip = 'Caz Dip'
  static readonly DipGxyzInc = 'Gxyz Inc'
  static readonly DipMMSC = 'MFM SC'
  static readonly DipMMLC = 'MFM LC'
  static readonly DipTemperature = 'Temp'
  static readonly DipNom = 'Nom Dip'
  static readonly DipSolution = 'Solution Dip'
  static readonly DipNomQCMin = 'Nom Dip _QC'
  static readonly DipNomQCMax = 'Nom Dip +QC'
  static readonly MMDipQCMin = 'MFM Dip _QC'
  static readonly MMDipQCMax = 'MFM Dip +QC'
  static readonly IFRDipQCMin = 'IFR1 Dip _QC'
  static readonly IFRDipQCMax = 'IFR1 Dip +QC'
  static readonly IIFRDipQCMin = 'IFR2 Dip _QC'
  static readonly IIFRDipQCMax = 'IFR2 Dip +QC'


  //GtvsHsgConstants
  static readonly GtHsgGTotal = 'Solution Gt';
  static readonly GtHsgIcarusGTotal = 'ICA Gt';
  static readonly GtHsgGTotalNom = 'Nom Gt';
  static readonly GtHsgGTotalQCMin = 'Nom Gt _QC';
  static readonly GtHsgGTotalQCMax = 'Nom Gt +QC';

  //BH and BV Constants
  static readonly BvMeasured = "Bv Measured";
  static readonly BhMeasured = "Bh Measured";
  static readonly MFMBvBzCalc = "MFM Bv Bz Calc";
  static readonly MFMBhBzCalc = "MFM Bh Bz Calc";
  static readonly IFR1BvBzCalc = "IFR1 Bv Bz Calc";
  static readonly IFR1BhBzCalc = "IFR1 Bh Bz Calc";
  static readonly IFR2BvBzCalc = "IFR2 Bv Bz Calc";
  static readonly IFR2BhBzCalc = "IFR2 Bh Bz Calc";
  static readonly CazBh = "Caz Bh";
  static readonly CazBv = "Caz Bv";
  static readonly IFR1Bh = "IFR1 Bh";
  static readonly IFR1Bv = "IFR1 Bv";
  static readonly IFR2Bh = "IFR2 Bh";
  static readonly IFR2Bv = "IFR2 Bv";
  static readonly MFMBh = "MFM Bh";
  static readonly MFMBv = "MFM Bv";
  static readonly SolBv = "Solution Bv";
  static readonly SolBh = "Solution Bh";
  static readonly NomBv = "Nom Bv";
  static readonly NomBh = "Nom Bh";

  //InclinationChartConstants
  static readonly MWDInclination = "MWD Inc";
  static readonly SagInclinationName = "SAG Inc";
  static readonly IcarusGxyzInclination = "ICA Gxyz Inc";
  static readonly GxyzInclinationName = "Gxyz Inc";
  static readonly GxyInclination = "Gxy Inc";
  static readonly GzInclination = "Gz Inc";

  //GTotalChartConstants
  static readonly GtGTotal = "Solution Gt";
  static readonly GtIcarusGTotal = "ICA Gt";
  static readonly GtGTotalNom = "Nom Gt";
  static readonly GtGTotalQCMax = "Nom Gt +QC";
  static readonly GtGTotalQCMin = "Nom Gt _QC";


  //NEVUncertainityConstans 
  static readonly UncertaintySigmaN = "SigmaN";
  static readonly UncertaintySigmaE = "SigmaE";
  static readonly UncertaintySigmaV = "SigmaV";

  //HALUncertainityConstans 
  static readonly UncertaintySigmaH = "SigmaH";
  static readonly UncertaintySigmaL = "SigmaL";
  static readonly UncertaintySigmaA = "SigmaA";

  //HorizontalEllipseConstants
  static readonly UncertaintyHMajSA = "HMajSA";
  static readonly UncertaintyHMinSA = "HMinSA";

  //EllipsoidSemiAxesConstants
  static readonly UncertaintySemiAx1 = "SemiAx1";
  static readonly UncertaintySemiAx2 = "SemiAx2";
  static readonly UncertaintySemiAx3 = "SemiAx3";

}

// Chart Type 0: Azimuth
export class SeriesNAmesConstants {
  static readonly MMShortCollarAzimuth = 'MFM SC'
  static readonly MMLongCollarAzimuth = 'MFM LC'
  static readonly IFRShortCollarAzimuth = 'IFR1 SC'
  static readonly IFRLongCollarAzimuth = 'IFR1 LC'
  static readonly IIFRShortCollarAzimuth = 'IFR2 SC'
  static readonly IIFRLongCollarAzimuth = 'IFR2 LC'
  static readonly CazAzimuth = 'Caz Az'
  static readonly MWDShortCollarAzimuth = 'MWD SC'
  static readonly MWDLongCollarAzimuth = 'MWD LC'
  static readonly MWDIncAzimuth = 'MWD Inc'
  static readonly GxyzIncAzimuth = 'Gxyz Inc'
  static readonly SolutionAzimuth = 'Solution Az'
  static readonly AzRSSMin = 'Az_RSS'
  static readonly AzRSSMax = 'Az+RSS'
  static readonly AziRSSLimit = 'Azi RSS Limit'
}

// Chart Type 1: BT Dip
export class SeriesBtDipConstants {
  static readonly MMBtDipSC = "MFM BtDip SC"
  static readonly MMBtDipLC = "MFM BtDip LC"
  static readonly IFRBtDipSC = "IFR1 BtDip SC"
  static readonly IFRBtDipLC = "IFR1 BtDip LC"
  static readonly IIFRBtDipSC = "IFR2 BtDip SC"
  static readonly IIFRBtDipLC = "IFR2 BtDip LC"
  static readonly CazBtDipCalc = "Caz BtDip"
  static readonly BtDipMMLC = "MFM LC"
  static readonly BtDipMMSC = "MFM SC"
  static readonly BtDipGxyzInc = "Gxyz Inc"
  static readonly BtDipSolution = "Solution BtDip"
  static readonly BtDipNomMax = "Nom BtDip QC"
  static readonly MMBtDipQcSC = "MFM BtDip QC SC"
  static readonly MMBtDipQcLC = "MFM BtDip QC LC"
  static readonly IFRBtDipQcLC = "IFR1 BtDip QC LC"
  static readonly IFRBtDipQcSC = "IFR1 BtDip QC SC"
  static readonly IIFRBtDipQcLC = "IFR2 BtDip QC LC"
  static readonly IIFRBtDipQcSC = "IFR2 BtDip QC SC"
}

// Chart Type 2: BTotal
export class SeriesBTotalConstants {
  static readonly MMBTotalBzC = 'MFM Btotal BzC'
  static readonly IFRBTotalBzC = 'IFR1 Btotal BzC'
  static readonly IIFRBTotalBzC = 'IFR2 Btotal BzC'
  static readonly BTotalMeasured = 'Btotal Measured'
  static readonly CazBTotal = 'Caz Bt'
  static readonly MMBTotalNom = 'MFM Bt'
  static readonly IFRBTotalNom = 'IFR1 Bt'
  static readonly IIFRBTotalNom = 'IFR2 Bt'
  static readonly BTotalGxyzInc = 'Gxyz Inc'
  static readonly BTotalMMSC = 'MFM SC'
  static readonly BTotalMMLC = 'MFM LC'
  static readonly BTotalTemperature = 'Temp'
  static readonly BTotalNomBt = 'Nom Bt'
  static readonly BTotalSolutionBt = 'Solution Bt'
  static readonly BTotalNomBtQCMin = 'Nom Bt _QC'
  static readonly BTotalNomBtQCMax = 'Nom Bt +QC'
  static readonly MMBTotalQCMin = 'MFM Bt _QC'
  static readonly MMBTotalQCMax = 'MFM Bt +QC'
  static readonly IFRBTotalQCMin = 'IFR1 Bt _QC'
  static readonly IFRBTotalQCMax = 'IFR1 Bt +QC'
  static readonly IIFRBTotalQCMin = 'IFR2 Bt _QC'
  static readonly IIFRBTotalQCMax = 'IFR2 Bt +QC'
}

// Chart Type 3: Declination
export class SeriesDeclinationConstants {
  static readonly DecMFM = 'MFM Dec'
  static readonly DecIFR = 'IFR1 Dec'
  static readonly DecIIFR = 'IFR2 Dec'
  static readonly DecNom = 'Nom Dec'
}

// Chart Type 4: Dip
export class SeriesDipConstants {
  static readonly MMDipBzC = 'MFM Dip BzC'
  static readonly IIFRDipBzC = 'IFR2 Dip BzC'
  static readonly IFRDipBzC = 'IFR1 Dip BzC'
  static readonly DipMeasured = 'Dip Measured'
  static readonly CazDip = 'Caz Dip'
  static readonly MMDipNom = 'MFM Dip'
  static readonly IFRDipNom = 'IFR1 Dip'
  static readonly IIFRDipNom = 'IFR2 Dip'
  static readonly DipGxyzInc = 'Gxyz Inc'
  static readonly DipMMSC = 'MFM SC'
  static readonly DipMMLC = 'MFM LC'
  static readonly DipTemperature = 'Temp'
  static readonly DipSolution = 'Solution Dip'
  static readonly DipNom = 'Nom Dip'
  static readonly DipNomQCMin = 'Nom Dip _QC'
  static readonly DipNomQCMax = 'Nom Dip +QC'
  static readonly MMDipQCMin = 'MFM Dip _QC'
  static readonly MMDipQCMax = 'MFM Dip +QC'
  static readonly IFRDipQCMin = 'IFR1 Dip _QC'
  static readonly IFRDipQCMax = 'IFR1 Dip +QC'
  static readonly IIFRDipQCMin = 'IFR2 Dip _QC'
  static readonly IIFRDipQCMax = 'IFR2 Dip +QC'
}

// Chart Type 5: Gt vs Hsg
export class SeriesGtVsHsgConstants {
  static readonly GtHsgGTotal = 'Solution Gt';
  static readonly GtHsgIcarusGTotal = 'ICA Gt';
  static readonly GtHsgGTotalNom = 'Nom Gt';
  static readonly GtHsgGTotalQCMin = 'Nom Gt _QC';
  static readonly GtHsgGTotalQCMax = 'Nom Gt +QC';
}

// Chart Type 6: Bh & Bv
export class SeriesBhBvConstants {
  static readonly BvMeasured = "Bv Measured";
  static readonly BhMeasured = "Bh Measured";
  static readonly MFMBvBzCalc = "MFM Bv Bz Calc";
  static readonly MFMBhBzCalc = "MFM Bh Bz Calc";
  static readonly IFR1BvBzCalc = "IFR1 Bv Bz Calc";
  static readonly IFR1BhBzCalc = "IFR1 Bh Bz Calc";
  static readonly IFR2BvBzCalc = "IFR2 Bv Bz Calc";
  static readonly IFR2BhBzCalc = "IFR2 Bh Bz Calc";
  static readonly CazBh = "Caz Bh";
  static readonly CazBv = "Caz Bv";
  static readonly IFR1Bh = "IFR1 Bh";
  static readonly IFR1Bv = "IFR1 Bv";
  static readonly IFR2Bh = "IFR2 Bh";
  static readonly IFR2Bv = "IFR2 Bv";
  static readonly MFMBh = "MFM Bh";
  static readonly MFMBv = "MFM Bv";
  static readonly SolBv = "Solution Bv";
  static readonly SolBh = "Solution Bh";
  static readonly NomBv = "Nom Bv";
  static readonly NomBh = "Nom Bh";
}

// Chart Type 7: Inclination
export class SeriesInclinationConstants {
  static readonly MWDInclination = "MWD Inc";
  static readonly SagInclinationName = "SAG Inc";
  static readonly IcarusGxyzInclination = "ICA Gxyz Inc";
  static readonly GxyzInclinationName = "Gxyz Inc";
  static readonly GxyInclination = "Gxy Inc";
  static readonly GzInclination = "Gz Inc";
}

// Chart Type 8: GTotal
export class SeriesGTotalConstants {
  static readonly GtGTotal = "Solution Gt";
  static readonly GtIcarusGTotal = "ICA Gt";
  static readonly GtGTotalNom = "Nom Gt";
  static readonly GtGTotalQCMax = "Nom Gt +QC";
  static readonly GtGTotalQCMin = "Nom Gt _QC";
}

// Chart Type 9: NEV Uncertainties
export class SeriesNevConstants {
  static readonly UncertaintySigmaN = "SigmaN";
  static readonly UncertaintySigmaE = "SigmaE";
  static readonly UncertaintySigmaV = "SigmaV";
}

// Chart Type 10: HLA Uncertainties
export class SeriesHaUncertainityConstants {
  static readonly UncertaintySigmaH = "SigmaH";
  static readonly UncertaintySigmaL = "SigmaL";
  static readonly UncertaintySigmaA = "SigmaA";
}

// Chart Type 11: Horizontal Ellipse Semi Axes
export class SeriesHorizontalEclipseConstants {
  static readonly UncertaintyHMajSA = "HMajSA";
  static readonly UncertaintyHMinSA = "HMinSA";
}

// Chart Type 12: Ellipsoid Semi Axes
export class SeriesEllipsoidConstants {
  static readonly UncertaintySemiAx1 = "SemiAx1";
  static readonly UncertaintySemiAx2 = "SemiAx2";
  static readonly UncertaintySemiAx3 = "SemiAx3";
}
