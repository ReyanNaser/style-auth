using Grpc.Core;
using Microsoft.Extensions.Logging;
using Protos;

namespace BS.ExternalServices.GrpcClients
{
    public class OakenServiceClient
    {
        private readonly ILogger<OakenServiceClient> _logger;

        public OakenServiceClient(ILogger<OakenServiceClient> logger)
        {
            _logger = logger;
        }

        public async Task<(bool Success, string Message, VisitorData? Visitor)> GetVisitorByEmail(string email, string serviceUrl, CancellationToken token)
        {

            try
            {
                Channel channel = new Channel(serviceUrl, ChannelCredentials.Insecure);

                await channel.ConnectAsync();
                _logger.LogInformation("Connected to Oaken Service: {url}", serviceUrl);

                var client = new VisitorServiceGrpc.VisitorServiceGrpcClient(channel);
                var request = new GetVisitorByEmailRequest { Email = email };
                var result = await client.GetVisitorByEmailAsync(request, cancellationToken: token);

                await channel.ShutdownAsync();
                _logger.LogInformation("Disconnected from Oaken Service: {url}", serviceUrl);

                if (result.Success && result.Visitor != null)
                {
                    return (true, result.Message, result.Visitor);
                }

                return (false, result.Message, null);
            }
            catch (RpcException rpcEx)
            {
                string message = $"gRPC Error: {rpcEx.Status.Detail}";
                _logger.LogError("gRPC Exception: {message}", message);
                return (false, message, null);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                _logger.LogError("General Exception: {message}", message);
                return (false, message, null);
            }
        }
    }
}

