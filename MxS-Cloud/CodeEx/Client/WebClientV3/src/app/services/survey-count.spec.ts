import { MxSState } from '../enums/MxSState';
import { MxSConstant } from '../constants/MxSConstant';

/**
 * Standalone unit tests for survey count logic.
 * These test the core filtering and UTC parsing without bootstrapping Angular.
 */

// ---- Extracted logic under test ----

function parseDateAsUtc(dateTime: string | Date | null | undefined): number {
  if (!dateTime) return 0;
  const str = typeof dateTime === 'string' ? dateTime : dateTime.toISOString();
  if (str.includes('Z') || str.includes('+') || /\d{2}-\d{2}:\d{2}$/.test(str)) {
    return new Date(str).getTime();
  }
  return new Date(str + 'Z').getTime();
}

interface SurveyStub {
  Depth: number;
  DateTime: string;
  CreatedTime: string | Date;
  State: MxSState;
}

interface Baseline {
  depth: number;
  resetTime: number;
}

function findNewSurveys(activeSurveys: SurveyStub[], baseline: Baseline): SurveyStub[] {
  return activeSurveys.filter(survey => {
    const depthCheck = survey.Depth > baseline.depth;
    const timeCheck = baseline.resetTime > 0 && parseDateAsUtc(survey.CreatedTime) > baseline.resetTime;
    return depthCheck || timeCheck;
  });
}

// ---- Tests ----

describe('Survey Count - parseDateAsUtc', () => {
  it('should return 0 for null/undefined', () => {
    expect(parseDateAsUtc(null)).toBe(0);
    expect(parseDateAsUtc(undefined)).toBe(0);
    expect(parseDateAsUtc('')).toBe(0);
  });

  it('should parse ISO string with Z suffix as UTC', () => {
    const result = parseDateAsUtc('2026-05-29T08:25:35.000Z');
    expect(result).toBe(new Date('2026-05-29T08:25:35.000Z').getTime());
  });

  it('should parse ISO string WITHOUT Z suffix as UTC (not local)', () => {
    const withoutZ = parseDateAsUtc('2026-05-29T08:25:35');
    const withZ = parseDateAsUtc('2026-05-29T08:25:35Z');
    expect(withoutZ).toBe(withZ);
  });

  it('should parse Date object correctly', () => {
    const date = new Date('2026-05-29T08:25:35.000Z');
    expect(parseDateAsUtc(date)).toBe(date.getTime());
  });

  it('should handle string with positive timezone offset', () => {
    const result = parseDateAsUtc('2026-05-29T13:55:35+05:30');
    // +05:30 means UTC is 08:25:35
    expect(result).toBe(new Date('2026-05-29T08:25:35.000Z').getTime());
  });
});

