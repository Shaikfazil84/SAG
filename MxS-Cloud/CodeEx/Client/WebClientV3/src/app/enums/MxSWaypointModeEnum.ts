// export enum MxSWaypointModeEnum
// {
// 	[Description("MFM Static")]
// 	WayPoint = 1,
   
// 	[Description("MFM DC")]
// 	DownwardContinuation = 2
// }
// export const MxSWaypointModeEnum = new Map<number, string>([
// 	[1, "MFM Static"],
// 	[2, "MFM DC"],
	
//   ]);

  export enum MxSWaypointModeEnum
{
	"MFM Static" = 1,
	"MFM DC" = 0
}

export enum MxSMFMWaypointMode{
	Waypoint = 1,
	DownwardContinuation = 2
}

export enum MxSIFR1WaypointMode{
	WayPoint = 1,
	DownwardContinuation = 2
}

export const MFMWaypointMode = [
	{name: "MFM Static", value: MxSMFMWaypointMode.Waypoint},
	{name: "MFM DC", value: MxSMFMWaypointMode.DownwardContinuation}
]

export const IFR1WaypointMode = [
	{name: "MFM Static + IFR1 Static", value: MxSIFR1WaypointMode.WayPoint},
	{name: "MFM DC + IFR1 DC", value: MxSIFR1WaypointMode.DownwardContinuation}
]
