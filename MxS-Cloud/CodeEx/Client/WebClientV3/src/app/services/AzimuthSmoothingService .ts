import { Injectable } from '@angular/core';
@Injectable({
  providedIn: 'root'
})

export class AzimuthSmoothingService {
  private static smoothAngleList(inputList: number[], min: number, max: number): number[] {
    if (isNaN(min) && isNaN(max)) {
      return this.autoSmoothAngle(inputList);
    }

    return this.smoothAngleWithRange(inputList, min, max);
  }

  private static autoSmoothAngle(inputList: number[]): number[] {
    const rangedAngleList = inputList.map(p => p % 360);

    const negativeNumbersAmount = rangedAngleList.filter(p => p <= 0).length;
    const positiveNumbersAmount = rangedAngleList.filter(p => p >= 0).length;

    if (negativeNumbersAmount === rangedAngleList.length ||
      positiveNumbersAmount === rangedAngleList.length) {
      return this.totalSmooth(rangedAngleList);
    }

    const min = Math.min(...rangedAngleList);
    const max = Math.max(...rangedAngleList);

    if (Math.abs(max - min) <= 180) {
      return rangedAngleList;
    }

    return this.autoSmooth(positiveNumbersAmount >= negativeNumbersAmount, rangedAngleList);
  }

  private static totalSmooth(angles: number[]): number[] {
    const min = Math.min(...angles);
    const max = Math.max(...angles);

    if (Math.abs(max - min) <= 180) {
      return angles;
    }

    if (max > 180) {
      return angles.map(a => a > 180 ? a - 360 : a);
    }

    if (min < -180) {
      return angles.map(a => a < -180 ? a + 360 : a);
    }

    return angles;
  }

  private static autoSmooth(positive: boolean, rangedAngleList: number[]): number[] {
    const firstSmooths = positive
      ? rangedAngleList.map(p => p < 0 ? p + 360 : p)
      : rangedAngleList.map(p => p > 0 ? p - 360 : p);

    return this.totalSmooth(firstSmooths);
  }

  private static smoothAngleWithRange(inputList: number[], min: number, max: number): number[] {
    const result: number[] = [];
    let positiveBoundryValue: boolean | null = null;

    if (min < 0 && max > 0) {
      const countPositive = inputList.filter(angle => angle % 360 >= max).length;
      const countNegative = inputList.filter(angle => angle % 360 < min).length;

      positiveBoundryValue = countPositive >= countNegative;
    }

    for (const angle of inputList) {
      let rangedAngle = angle;
      if (angle > 360 || angle < -360) {
        rangedAngle = angle % 360;
      }

      if (rangedAngle < min) {
        rangedAngle += 360;
      } else if (rangedAngle > max) {
        rangedAngle -= 360;
      }

      if (rangedAngle === min && positiveBoundryValue !== null && !positiveBoundryValue) {
        rangedAngle += 360;
      }
      if (rangedAngle === max && positiveBoundryValue !== null && positiveBoundryValue) {
        rangedAngle -= 360;
      }

      result.push(rangedAngle);
    }

    return result;
  }

  public static azimuthSmooth(rawAzimuths: number[], minAz: number, maxAz: number): number[] {
    const rawAziList = [...rawAzimuths];
    return this.smoothAngleList(rawAziList, minAz, maxAz);
  }
}
