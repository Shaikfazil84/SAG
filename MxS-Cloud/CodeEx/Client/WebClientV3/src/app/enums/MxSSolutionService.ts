export enum MxSSolutionService {
	MFM = 1,
	MFMCaz = 17,
	MFMIca = 9,
	MFMCazIca = 25,
	MFMIFR = 3,
	MFMIFRCaz = 19,
	MFMIFRIca = 11,
	MFMIFRCazIca = 27,
	MFMIIFR = 5,
	MFMIIFRCaz = 21,
	MFMIIFRIca = 13,
	MFMIIFRCazIca = 29
}

export const MxSSolutionServiceDescriptions = [
	{ name: "MFM", value: MxSSolutionService.MFM },
	{ name: "MFM+IFR1", value: MxSSolutionService.MFMIFR },
	{ name: "MFM+IFR2", value: MxSSolutionService.MFMIIFR },
	{ name: "MFM+Ica", value: MxSSolutionService.MFMIca },
	{ name: "MFM+IFR1+Ica", value: MxSSolutionService.MFMIFRIca },
	{ name: "MFM+IFR2+Ica", value: MxSSolutionService.MFMIIFRIca },
	{ name: "MFM+Caz", value: MxSSolutionService.MFMCaz },
	{ name: "MFM+IFR1+Caz", value: MxSSolutionService.MFMIFRCaz },
	{ name: "MFM+IFR2+Caz", value: MxSSolutionService.MFMIIFRCaz },
	{ name: "MFM+Caz+Ica", value: MxSSolutionService.MFMCazIca },
	{ name: "MFM+IFR1+Caz+Ica", value: MxSSolutionService.MFMIFRCazIca },
	{ name: "MFM+IFR2+Caz+Ica", value: MxSSolutionService.MFMIIFRCazIca }
];

export function containsService(runService: MxSSolutionService, solutionService: MxSSolutionService): boolean {
	// Handle special case for MFM like the original C# code
	if (solutionService === MxSSolutionService.MFM) {
		return runService === MxSSolutionService.MFM ||
			runService === MxSSolutionService.MFMCaz ||
			runService === MxSSolutionService.MFMCazIca ||
			runService === MxSSolutionService.MFMIca;
	}

	// Get the string names from the descriptions array
	const runServiceName = MxSSolutionServiceDescriptions.find(desc => desc.value === runService)?.name;
	const solutionServiceName = MxSSolutionServiceDescriptions.find(desc => desc.value === solutionService)?.name;

	// Return false if we can't find the service names
	if (!runServiceName || !solutionServiceName) {
		return false;
	}

	// Check if the run service name contains the solution service name
	return runServiceName.includes(solutionServiceName);
}


