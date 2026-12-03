using System;
using System.IO;
using Serilog;

namespace Sperry.DDEWebServer.Common
{
    /// <summary>
    /// Helpers for isolating and recovering the MATLAB Compiler Runtime (MCR) extraction cache.
    ///
    /// Why: the MATLAB-compiled assemblies (DDEModelv3, SCMA) extract their CTF archives to a
    /// per-user cache folder on first load. If that cache becomes corrupted (AV quarantine, process
    /// killed mid-extraction, concurrent extraction by a second instance, temp cleaners, ...) every
    /// subsequent start of the server fails until the cache is wiped. By pinning MCR_CACHE_ROOT to an
    /// app-owned, per-port folder and self-healing on init failure we avoid the "works after clearing
    /// %TEMP%" symptom users see.
    /// </summary>
    public static class McrCacheHelper
    {
        private const string McrCacheRootVar = "MCR_CACHE_ROOT";

        /// <summary>
        /// Pin MCR_CACHE_ROOT to an application-owned, per-port folder under LocalAppData.
        /// Must be called before any MATLAB-compiled assembly (DDEModel, ScmaModel, MWArray) is touched.
        /// </summary>
        public static string Configure(int port)
        {
            try
            {
                var root = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Halliburton", "DDEWebServer", "mcrCache", port.ToString());

                Directory.CreateDirectory(root);
                Environment.SetEnvironmentVariable(McrCacheRootVar, root, EnvironmentVariableTarget.Process);
                return root;
            }
            catch (Exception ex)
            {
                // Swallow: if we can't set the cache root, MCR will fall back to %TEMP% and the
                // server can still run. Log once so it is visible during diagnosis.
                try { Log.Warning(ex, "Failed to configure MCR_CACHE_ROOT for port {Port}", port); } catch { }
                return null;
            }
        }

        /// <summary>
        /// Wipe the contents of MCR_CACHE_ROOT. Safe to call when no MCR-loaded object is live in this
        /// process; otherwise file locks will prevent deletion and we'll log and continue.
        /// </summary>
        public static void TryClear()
        {
            var root = Environment.GetEnvironmentVariable(McrCacheRootVar);
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
                return;

            try
            {
                var directories = Directory.GetDirectories(root);
                var files = Directory.GetFiles(root);

                foreach (var d in directories)
                {
                    try { Directory.Delete(d, true); }
                    catch (Exception exDir) { Log.Warning(exDir, "Could not delete MCR cache subfolder {Dir}", d); }
                }
                foreach (var f in files)
                {
                    try { File.Delete(f); }
                    catch (Exception exFile) { Log.Warning(exFile, "Could not delete MCR cache file {File}", f); }
                }
                Log.Information("Cleared MCR cache at {Root}", root);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Failed to clear MCR cache at {Root}", root);
            }
        }
    }
}
