using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using Energistics.DataAccess;
using Energistics.DataAccess.WITSML141;
using Energistics.DataAccess.WITSML141.ComponentSchemas;
using Energistics.DataAccess.WITSML141.ReferenceData;
using Sperry.Witsml.Service.Enums;
using Sperry.Witsml.Service.Models;


namespace Sperry.Witsml.Service
{
    public class SoapConnectionService : ISoapConnectionService
    {
        private WITSMLWebServiceConnection _connection = null;

        public bool CreateWITSMLConnection(WMLSVersionEnum wmlsEnumVersion, WitsmlConnectionInfo commConnection)
        {
            WMLSVersion wmlsVersion = WMLSVersion.WITSML141;
            bool useDefaultNetworkCredentials = false;
            if (string.IsNullOrWhiteSpace(commConnection.Username))
            {
                useDefaultNetworkCredentials = true;
            }

            if (wmlsEnumVersion == WMLSVersionEnum.WITSML131)
            {
                wmlsVersion = WMLSVersion.WITSML131;
            }
            else if (wmlsEnumVersion == WMLSVersionEnum.WITSML141)
            {
                wmlsVersion = WMLSVersion.WITSML141;
            }
            else
            {
                wmlsVersion = WMLSVersion.WITSML20;
            }
            _connection = new WITSMLWebServiceConnection(commConnection.URL, wmlsVersion)
            {
                UseDefaultNetworkCredentials = useDefaultNetworkCredentials,
                Timeout = commConnection.Timeout,
                Proxy = CreateWebProxy(commConnection, useDefaultNetworkCredentials),
                Username = commConnection.Username
            };
            var proxy = CreateWebProxy(commConnection, useDefaultNetworkCredentials);
            _connection.Timeout = commConnection.Timeout;
            //connection.AcceptCompressedResponses = connection.SoapAcceptCompressedResponses;
            //connection.CompressRequests = connection.SoapRequestCompressionMethod == CompressionMethods.Gzip;
            _connection.CompressRequests = false;
            _connection.SetPassword(commConnection.Password);
            _connection.AcceptInvalidCertificate = commConnection.AcceptInvalidCertificate;
            _connection.IsPreAuthenticationEnabled = commConnection.PreAuthenticate;
            SetServerCertificateValidation(commConnection);
            if (!string.IsNullOrWhiteSpace(_connection.Username))
            {
                if (_connection.IsPreAuthenticationEnabled)
                {
                    _connection.Headers = GetAuthorizationHeader(commConnection);
                }
                //else
                //{
                //    connection.Username = connection.Username;
                //    connection.SetSecurePassword(connection.SecurePassword);
                //}
            }
            bool result = !string.IsNullOrEmpty(_connection.GetVersion());
            if (!result)
            {
                _connection = null;
            }
            return result;
        }

        public string GetVersion()
        {
            return _connection.GetVersion();
        }

        public WellList GetWellListIds()
        {
            WellList list = new WellList();

            list.Well = new List<Well>();
            list.Well.Add(new Well());

            return _connection.Read(list,
                new Dictionary<string, string>() { { "returnElements", "id-only" } });
        }

        public LogList GetLogListIds(string wellId, string wellBoreId, LogIndexType indexType)
        {
            LogList logList = new LogList();
            logList.Log = new List<Log>();
            logList.Log.Add(new Log()
            {
                UidWell = wellId,
                UidWellbore = wellBoreId,
                Uid = "",
                NameWell = "",
                NameWellbore = "",
                Name = "",
                IndexType = indexType
            });

            return GetLogList(logList, "requested");
        }

        public LogList GetLogIndexes(string wellId, string wellBoreId, string logId, LogIndexType indexType)
        {
            LogList logList = new LogList();
            logList.Log = new List<Log>();
            logList.Log.Add(new Log()
            {
                UidWell = wellId,
                UidWellbore = wellBoreId,
                Uid = logId,
                NameWell = "",
                NameWellbore = "",
                Name = "",
                IndexType = indexType,
                StartIndex = new GenericMeasure() { Uom = "", Value = 0 },
                EndIndex = new GenericMeasure() { Uom = "", Value = double.MaxValue },
                StartDateTimeIndex = "",
                EndDateTimeIndex = "",

            });
            return GetLogList(logList, "requested");
        }

