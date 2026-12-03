namespace GenericBHAModel.DDE
{
    /// <summary>
    /// Pluggable force/rate solver for RSS (Regulus) tools. Takes the serialized
    /// <see cref="DDEBHAModelConfig"/> JSON and returns the serialized <see cref="DDEBHAModelResult"/>
    /// JSON — the same wire format as the HTTP DDE server. A null return signals failure.
    /// Implementations may run MATLAB in-process (no HTTP) or forward to a remote service.
    /// </summary>
    public interface IDdeForceSolver
    {
        string Force(string requestJson);
        string Rate(string requestJson);
    }
}
