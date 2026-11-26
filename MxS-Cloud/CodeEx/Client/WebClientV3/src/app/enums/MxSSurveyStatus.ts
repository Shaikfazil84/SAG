export enum MxSSurveyStatus
{
	New = 0,
	Processed = 1,
	Error = 2,
	BackCorrected = 3,
	WaitObs = 4,
	WaitObsOver5Minutes = 5,
	WaitObsOver10Minutes = 6,
	WaitObsOver20Minutes = 7,
}