namespace Sperry.Survey.QC.Witsml.Common.Interfaces
{
    public interface IJobManagerService
    {
        bool StartProcessing();
        
        bool StopProcessing();
    }
}