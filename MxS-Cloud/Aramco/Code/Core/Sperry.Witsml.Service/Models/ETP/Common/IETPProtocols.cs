namespace Sperry.Witsml.Service.Models.ETP
{
    /// <summary>
    /// Defines common properties and methods related to ETP protocols.
    /// </summary>
    public interface IETPProtocols
    {
        /// <summary>
        /// Gets the Core protocol identifier.
        /// </summary>
        int Core { get; }

        /// <summary>
        /// Gets the ChannelStreaming protocol identifier.
        /// </summary>
        int ChannelStreaming { get; }

        /// <summary>
        /// Gets the ChannelDataFrame protocol identifier.
        /// </summary>
        int ChannelDataFrame { get; }

        /// <summary>
        /// Gets the ChannelSubscribe protocol identifier.
        /// </summary>
        int ChannelSubscribe { get; }

        /// <summary>
        /// Gets the ChannelDataLoad protocol identifier.
        /// </summary>
        int ChannelDataLoad { get; }

        /// <summary>
        /// Gets the Discovery protocol identifier.
        /// </summary>
        int Discovery { get; }

        /// <summary>
        /// Gets the DiscoveryQuery protocol identifier.
        /// </summary>
        int DiscoveryQuery { get; }

        /// <summary>
        /// Gets the Store protocol identifier.
        /// </summary>
        int Store { get; }

        /// <summary>
        /// Gets the StoreNotification protocol identifier.
        /// </summary>
        int StoreNotification { get; }

        /// <summary>
        /// Gets the StoreQuery protocol identifier.
        /// </summary>
        int StoreQuery { get; }

        /// <summary>
        /// Gets the GrowingObject protocol identifier.
        /// </summary>
        int GrowingObject { get; }

        /// <summary>
        /// Gets the GrowingObjectNotification protocol identifier.
        /// </summary>
        int GrowingObjectNotification { get; }

        /// <summary>
        /// Gets the GrowingObjectQuery protocol identifier.
        /// </summary>
        int GrowingObjectQuery { get; }

        /// <summary>
        /// Gets the DataArray protocol identifier.
        /// </summary>
        int DataArray { get; }
    }
}