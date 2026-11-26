namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class WebhookRouteConstants
    {
        public const string BaseRoute = "api/webhook";
        public const string ReceiveEvent = "{providerCode}";
    }

    public static class WebhookAdminRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;

        public const string GetAllProviders = "WebhookAdmin/GetAllProviders";
        public const string GetProvider = "WebhookAdmin/GetProvider";
        public const string SaveProvider = "WebhookAdmin/SaveProvider";
        public const string DeleteProvider = "WebhookAdmin/DeleteProvider";
        public const string GetProviderWells = "WebhookAdmin/GetProviderWells";
        public const string GetWellMappings = "WebhookAdmin/GetWellMappings";
        public const string SaveWellMapping = "WebhookAdmin/SaveWellMapping";
        public const string DeleteWellMapping = "WebhookAdmin/DeleteWellMapping";
        public const string GetEventsByWell = "WebhookAdmin/GetEventsByWell";
        public const string GetEventsByProvider = "WebhookAdmin/GetEventsByProvider";
        public const string ReconcileProvider = "WebhookAdmin/ReconcileProvider";
    }
}