        public LogList GetLogData(string wellId, string wellBoreId, string logId, LogIndexType indexType)
        {
            LogList logList = new LogList();
            logList.Log = new List<Log>();
            logList.Log.Add(new Log()
            {
                UidWell = wellId,
                UidWellbore = wellBoreId,
                Uid = logId,
                NameWell = "",
                NameWellbore = "",
                Name = "",
                IndexType = indexType
            });
            return GetLogList(logList, "all");
        }

        public LogList GetDepthBasedLogDataPoints(string wellId, string wellBoreId, string logId, GenericMeasure startIndex, GenericMeasure endIndex)
        {
            LogList logList = new LogList();
            logList.Log = new List<Log>();
            logList.Log.Add(new Log()
            {
                UidWell = wellId,
                UidWellbore = wellBoreId,
                Uid = logId,
                NameWell = "",
                NameWellbore = "",
                Name = "",
                IndexType = LogIndexType.measureddepth,
                StartIndex = startIndex,
                EndIndex = endIndex,
                StepIncrement = new RatioGenericMeasure(),
                Direction = LogIndexDirection.unknown,
                IndexCurve = "",
                NullValue = "",
                LogParam = new List<IndexedObject>(),
                LogData = new List<LogData>()
                    {
                        new LogData()
                        {
                            MnemonicList = "",
                            UnitList = "",
                            Data = new List<string>(){""}
                        }
                    }
            });
            return GetLogList(logList, "requested");
        }

        public LogList GetTimeBasedLogDataPoints(string wellId, string wellBoreId, string logId, string startDateTimeIndex, string endDateTimeIndex)
        {
            LogList logList = new LogList();
            logList.Log = new List<Log>();
            logList.Log.Add(new Log()
            {
                UidWell = wellId,
                UidWellbore = wellBoreId,
                Uid = logId,
                NameWell = "",
                NameWellbore = "",
                Name = "",
                IndexType = LogIndexType.datetime,
                StepIncrement = new RatioGenericMeasure(),
                StartDateTimeIndex = startDateTimeIndex,
                EndDateTimeIndex = endDateTimeIndex,
                Direction = LogIndexDirection.increasing,
                IndexCurve = "",
                NullValue = "",
                LogData = new List<LogData>()
                    {
                        new LogData()
                        {
                            MnemonicList = "",
                            UnitList = "",
                            Data = new List<string>(){""}
                        }
                    }
            });
            return GetLogList(logList, "requested");
        }

        public Dictionary<string, List<LogList>> GetLogHeadersPerWellbore(string wellId)
        {
            Dictionary<string, List<LogList>> logHeaders = new Dictionary<string, List<LogList>>();
            WellboreList wellboreList = GetWellboreListIds(wellId);
            foreach (Wellbore wellbore in wellboreList.Wellbore)
            {
                if (!logHeaders.ContainsKey(wellbore.Uid))
                {
                    logHeaders.Add(wellbore.Uid, new List<LogList>());
                }
                LogList timeLogList = GetLogListIds(wellId, wellbore.Uid, LogIndexType.datetime);
                foreach (Log log in timeLogList.Log)
                {
                    LogList logList = GetLogHeader(wellId, wellbore.Uid, log.Uid, LogIndexType.datetime);
                    if (logList != null)
                    {
                        logHeaders[wellbore.Uid].Add(logList);
                    }
                }
                LogList depthLogList = GetLogListIds(wellId, wellbore.Uid, LogIndexType.measureddepth);
                foreach (Log log in depthLogList.Log)
                {
                    LogList logList = GetLogHeader(wellId, wellbore.Uid, log.Uid, LogIndexType.measureddepth);
                    if (logList != null)
                    {
                        logHeaders[wellbore.Uid].Add(logList);
                    }
                }
            }
            return logHeaders;
        }

