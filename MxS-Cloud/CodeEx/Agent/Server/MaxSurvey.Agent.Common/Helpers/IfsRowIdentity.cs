namespace MaxSurvey.Agent.Common.Helpers
{

    public static class IfsRowIdentity
    {

        public static (double Depth, double Inc, double? Az) Build(double depth, double inc, double? az)
            => (depth, inc, az);
    }
}
