/**
 * Standalone test runner for survey count logic.
 * Run with: npx ts-node src/app/services/survey-count.test.ts
 */

// ---- Enums/constants inlined to avoid Angular imports ----
const MxSState_Deleted = 2;
const MxSState_Unchanged = 0;
const DefaultDepth = -1.7976931348623157E+308;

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
  CreatedTime: string | Date | null;
  State: number;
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

// ---- Test runner ----
let passed = 0;
let failed = 0;
const failures: string[] = [];

function assert(condition: boolean, testName: string) {
  if (condition) {
    passed++;
    console.log(`  ✓ ${testName}`);
  } else {
    failed++;
    failures.push(testName);
    console.log(`  ✗ FAIL: ${testName}`);
  }
}

function makeSurvey(depth: number, dateTime: string, createdTime: string | Date | null, state = MxSState_Unchanged): SurveyStub {
  return { Depth: depth, DateTime: dateTime, CreatedTime: createdTime, State: state };
}

const resetTimeUtc = new Date('2026-05-29T08:25:35.000Z').getTime();

// ======== parseDateAsUtc tests ========
console.log('\n=== parseDateAsUtc ===');

assert(parseDateAsUtc(null) === 0, 'null returns 0');
assert(parseDateAsUtc(undefined) === 0, 'undefined returns 0');
assert(parseDateAsUtc('') === 0, 'empty string returns 0');

assert(
  parseDateAsUtc('2026-05-29T08:25:35.000Z') === new Date('2026-05-29T08:25:35.000Z').getTime(),
  'ISO string with Z parsed as UTC'
);

assert(
  parseDateAsUtc('2026-05-29T08:25:35') === parseDateAsUtc('2026-05-29T08:25:35Z'),
  'String without Z treated same as with Z (both UTC)'
);

assert(
  parseDateAsUtc(new Date('2026-05-29T08:25:35.000Z')) === new Date('2026-05-29T08:25:35.000Z').getTime(),
  'Date object parsed correctly'
);

assert(
  parseDateAsUtc('2026-05-29T13:55:35+05:30') === new Date('2026-05-29T08:25:35.000Z').getTime(),
  '+05:30 offset correctly converted to UTC'
);

// ======== BUG FIX: Reset should give count = 0 ========
console.log('\n=== BUG FIX: Reset gives count = 0 ===');

{
  const baseline: Baseline = { depth: 8480, resetTime: resetTimeUtc };
  const surveys = [
    makeSurvey(7246, '2026-05-28T12:31:38', '2026-05-28T12:00:00Z'),
    makeSurvey(7500, '2026-05-28T14:00:00', '2026-05-28T13:30:00Z'),
    makeSurvey(8000, '2026-05-29T06:00:00', '2026-05-29T05:30:00Z'),
    makeSurvey(8385, '2026-05-29T08:47:38', '2026-05-29T07:00:00Z'),
    makeSurvey(8480, '2026-05-29T09:00:00', '2026-05-29T08:00:00Z'),
  ];
  assert(findNewSurveys(surveys, baseline).length === 0, 'All surveys existed before reset → count = 0');
}

{
  const baseline: Baseline = { depth: 8480, resetTime: resetTimeUtc };
  const surveys = [
    makeSurvey(8385, '2026-05-29T08:47:38', '2026-05-29T08:20:00Z'),  // DateTime AFTER reset, CreatedTime BEFORE
    makeSurvey(8480, '2026-05-29T09:15:00', '2026-05-29T08:10:00Z'),
  ];
  assert(findNewSurveys(surveys, baseline).length === 0, 'Rig clock ahead (DateTime > reset) but CreatedTime before reset → count = 0');
}

// ======== CLIENT SCENARIO: Shallower survey after pulling back ========
console.log('\n=== CLIENT: Shallower survey after pulling back ===');

{
  const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
  const surveys = [
    makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z'),
    makeSurvey(3400, '2026-05-29T09:00:00', '2026-05-29T09:00:00Z'),  // shallower, created AFTER reset
  ];
  const result = findNewSurveys(surveys, baseline);
  assert(result.length === 1, 'Shallower survey created after reset → counted');
  assert(result[0].Depth === 3400, 'The 3400ft survey is the new one');
}

// ======== CLIENT SCENARIO: New run resurveys ========
console.log('\n=== CLIENT: New run resurveys 3000-3500 ===');

{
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
  const result = findNewSurveys([...oldSurveys, ...newRunSurveys], baseline);
  assert(result.length === 6, 'All 6 new run resurveys counted');
}

// ======== Standard: Deeper surveys ========
console.log('\n=== Standard: Deeper surveys ===');

{
  const baseline: Baseline = { depth: 3500, resetTime: 0 };
  const surveys = [
    makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z'),
    makeSurvey(3600, '2026-05-29T09:00:00', '2026-05-29T09:00:00Z'),
  ];
  const result = findNewSurveys(surveys, baseline);
  assert(result.length === 1, 'Deeper survey counted even without resetTime');
  assert(result[0].Depth === 3600, 'The 3600ft survey is the new one');
}

