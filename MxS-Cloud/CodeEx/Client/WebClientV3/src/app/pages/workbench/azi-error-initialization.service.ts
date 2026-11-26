import { Injectable } from '@angular/core';
import { DynamicQCService } from 'src/app/services/DynamicQCService';
import * as _ from 'lodash';

/**
 * AziError Initialization Service
 * Matches WPF's AziErrorSettingViewModel.Initialize() pattern
 * Initializes Solution properties BEFORE API call
 */
@Injectable({
  providedIn: 'root'
})
export class AziErrorInitializationService {

  constructor(private dynamicQCService: DynamicQCService) {}

  /**
   * Main initialization method matching WPF Initialize() sequence
   * Returns initialized solution ready for API call
   */
  async initializeAziErrorSolution(
    solution: any,
    well: any,
    surveys: any[]
  ): Promise<any> {
    if (!solution || !well) {
      console.warn('[AziErrorInit] Missing solution or well data');
      return solution;
    }

    // Deep clone to avoid modifying original (matching WPF DataModelHelper.DeepClone)
    const initializedSolution = _.cloneDeep(solution);

    // Step 1: Pull magnetic settings from Well
    this.pullMagneticSettings(initializedSolution, well);

    // Step 2: Set declination option (matching WPF)
    initializedSolution.IsDeclinationOption = true;
    initializedSolution.IsTotalDeclinationOption = false;

    // Step 3: Set UseNominalValues to true (matching WPF default)
    initializedSolution.UseNominalValuesForAziError = true;

    // Step 4: Set mode to BasicMode (0)
    initializedSolution.SelectedMode = 0;

    // Step 5: Load IPM settings (Dynamic QC parameters)
    await this.loadIPMSettings(initializedSolution);

    // Step 6: Calculate CertainityValue from Sigma (matching WPF UpdateCertainityValueFromSigmaValue)
    this.updateCertainityValueFromSigmaValue(initializedSolution);

    // Step 7: Calculate total declination error
    this.updateTotalDeclinationError(initializedSolution, well);

    // Step 8: Prepare surveys (set per-survey properties)
    if (surveys && surveys.length > 0) {
      this.prepareSurveys(initializedSolution, well, surveys);
    }

    // Step 9: Remove ALL circular references to avoid JSON serialization errors
    this.removeCircularReferences(initializedSolution);
    return initializedSolution;
  }

  /**
   * Pull magnetic settings from Well (matching WPF PullMagneticSettings)
   */
  private pullMagneticSettings(solution: any, well: any): void {
    solution.AziErrorBe = well.BTotal ?? 0;
    solution.AziErrorDipe = well.Dip ?? 0;
    solution.AziErrorDecle = well.Declination ?? 0;
    solution.AziErrorGridConvergence = well.GridConvergence ?? 0;
  }

  /**
   * Load IPM settings (Dynamic QC parameters) matching WPF LoadIPMSettingsOption
   */
  private async loadIPMSettings(solution: any): Promise<void> {
    try {
      // Get Dynamic QC parameters from service
      const params = await this.dynamicQCService.getDynamicQCParameters(
        solution.MagneticReference ?? null,
        solution.AziType ?? null,
        solution.MSA ?? null
      );

      // Set all error parameters (matching WPF UpdateErrorParamaters)
      solution.AziErrordBz = params.DBzMod ?? 0.0;
      solution.AziErrordBe = params.DBe ?? 0.0;
      solution.AziErrordDipe = params.DDipe ?? 0.0;
      solution.AziErrorSxy = params.Sxy ?? 0.0;
      solution.AziErrorDEC = params.DEC ?? 0.0;
      solution.AziErrorDBH = params.DBH ?? 0.0;
      solution.AziErrorBGm = params.BGm ?? 0.0;
      solution.AziErrorSigma = solution.AziErrorSigma ?? 2.0; // Preserve existing or default
      solution.AziErrorSelectedAziType = solution.AziType ?? 0;

      // Set IPM Tool Code
      if (params.IPMToolCode) {
        solution.IPMToolCode = params.IPMToolCode;
      }
    } catch (error) {
      console.error('[AziErrorInit] Error loading Dynamic QC parameters:', error);
      // Set default values on error
      this.setDefaultDynamicQCValues(solution);
    }
  }

