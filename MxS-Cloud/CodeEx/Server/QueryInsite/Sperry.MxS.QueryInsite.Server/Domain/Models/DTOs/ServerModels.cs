using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Sperry.MxS.QueryInsite.Server.Domain.Models.DTOs
{
    #region Request/Response Models

    /// <summary>
    /// Request model for connecting to an INSITE server
    /// </summary>
    public class ServerConnectionRequest
    {
        /// <summary>
        /// IP address of the INSITE server (e.g., 192.168.1.100 or -LOCAL-)
        /// </summary>
        [Required(ErrorMessage = "IP address is required")]
        [DefaultValue("192.168.1.100")]
        public string IpAddress { get; set; }

        /// <summary>
        /// Username for server authentication (leave empty for local server)
        /// </summary>
        [DefaultValue("admin")]
        public string Username { get; set; }

        /// <summary>
        /// Password for server authentication (leave empty for local server)
        /// </summary>
        [DefaultValue("")]
        public string Password { get; set; }
    }

    /// <summary>
    /// Request model for selecting a server from the list
    /// </summary>
    public class SelectServerRequest
    {
        /// <summary>
        /// IP address of the server to select
        /// </summary>
        [Required(ErrorMessage = "IP address is required")]
        [DefaultValue("192.168.1.100")]
        public string IpAddress { get; set; }
    }

    /// <summary>
    /// Data transfer object for server connection information
    /// </summary>
    public class ServerConnectionDto
    {
        /// <summary>
        /// IP address of the INSITE server
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// Username used for authentication
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Display name for the server connection
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Indicates if this is a local server connection
        /// </summary>
        public bool IsLocal { get; set; }

        /// <summary>
        /// Last time this server was used
        /// </summary>
        public DateTime LastUsed { get; set; }

        /// <summary>
        /// Domain name if available
        /// </summary>
        public string DomainName { get; set; }
    }

    /// <summary>
    /// Result from server browse dialog
    /// </summary>
    public class ServerBrowseResult
    {
        /// <summary>
        /// Server address selected from dialog
        /// </summary>
        public string ServerAddress { get; set; }

        /// <summary>
        /// Domain name entered by user
        /// </summary>
        public string DomainName { get; set; }

        /// <summary>
        /// Whether the dialog was cancelled
        /// </summary>
        public bool Cancelled { get; set; }
    }

    #endregion

    #region Domain Discovery Models

    /// <summary>
    /// Represents an Insite Domain with its servers
    /// </summary>
    public class InsiteDomain
    {
        /// <summary>
        /// Domain name (e.g., "VSOFTWARECONSUL")
        /// </summary>
        public string DomainName { get; set; }

        /// <summary>
        /// List of server IPs/hostnames in this domain
        /// </summary>
        public List<string> Servers { get; set; }

        /// <summary>
        /// Number of servers in this domain
        /// </summary>
        public int ServerCount => Servers?.Count ?? 0;

        public InsiteDomain()
        {
            Servers = new List<string>();
        }

        public InsiteDomain(string domainName, List<string> servers)
        {
            DomainName = domainName;
            Servers = servers ?? new List<string>();
        }
    }

    /// <summary>
    /// Represents a server connection information
    /// </summary>
    public class InsiteServerInfo
    {
        /// <summary>
        /// Server IP address or hostname
        /// </summary>
        public string Server { get; set; }

        /// <summary>
        /// Domain the server belongs to
        /// </summary>
        public string Domain { get; set; }

        /// <summary>
        /// Whether the server is currently connected
        /// </summary>
        public bool IsConnected { get; set; }

        /// <summary>
        /// Current well name on this server (if connected)
        /// </summary>
        public string CurrentWell { get; set; }
    }

    /// <summary>
    /// Domain-Server mapping for caching
    /// </summary>
    public class DomainServerMapping
    {
        public string ServerAddress { get; set; }
        public string DomainName { get; set; }
        public DateTime LastAccessed { get; set; }
        public int AccessCount { get; set; }
    }

    #endregion
}