describe('Survey Count - findNewSurveys after reset', () => {
  const resetTimeUtc = new Date('2026-05-29T08:25:35.000Z').getTime();

  function makeSurvey(depth: number, dateTime: string, createdTime: string, state = MxSState.Unchanged): SurveyStub {
    return { Depth: depth, DateTime: dateTime, CreatedTime: createdTime, State: state };
  }

  describe('BUG FIX: Reset should give count = 0', () => {
    it('should return 0 after reset when all surveys existed before reset', () => {
      const baseline: Baseline = { depth: 8480, resetTime: resetTimeUtc };
      const surveys = [
        makeSurvey(7246, '2026-05-28T12:31:38', '2026-05-28T12:00:00Z'),
        makeSurvey(7500, '2026-05-28T14:00:00', '2026-05-28T13:30:00Z'),
        makeSurvey(8000, '2026-05-29T06:00:00', '2026-05-29T05:30:00Z'),
        makeSurvey(8385, '2026-05-29T08:47:38', '2026-05-29T07:00:00Z'), // rig clock AHEAD but CreatedTime before reset
        makeSurvey(8480, '2026-05-29T09:00:00', '2026-05-29T08:00:00Z'), // deepest, rig clock ahead but CreatedTime before reset
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(0);
    });

    it('should return 0 even when survey DateTime is in the future (rig clock skew)', () => {
      const baseline: Baseline = { depth: 8480, resetTime: resetTimeUtc };
      // This was the AD-71 bug: DateTime 08:47 > resetTime 08:25, but CreatedTime is before reset
      const surveys = [
        makeSurvey(8385, '2026-05-29T08:47:38', '2026-05-29T08:20:00Z'),  // DateTime AFTER reset, CreatedTime BEFORE
        makeSurvey(8480, '2026-05-29T09:15:00', '2026-05-29T08:10:00Z'),  // DateTime AFTER reset, CreatedTime BEFORE
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(0);
    });
  });

  describe('CLIENT SCENARIO: Shallower surveys after pulling back', () => {
    it('should count survey at shallower depth if created after reset', () => {
      // Rig was at 3500ft, pulled back, took survey at 3400ft AFTER reset
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      const surveys = [
        makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z'),  // existed before reset
        makeSurvey(3400, '2026-05-29T09:00:00', '2026-05-29T09:00:00Z'),  // new survey AFTER reset, shallower
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(1);
      expect(result[0].Depth).toBe(3400);
    });
  });

  describe('CLIENT SCENARIO: New run resurveys from shallower depth', () => {
    it('should count all resurveys from new run created after reset', () => {
      // Rig drilled to 3500ft, came out, started new run resurveying 3000-3500
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      const oldSurveys = [
        makeSurvey(3000, '2026-05-29T06:00:00', '2026-05-29T05:30:00Z'),
        makeSurvey(3200, '2026-05-29T06:30:00', '2026-05-29T06:00:00Z'),
        makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z'),
      ];
      const newRunSurveys = [
        makeSurvey(3000, '2026-05-29T10:00:00', '2026-05-29T10:00:00Z'),
        makeSurvey(3100, '2026-05-29T10:15:00', '2026-05-29T10:15:00Z'),
        makeSurvey(3200, '2026-05-29T10:30:00', '2026-05-29T10:30:00Z'),
        makeSurvey(3300, '2026-05-29T10:45:00', '2026-05-29T10:45:00Z'),
        makeSurvey(3400, '2026-05-29T11:00:00', '2026-05-29T11:00:00Z'),
        makeSurvey(3500, '2026-05-29T11:15:00', '2026-05-29T11:15:00Z'),
      ];
      const allSurveys = [...oldSurveys, ...newRunSurveys];
      const result = findNewSurveys(allSurveys, baseline);
      expect(result.length).toBe(6);  // All 6 new run surveys
    });
  });

  describe('Standard: Deeper surveys always counted', () => {
    it('should count deeper survey even without resetTime', () => {
      const baseline: Baseline = { depth: 3500, resetTime: 0 };
      const surveys = [
        makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z'),
        makeSurvey(3600, '2026-05-29T09:00:00', '2026-05-29T09:00:00Z'),
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(1);
      expect(result[0].Depth).toBe(3600);
    });

    it('should count deeper survey regardless of CreatedTime', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      const surveys = [
        makeSurvey(3600, '2026-05-29T07:00:00', '2026-05-29T06:00:00Z'),  // deeper, CreatedTime before reset
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(1);
    });
  });

  describe('Default baseline (no reset ever clicked)', () => {
    it('should count all surveys when baseline is default', () => {
      const baseline: Baseline = { depth: MxSConstant.DefaultDepth, resetTime: 0 };
      const surveys = [
        makeSurvey(3000, '2026-05-29T06:00:00', '2026-05-29T05:30:00Z'),
        makeSurvey(3200, '2026-05-29T06:30:00', '2026-05-29T06:00:00Z'),
        makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z'),
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(3);
    });
  });

  describe('Deleted surveys excluded', () => {
    it('should not count deleted surveys (filtered before calling findNewSurveys)', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      const allSurveys = [
        makeSurvey(3600, '2026-05-29T09:00:00', '2026-05-29T09:00:00Z', MxSState.Deleted),
        makeSurvey(3700, '2026-05-29T09:30:00', '2026-05-29T09:30:00Z', MxSState.Unchanged),
      ];
      // Simulate the actual service: filter deleted THEN count
      const activeSurveys = allSurveys.filter(s => s.State !== MxSState.Deleted);
      const result = findNewSurveys(activeSurveys, baseline);
      expect(result.length).toBe(1);
      expect(result[0].Depth).toBe(3700);
    });
  });

  describe('Timezone consistency', () => {
    it('should handle CreatedTime without Z suffix (server sends local format)', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      // Server sends "2026-05-29T10:00:00" without Z — must be treated as UTC
      const surveys = [
        makeSurvey(3400, '2026-05-29T10:00:00', '2026-05-29T10:00:00'),  // no Z on CreatedTime
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(1);  // 10:00 UTC > 08:25 UTC
    });

    it('should handle CreatedTime with timezone offset', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      // IST is +05:30, so 13:55:35+05:30 = 08:25:35 UTC — exactly equal, NOT greater
      const surveys = [
        makeSurvey(3400, '2026-05-29T10:00:00', '2026-05-29T13:55:35+05:30'),
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(0);  // equal to resetTime, not greater
    });

    it('should handle CreatedTime as Date object', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      const surveys: SurveyStub[] = [
        { Depth: 3400, DateTime: '2026-05-29T10:00:00', CreatedTime: new Date('2026-05-29T10:00:00Z'), State: MxSState.Unchanged },
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(1);
    });

    it('IST client and UTC client should get the same count', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      // Same survey, CreatedTime without timezone — parseDateAsUtc forces UTC
      const survey = makeSurvey(3400, '2026-05-29T10:00:00', '2026-05-29T10:00:00');
      const parsedTime = parseDateAsUtc(survey.CreatedTime);
      // Must always be 10:00 UTC regardless of local timezone
      expect(parsedTime).toBe(new Date('2026-05-29T10:00:00Z').getTime());
    });
  });

  describe('Edge cases', () => {
    it('should return 0 for empty survey list', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      const result = findNewSurveys([], baseline);
      expect(result.length).toBe(0);
    });

    it('should not count survey at exactly baseline depth', () => {
      const baseline: Baseline = { depth: 3500, resetTime: 0 };
      const surveys = [
        makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z'),
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(0);
    });

    it('should not count survey with CreatedTime exactly equal to resetTime', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      const surveys = [
        makeSurvey(3400, '2026-05-29T08:25:35', '2026-05-29T08:25:35.000Z'),
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(0);  // not strictly greater
    });

    it('should handle null CreatedTime gracefully (parseDateAsUtc returns 0)', () => {
      const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
      const surveys: SurveyStub[] = [
        { Depth: 3400, DateTime: '2026-05-29T09:00:00', CreatedTime: null as any, State: MxSState.Unchanged },
      ];
      const result = findNewSurveys(surveys, baseline);
      expect(result.length).toBe(0);  // 0 is not > resetTime
    });
  });
});