  /**
   * Set default Dynamic QC values if API fails
   */
  private setDefaultDynamicQCValues(solution: any): void {
    solution.AziErrordBz = 0.0;
    solution.AziErrordBe = 0.0;
    solution.AziErrordDipe = 0.0;
    solution.AziErrorSxy = 0.0;
    solution.AziErrorDEC = 0.0;
    solution.AziErrorDBH = 0.0;
    solution.AziErrorBGm = 0.0;
    solution.AziErrorSigma = 2.0;
  }

  /**
   * Calculate CertainityValue from Sigma (matching WPF UpdateCertainityValueFromSigmaValue)
   * Matches CalcHelper.GetCertainityValueFromSigmaValue()
   * Formula: CertainityValue = erf(sigma / sqrt(2)) * 100
   */
  private updateCertainityValueFromSigmaValue(solution: any): void {
    const sigma = solution.AziErrorSigma ?? 2.0;
    
    // Calculate CertainityValue using error function
    // Formula: erf(sigma / sqrt(2)) * 100
    const certainityValue = this.getCertainityValueFromSigmaValue(sigma);
    
    solution.CertainityValue = certainityValue;
  }

  /**
   * Calculate certainity value from sigma value
   * Matches WPF CalcHelper.GetCertainityValueFromSigmaValue()
   */
  private getCertainityValueFromSigmaValue(sigma: number): number {
    // erf(sigma / sqrt(2)) * 100
    const value = sigma / Math.sqrt(2);
    const erfValue = this.erf(value);
    return erfValue * 100.0;
  }

  /**
   * Error function (erf) implementation
   * Approximation using Abramowitz and Stegun formula
   */
  private erf(x: number): number {
    // Constants for approximation
    const a1 =  0.254829592;
    const a2 = -0.284496736;
    const a3 =  1.421413741;
    const a4 = -1.453152027;
    const a5 =  1.061405429;
    const p  =  0.3275911;

    // Save the sign of x
    const sign = x >= 0 ? 1 : -1;
    x = Math.abs(x);

    // A&S formula 7.1.26
    const t = 1.0 / (1.0 + p * x);
    const y = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.exp(-x * x);

    return sign * y;
  }

  /**
   * Calculate total declination error (matching WPF UpdateTotalDeclinationError)
   * Formula: ben = BTotal * cos(Dip in radians)
   *          dDecle = sqrt((DBH / ben)² + DEC²)
   */
  private updateTotalDeclinationError(solution: any, well: any): void {
    if (solution.IsTotalDeclinationOption) {
      // If using total declination option, don't calculate
      return;
    }

    const btotal = solution.UseNominalValuesForAziError ? well.BTotal : solution.AziErrorBe;
    const dip = solution.UseNominalValuesForAziError ? well.Dip : solution.AziErrorDipe;
    const dbh = solution.AziErrorDBH ?? 0;
    const dec = solution.AziErrorDEC ?? 0;

    solution.AziErrordDecle = this.calculateTotalDeclinationError(btotal, dip, dbh, dec);
  }

  /**
   * Calculate total declination error formula
   */
  private calculateTotalDeclinationError(btotal: number, dip: number, dbh: number, dec: number): number {
    const ben = btotal * Math.cos(dip * Math.PI / 180.0);
    
    if (Math.abs(ben) > 0.001) {
      return Math.sqrt(Math.pow(dbh / ben, 2) + Math.pow(dec, 2));
    }
    
    return 0.0;
  }

  /**
   * Prepare surveys - set per-survey properties (matching WPF UpdateSurveyInputs)
   */
  private prepareSurveys(solution: any, well: any, surveys: any[]): void {
    for (const survey of surveys) {
      this.updateSurveyNominalInputs(solution, well, survey);
      this.updateSurveyAzInc(solution, well, survey);
    }
  }

