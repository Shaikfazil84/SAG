// Vendored from DDEService.Common (DDEService.Common.dll). Namespace preserved so consumers are unchanged.
namespace DDEService.Common
{
    public class DDECollar
    {
        public double Position { get; set; }
        public double Length { get; set; }
        public double E { get; set; }
        public double W { get; set; }
        public double OD { get; set; }
        public double ID { get; set; }
        public bool IsStabilizer { get; set; }
        public double Force { get; set; }
        public double BuildForce { get; set; }
        public double TurnForce { get; set; }
        public double ForceAngle { get; set; }

        public DDECollar()
        {
            IsStabilizer = false;
        }
    }
}
