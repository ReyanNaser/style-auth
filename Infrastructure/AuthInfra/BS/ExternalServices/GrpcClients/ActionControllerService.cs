using ActionExposedGRPC;
using BS.ExternalServices.GrpcClients.Models;
using EndpointGRPC.Exposed;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BS.ExternalServices.GrpcClients
{
    public class ActionControllerService : IActionControllerService
    {
        private const int DefaultTimeoutInSeconds = 45;
        private static readonly int TimeoutInSeconds = ParseTimeout();

        public async Task<List<ResponseGetAllActions>> GetAllActionsOfAllApis(string apiBaseName, Assembly assembly, Type iFeature, CancellationToken token)
        {
            var response = new List<ResponseGetAllActions>();

            // Add local API endpoints
            AddLocalApiEndpoints(apiBaseName, assembly, iFeature, response);

            // Fetch actions from other APIs
            var apiActions = await FetchActionsFromOtherApis(token);

            // Merge results
            response.AddRange(apiActions);

            return response;
        }

        private static int ParseTimeout()
        {
            var timeoutValue = Environment.GetEnvironmentVariable("TimeoutInSeconds");
            if (int.TryParse(timeoutValue, out int parsedTimeout))
            {
                return parsedTimeout;
            }
            return DefaultTimeoutInSeconds;
        }

        private void AddLocalApiEndpoints(string apiBaseName, Assembly assembly, Type iFeature, List<ResponseGetAllActions> response)
        {
            var apiEndpoints = ExposedAllEndpoints.GetAllActions(apiBaseName, assembly, iFeature);

            response.Add(new ResponseGetAllActions
            {
                ApiName = apiBaseName,
                Routes = apiEndpoints,
                IsWorking = true,
                Message = string.Empty
            });
        }

        private async Task<List<ResponseGetAllActions>> FetchActionsFromOtherApis(CancellationToken token)
        {
            var apiList = Environment.GetEnvironmentVariable("APIList");
            if (string.IsNullOrEmpty(apiList))
            {
                return new List<ResponseGetAllActions>();
            }

            var tasks = CreateApiTasks(apiList, token);

            try
            {
                var results = await Task.WhenAll(tasks);

                return results.Select(result => new ResponseGetAllActions
                {
                    ApiName = result.Item3.ApiName,
                    Routes = result.Item3.Routes,
                    IsWorking = result.Item2,
                    Message = result.Item1
                }).ToList();
            }
            catch (Exception ex)
            {
                return new List<ResponseGetAllActions>
                {
                    new ResponseGetAllActions
                    {
                        ApiName = "Unknown",
                        Routes = new List<string>(),
                        IsWorking = false,
                        Message = $"Error: {ex.Message}"
                    }
                };
            }
        }

        private List<Task<Tuple<string, bool, ResponseGetAllActions>>> CreateApiTasks(string apiList, CancellationToken token)
        {
            var tasks = new List<Task<Tuple<string, bool, ResponseGetAllActions>>>();
            var timeout = TimeSpan.FromSeconds(TimeoutInSeconds);

            foreach (var api in apiList.Split("|", StringSplitOptions.RemoveEmptyEntries))
            {
                var config = api.Split(":");
                if (config.Length != 2 || !int.TryParse(config[1], out int port))
                {
                    continue; // Skip malformed configurations
                }

                string ip = config[0];
                string server = $"{ip}:{port}";

                tasks.Add(AsyncTimeoutHelper.RunWithTimeout(
                    ct => ActionItemsOfApisGRPC.GetEndpoints(ip, port, server, DateTime.UtcNow.AddSeconds(TimeoutInSeconds), ct),
                    timeout,
                    Tuple.Create($"Time Expired for {server} API.", false, new ResponseGetAllActions
                    {
                        ApiName = ApiConfigs.TOTPApiConfig.Name,
                        Routes = new List<string>()
                    }),
                    token));
            }

            return tasks;
        }
    }
}
