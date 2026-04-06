using ActionExposedGRPC;
using BS.ExternalServices.GrpcClients.Models;
using Grpc.Core;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BS.ExternalServices.GrpcClients
{
    public static class ActionItemsOfApisGRPC
    {
        public static async Task<Tuple<string, bool, ResponseGetAllActions?>> GetEndpoints(string host, int port, string serverName, DateTime deadline, CancellationToken token)
        {
            string message = "";
            string url = $"{host}:{port}";

            try
            {
                Channel channel = new Channel(url, ChannelCredentials.Insecure);

                await channel.ConnectAsync();
                Console.WriteLine($"Connected to server: {url}");

                var client = new ActionExposedServiceGRPC.ActionExposedServiceGRPCClient(channel);
                var result = await client.GetActionsAsync(new RequestGetActions(), cancellationToken: token);

                if (result.IsApiHandled && result.IsRequestSuccess)
                {
                    var data = new ResponseGetAllActions
                    {
                        ApiName = result.Data.ApiName,
                        Routes = result.Data.Routes.ToList()
                    };

                    return Tuple.Create(result.Message, true, data);
                }

                message = result.Message + string.Join(", ", result.Exceptions);
                return Tuple.Create(message, false, new ResponseGetAllActions
                {
                    ApiName = result.Data.ApiName,
                    IsWorking = false,
                    Message = message,
                    Routes = result.Data.Routes.ToList()
                });
            }
            catch (RpcException rpcEx)
            {
                message = $"gRPC Error: {rpcEx.Status.Detail}";
                Console.WriteLine($"gRPC Exception: {message}");
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Console.WriteLine($"General Exception: {message}");
            }
            finally
            {
                Console.WriteLine($"URL being used: {url}");
            }

            return Tuple.Create(message, false, (ResponseGetAllActions?)null);
        }
    }
}
