using Grpc.Core;

using BS.Services.NotificationManagementService;
using Auth.Middlewares;
using BS.Services.NotificationManagementService.Models.Request;
using NotificationGRPCService;

namespace Auth.GrpcServices.NotificationService
{
    public class NotificationGrpcImpl :NotificationGRPCServiceContract.NotificationGRPCServiceContractBase
    {
        INotificationManagementService _notificationManagementService;
       

        public NotificationGrpcImpl(INotificationManagementService notificationManagementService)
        {
            _notificationManagementService = notificationManagementService;
           
        }

        public override async Task<NotificationAddResponse> SendNotification(NotificationAddRequest grpcRequest, ServerCallContext context)
        {
            try
            {
                DateTime time = DateTime.UtcNow;
                RequestAddNotification restRequest = new RequestAddNotification()
                {
                    Title = grpcRequest.Title,
                    Message = grpcRequest.Message,
                    Description = grpcRequest.Description,
                    At = time,
                    TargetNamespace = grpcRequest.TargetNamespace,
                    SendToUserType = grpcRequest.SendToUserType,
                    Tag = grpcRequest.SendToUserType,
                    UserId = grpcRequest.UserId
                };

                var restResponse = await _notificationManagementService.AddNotification(restRequest, grpcRequest.UserId, context.CancellationToken);

                NotificationAddResponse grpcResponse = new NotificationAddResponse()
                {
                    Message = "Added",
                    Success = true
                };

                return grpcResponse;
            }
            catch (Exception e)
            {

                return new NotificationAddResponse()
                {
                    Success = false,
                    Message = e.Message,
                };
            }
            
            

            
        }
    }
}
