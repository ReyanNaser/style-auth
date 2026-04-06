using Grpc.Core;

namespace BS.ExternalServices
{
    public static class ApiConfigs
    {
        public static class TOTPApiConfig
        {
            public static string Name { get; set; } = "TOTP";
            public static int Port { get; set; } = 6089;
            public static string Host { get; set; } = "totpapi-svc";

        }

        public static class OakenServiceConfig
        {
            public static string ServiceUrl { get; set; } = Environment.GetEnvironmentVariable("OAKEN_SERVICE_URL") ?? "localhost:5089";
        }

    }
}