        public Dictionary<string, List<LogList>> GetAllLogHeadersPerWellbore(string wellId)
        {
            Dictionary<string, List<LogList>> logHeaders = new Dictionary<string, List<LogList>>();
            WellboreList wellboreList = GetWellboreListIds(wellId);
            foreach (Wellbore wellbore in wellboreList.Wellbore)
            {
                if (!logHeaders.ContainsKey(wellbore.Uid))
                {
                    logHeaders.Add(wellbore.Uid, new List<LogList>());
                }
                LogList timeLogList = GetLogListIds(wellId, wellbore.Uid, LogIndexType.datetime);
                foreach (Log log in timeLogList.Log)
                {
                    LogList logList = GetLogHeader(wellId, wellbore.Uid, log.Uid, LogIndexType.datetime);
                    if (logList != null)
                    {
                        logHeaders[wellbore.Uid].Add(logList);
                    }
                }
                LogList depthLogList = GetLogListIds(wellId, wellbore.Uid, LogIndexType.measureddepth);
                foreach (Log log in depthLogList.Log)
                {
                    LogList logList = GetLogHeader(wellId, wellbore.Uid, log.Uid, LogIndexType.measureddepth);
                    if (logList != null)
                    {
                        logHeaders[wellbore.Uid].Add(logList);
                    }
                }
            }
            return logHeaders;
        }

        public LogList GetLogHeader(string wellId, string wellBoreId, string logId, LogIndexType indexType)
        {
            LogList logList = new LogList();
            logList.Log = new List<Log>();
            logList.Log.Add(new Log()
            {
                UidWell = wellId,
                UidWellbore = wellBoreId,
                Uid = logId,
                NameWell = "",
                NameWellbore = "",
                Name = "",
                IndexType = indexType
            });
            return GetLogList(logList, "header-only");
        }

        public Dictionary<string, List<TrajectoryList>> GetTrajectoryHeadersPerWellbore(string wellId)
        {
            Dictionary<string, List<TrajectoryList>> trajectoryHeaders = new Dictionary<string, List<TrajectoryList>>();
            WellboreList wellboreList = GetWellboreListIds(wellId);
            foreach (Wellbore wellbore in wellboreList.Wellbore)
            {
                if (!trajectoryHeaders.ContainsKey(wellbore.Uid))
                {
                    trajectoryHeaders.Add(wellbore.Uid, new List<TrajectoryList>());
                }
                TrajectoryList trajectoryList = GetTrajectoryIds(wellId, wellbore.Uid);
                foreach (Trajectory log in trajectoryList.Trajectory)
                {
                    TrajectoryList trajectoryHeader = GetTrajectoryHeaders(wellId, wellbore.Uid, log.Uid);
                    if (trajectoryHeader != null)
                    {
                        trajectoryHeaders[wellbore.Uid].Add(trajectoryHeader);
                    }
                }
            }
            return trajectoryHeaders;
        }

        public TrajectoryList GetTrajectoryIds(string wellId, string wellboreId)
        {
            TrajectoryList trajectoryList = new TrajectoryList();
            trajectoryList.Trajectory = new List<Trajectory>();
            trajectoryList.Trajectory.Add(new Trajectory()
            {
                UidWell = wellId,
                UidWellbore = wellboreId,
                Uid = "",
                NameWell = "",
                NameWellbore = "",
                Name = "",
            });
            return GetTrajectoryList(trajectoryList, "id-only");
        }

        public TrajectoryList GetTrajectoryData(string wellId, string wellboreId, string trajectoryId)
        {
            TrajectoryList trajectoryList = new TrajectoryList();
            trajectoryList.Trajectory = new List<Trajectory>();
            trajectoryList.Trajectory.Add(new Trajectory()
            {
                UidWell = wellId,
                UidWellbore = wellboreId,
                Uid = trajectoryId,
                NameWell = "",
                NameWellbore = "",
                Name = "",
            });
            return GetTrajectoryList(trajectoryList, "all");
        }

