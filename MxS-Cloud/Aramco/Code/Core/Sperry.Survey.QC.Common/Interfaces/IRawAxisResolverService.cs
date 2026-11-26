namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface IRawAxisResolverService
    {
        double[] AutoRawFormat(double Inc, double Azi, double HSG, double Bt, double Dip, double A1, double A2, double A3, double M1, double M2, double M3);
    }
}