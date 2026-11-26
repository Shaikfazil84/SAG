import { MxSNorthReference } from "../enums/MxSNorthReference";
import { MxSIFR1WaypointMode, MxSMFMWaypointMode } from "../enums/MxSWaypointModeEnum";
import { MxSWaypointTypeEnum } from "../enums/MxSWaypointTypeEnum";
import { DataModelBase } from "./DataModelBase";
import { Well } from "./Well";

export class Waypoint extends DataModelBase {
  public WellId: string = '';
  public Well: Well;
  public Name: string = '';
  public StartDepth: string | number = null;
  public IsGeographicLocationInDecimal: boolean = false;
  public EndEditable: boolean = false;
  public ShowEnd: boolean = false;
  public EndDepth: string | number = null;
  public IsStartDepthValid: boolean = false;
  public IsEndDepthValid: boolean = false;
  public Elevation: number = 0
  public Type: MxSWaypointTypeEnum = MxSWaypointTypeEnum.MFM
  public WaypointMode: MxSMFMWaypointMode;
  public IFR1WaypointMode: MxSIFR1WaypointMode = MxSIFR1WaypointMode.WayPoint
  public MeasuredDepth: number = 0;
  public VerticalDepth: number = 0;
  public Latitude: number | null = null;
  public Longitude: number | null = null;
  public Gravity: number = 0
  public CalculatedDate: Date;
  public Source: string = '';
  public GridConvergence: number = 0
  public Btotal: number = 0
  public Dip: number = 0.000;
  public BGGMDeclination: number = 0
  public BGGMDip: number = 0
  public BGGMBTotal: number = 0
  public BGGMTotalCorrection: number = 0
  public IFRDeclination: number = 0
  public IFRDip: number = 0
  public IFRBTotal: number = 0
  public CADecOffset: number = 0
  public CADipOffset: number = 0
  public CABtOffset: number = 0
  public MagneticFieldStrength: number = 0
  public MagneticDipAngle: number = 0
  public MagneticDeclination: number = 0
  public RefDeclination: number = 0
  public RefDip: number = 0
  public RefBTotal: number = 0
  public MagneticModel: string = '';
  public IsForceMagDate: boolean = false;
  public HyperCube: string = '';
  public IFRTotalCorrection: number = 0
  public Deleted: boolean = false;
  public TotalCorrection: number = 0
  public NorthReference = MxSNorthReference.Grid;
  //static WaypointMode: any;
}