  /**
   * Update survey nominal inputs (matching WPF UpdateSurveyNominalInputs)
   */
  private updateSurveyNominalInputs(solution: any, well: any, survey: any): void {
    if (!solution.UseNominalValuesForAziError) {
      // Use constant values from Solution
      survey.AziErrorBe = solution.AziErrorBe;
      survey.AziErrorDecle = solution.AziErrorDecle;
      survey.AziErrorDipe = solution.AziErrorDipe;
      survey.AziErrorConve = solution.AziErrorGridConvergence;
    } else {
      // Use magnetic parameters from survey or well
      // In Angular, surveys may have NomBt, NomDip, NomDeclination, NomGrid
      survey.AziErrorBe = survey.NomBt ?? well.BTotal ?? 0;
      survey.AziErrorDecle = survey.NomDeclination ?? well.Declination ?? 0;
      survey.AziErrorDipe = survey.NomDip ?? well.Dip ?? 0;
      survey.AziErrorConve = survey.NomGrid ?? well.GridConvergence ?? 0;
    }

    // Set dDecle per survey
    if (solution.IsTotalDeclinationOption) {
      survey.AziErrordDecle = solution.AziErrordDecle;
    } else {
      survey.AziErrordDecle = this.calculateTotalDeclinationError(
        survey.AziErrorBe,
        survey.AziErrorDipe,
        solution.AziErrorDBH ?? 0,
        solution.AziErrorDEC ?? 0
      );
    }
  }

  /**
   * Update survey azimuth and inclination (matching WPF UpdateSurveyAzInc)
   */
  private updateSurveyAzInc(solution: any, well: any, survey: any): void {
    // For initial load, use survey's existing values
    // The backend will calculate proper AziError values
    const totalCorrection = this.getTotalCorrection(well, survey);
    
    if (survey.SolInc !== undefined) {
      survey.AziErrorInclination = survey.SolInc;
    }
    
    if (survey.SolAzm !== undefined) {
      const nominalCorrection = this.getNominalTotalCorrection(well, survey);
      survey.AziErrorAzimuthMagnetic = survey.SolAzm - nominalCorrection;
      survey.AziErrorAzimuth = survey.AziErrorAzimuthMagnetic + totalCorrection;
    }
  }

  /**
   * Get total correction based on NorthReference (matching WPF GetTotalCorrection)
   */
  private getTotalCorrection(well: any, survey: any): number {
    if (!well || !well.NorthReference) {
      return 0.0;
    }

    const NorthReference = {
      Grid: 2,
      True: 1,
      Magnetic: 0
    };

    switch (well.NorthReference) {
      case NorthReference.Grid:
        return (survey.AziErrorDecle ?? 0) - (survey.AziErrorConve ?? 0);
      case NorthReference.True:
        return survey.AziErrorDecle ?? 0;
      case NorthReference.Magnetic:
        return 0.0;
      default:
        return 0.0;
    }
  }

  /**
   * Get nominal total correction
   */
  private getNominalTotalCorrection(well: any, survey: any): number {
    // This would need the nominal magnetic parameters
    // For now, return 0 as it will be calculated by backend
    return 0.0;
  }

  /**
   * Remove circular references from solution to allow JSON serialization
   * Backend doesn't need these navigation properties - it will load them from DB
   */
  private removeCircularReferences(solution: any): void {
    // Remove Run property (circular: Solution -> Run -> Solutions -> Solution)
    if (solution.Run) {
      delete solution.Run;
    }

    // Remove ASAPreconditionRules (circular: Solution -> ASAPreconditionRules -> Solution)
    if (solution.ASAPreconditionRules) {
      delete solution.ASAPreconditionRules;
    }

    // Remove ASARules (circular: Solution -> ASARules -> Solution)
    if (solution.ASARules) {
      delete solution.ASARules;
    }

    // Remove any other navigation properties that might cause issues
    if (solution.IFR1Waypoint) {
      delete solution.IFR1Waypoint;
    }

    if (solution.ASAReports) {
      delete solution.ASAReports;
    }
  }
}
