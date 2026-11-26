// Vendored from DDEService.Common (DDEService.Common.dll). Pure data contract for the
// in-process MATLAB DDE force/rate solver. Namespace preserved so consumers are unchanged.
namespace DDEWebServer.Models
{
    public class DDEBHAModelInputs
    {
        public DDEBHAModelInputs()
        {
            Version = "3";
        }

        public string Version { get; set; }
        public double[] L { get; set; }
        public double[] OD { get; set; }
        public double[] ID { get; set; }
        public double[] E { get; set; }
        public double[] W { get; set; }
        public double[] Pos { get; set; }
        public double[] StabPos { get; set; }

        public double SCE { get; set; }
        public double G1 { get; set; } // Percentage of WOB loss
        public double Actuator { get; set; } //[N]
        public double ActuatorPos { get; set; } //[N]
        public double Theta { get; set; } //[rad]

        public double[] HoleSectionLength { get; set; }
        public double[] HoleSectionOvergauge { get; set; }
        public double[] HoleSectionSize { get; set; }
        public double[] HoleSectionWOB { get; set; }

        public double ToolFaceAngle { get; set; }

        public double[] DLS { get; set; }         // build rate, turn rate

        public double MudWeight { get; set; }

        public double ToolType { get; set; }    //1:Motor, 2: Regulus

        public double BitLocalOvergauge { get; set; }
        public string DDEMode { get; set; }

        public double BoreholeTolerance {  get; set; }
        public double CutoffDistance { get; set; }

        public double MotorPos { get; set; }
        public double BendAngle { get; set; }
        public double LengthBelowMotor { get; set; }
    }
}