        public TrajectoryList GetTrajectoryHeaders(string wellId, string wellboreId, string trajectoryId)
        {
            TrajectoryList trajectoryList = new TrajectoryList();
            trajectoryList.Trajectory = new List<Trajectory>();
            trajectoryList.Trajectory.Add(new Trajectory()
            {
                UidWell = wellId,
                UidWellbore = wellboreId,
                Uid = trajectoryId,
                NameWell = "",
                NameWellbore = "",
                Name = "",
            });
            return GetTrajectoryList(trajectoryList, "header-only");
        }

        public WellboreList GetWellHoleDepth(string wellId, string wellBoreId)
        {
            WellboreList wellBoreList = new WellboreList();
            wellBoreList.Wellbore = new List<Wellbore>();
            wellBoreList.Wellbore.Add(new Wellbore()
            {
                UidWell = wellId,
                Uid = wellBoreId,
                NameWell = "",
                Name = "",
                MD = new MeasuredDepthCoord()
            });
            return GetWellboreList(wellBoreList, "requested");
        }

        public WellboreList GetWellboreListIds(string wellId)
        {
            WellboreList wellBoreList = new WellboreList();
            wellBoreList.Wellbore = new List<Wellbore>();
            wellBoreList.Wellbore.Add(new Wellbore());
            wellBoreList.Wellbore[0].UidWell = wellId;
            return GetWellboreList(wellBoreList, "all");
        }

        #region SupportMethods

        private LogList GetLogList(LogList logList, string optionsIn)
        {
            DateTime startTime = DateTime.Now;
            logList = _connection.Read(logList, new Dictionary<string, string>() { { "returnElements", optionsIn } });
            return logList;
        }

        private TrajectoryList GetTrajectoryList(TrajectoryList logList, string optionsIn)
        {
            DateTime startTime = DateTime.Now;
            logList = _connection.Read(logList, new Dictionary<string, string>() { { "returnElements", optionsIn } });
            return logList;
        }

        private WellboreList GetWellboreList(WellboreList wellBoreList, string optionsIn)
        {
            DateTime startTime = DateTime.Now;
            wellBoreList = _connection.Read(wellBoreList, new Dictionary<string, string>() { { "returnElements", optionsIn } });
            return wellBoreList;
        }

        private IDictionary<string, string> GetAuthorizationHeader(WitsmlConnectionInfo connection)
        {
            return connection.IsAuthenticationBasic
                   ? Energistics.Etp.Security.Authorization.Basic(connection.Username, connection.Password)
                   : Energistics.Etp.Security.Authorization.Bearer(connection.JsonWebToken);
        }

        private WebProxy CreateWebProxy(WitsmlConnectionInfo connection, bool useDefaultCredentials)
        {
            if (string.IsNullOrWhiteSpace(connection.ProxyAddress)) return null;

            var proxy = connection.ProxyAddress.Contains("://")
                ? new WebProxy(new Uri(connection.ProxyAddress))
                : new WebProxy(connection.ProxyAddress, connection.ProxyPort);

            if (!string.IsNullOrWhiteSpace(connection.ProxyUserName) &&
                !string.IsNullOrWhiteSpace(connection.ProxyPassword))
            {
                proxy.Credentials = new NetworkCredential(connection.ProxyUserName, connection.ProxyPassword);
            }

            proxy.UseDefaultCredentials = useDefaultCredentials;

            return proxy;
        }

        private void SetServerCertificateValidation(WitsmlConnectionInfo connection)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            if (connection.AcceptInvalidCertificate)
            {
                ServicePointManager.ServerCertificateValidationCallback =
                    ValidateServerCertificate;
            }
            else
            {
                ServicePointManager.ServerCertificateValidationCallback = null;
            }
        }

        private static bool ValidateServerCertificate(
            object sender,
            System.Security.Cryptography.X509Certificates.X509Certificate certificate,
            System.Security.Cryptography.X509Certificates.X509Chain chain,
            System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            if (sslPolicyErrors != System.Net.Security.SslPolicyErrors.None)
            {
                System.Diagnostics.Trace.TraceWarning(
                    $"SSL certificate validation: Policy errors encountered - {sslPolicyErrors}");
            }
            return true;
        }

        #endregion SupportMethods
    }
}