{
  const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
  const surveys = [
    makeSurvey(3600, '2026-05-29T07:00:00', '2026-05-29T06:00:00Z'),
  ];
  assert(findNewSurveys(surveys, baseline).length === 1, 'Deeper survey counted regardless of CreatedTime');
}

// ======== Default baseline (no reset ever clicked) ========
console.log('\n=== Default baseline (no reset ever) ===');

{
  const baseline: Baseline = { depth: DefaultDepth, resetTime: 0 };
  const surveys = [
    makeSurvey(3000, '2026-05-29T06:00:00', '2026-05-29T05:30:00Z'),
    makeSurvey(3200, '2026-05-29T06:30:00', '2026-05-29T06:00:00Z'),
    makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z'),
  ];
  assert(findNewSurveys(surveys, baseline).length === 3, 'All surveys counted when no reset ever happened');
}

// ======== Deleted surveys ========
console.log('\n=== Deleted surveys excluded ===');

{
  const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
  const allSurveys = [
    makeSurvey(3600, '2026-05-29T09:00:00', '2026-05-29T09:00:00Z', MxSState_Deleted),
    makeSurvey(3700, '2026-05-29T09:30:00', '2026-05-29T09:30:00Z', MxSState_Unchanged),
  ];
  const activeSurveys = allSurveys.filter(s => s.State !== MxSState_Deleted);
  const result = findNewSurveys(activeSurveys, baseline);
  assert(result.length === 1, 'Deleted survey not counted');
  assert(result[0].Depth === 3700, 'Only active 3700ft survey counted');
}

// ======== Timezone consistency ========
console.log('\n=== Timezone consistency ===');

{
  const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
  const surveys = [
    makeSurvey(3400, '2026-05-29T10:00:00', '2026-05-29T10:00:00'),  // no Z on CreatedTime
  ];
  assert(findNewSurveys(surveys, baseline).length === 1, 'CreatedTime without Z suffix treated as UTC → counted');
}

{
  const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
  // IST +05:30: 13:55:35+05:30 = 08:25:35 UTC = exactly resetTime
  const surveys = [
    makeSurvey(3400, '2026-05-29T10:00:00', '2026-05-29T13:55:35+05:30'),
  ];
  assert(findNewSurveys(surveys, baseline).length === 0, 'CreatedTime with IST offset exactly equal to resetTime → NOT counted');
}

{
  const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
  const surveys: SurveyStub[] = [
    { Depth: 3400, DateTime: '2026-05-29T10:00:00', CreatedTime: new Date('2026-05-29T10:00:00Z'), State: MxSState_Unchanged },
  ];
  assert(findNewSurveys(surveys, baseline).length === 1, 'CreatedTime as Date object → counted');
}

{
  const baseline: Baseline = { depth: 3500, resetTime: resetTimeUtc };
  const survey = makeSurvey(3400, '2026-05-29T10:00:00', '2026-05-29T10:00:00');
  const parsedTime = parseDateAsUtc(survey.CreatedTime);
  assert(parsedTime === new Date('2026-05-29T10:00:00Z').getTime(), 'IST and UTC clients get same parsed time');
}

// ======== Edge cases ========
console.log('\n=== Edge cases ===');

assert(findNewSurveys([], { depth: 3500, resetTime: resetTimeUtc }).length === 0, 'Empty survey list → 0');

{
  const surveys = [makeSurvey(3500, '2026-05-29T07:00:00', '2026-05-29T06:30:00Z')];
  assert(findNewSurveys(surveys, { depth: 3500, resetTime: 0 }).length === 0, 'Survey at exactly baseline depth → NOT counted');
}

{
  const surveys = [makeSurvey(3400, '2026-05-29T08:25:35', '2026-05-29T08:25:35.000Z')];
  assert(findNewSurveys(surveys, { depth: 3500, resetTime: resetTimeUtc }).length === 0, 'CreatedTime exactly equal to resetTime → NOT counted');
}

{
  const surveys: SurveyStub[] = [
    { Depth: 3400, DateTime: '2026-05-29T09:00:00', CreatedTime: null, State: MxSState_Unchanged },
  ];
  assert(findNewSurveys(surveys, { depth: 3500, resetTime: resetTimeUtc }).length === 0, 'null CreatedTime → NOT counted (parseDateAsUtc returns 0)');
}

// ======== Summary ========
console.log('\n' + '='.repeat(50));
console.log(`Results: ${passed} passed, ${failed} failed, ${passed + failed} total`);
if (failures.length > 0) {
  console.log('\nFailed tests:');
  failures.forEach(f => console.log(`  ✗ ${f}`));
}
console.log('='.repeat(50));
process.exit(failed > 0 ? 1 : 0);
