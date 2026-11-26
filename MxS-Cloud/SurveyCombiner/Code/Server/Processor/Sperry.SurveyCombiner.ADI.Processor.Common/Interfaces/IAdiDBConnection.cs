using Halliburton.INSITE.ClassAdi;

namespace Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces
{
    public interface IAdiDBConnection
    {
        bool IsConnected();

        bool Intialize();

        AdiDB ADIConnection {  get; }

        string UnitSetName { get; }

        bool QueryVarInfo(string variableName, AdiVariable adiVar);
    }
}
