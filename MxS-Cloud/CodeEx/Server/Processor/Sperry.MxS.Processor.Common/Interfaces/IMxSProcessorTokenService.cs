namespace Sperry.MxS.Processor.Common.Interfaces
{
    public interface IMxSProcessorTokenService
    {
        /// <summary>
        /// Bearer token for Processor to WebApp calls. Prefers the caller's token and falls back to a
        /// cached client-credentials token when the Processor runs without an authenticated HTTP context.
        /// </summary>
        string GetAccessToken();
    }
}
