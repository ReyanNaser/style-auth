using System.Threading.Tasks;
using Grpc.Core;
using Protos;
using BS.Services.UserService.Models;
using BS.Services.UserService.Models.Request;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using BS.Services.RoleService.Models.Request;
using System.Reflection.Metadata.Ecma335;
using BS.CustomExceptions.Common;

namespace Infrastructure.AuthInfra.BS.GrpcServices
{
    public class UserServiceGrpcImpl : UserServiceGrpc.UserServiceGrpcBase
    {
        private readonly IUserService _userService;
        private readonly IServiceProvider _serviceProvider;

        public UserServiceGrpcImpl(IUserService userService, IServiceProvider serviceProvider)
        {
            _userService = userService;
            _serviceProvider = serviceProvider;
        }
        public override async Task<AddUserResponseGrpc> GetUser(EmptyRequest request, ServerCallContext context)
        {
            return new AddUserResponseGrpc
            {
                Success = true,
                Message = "GetUser method called",
                UserId = "sample-user-id"
            };

        }
        public override async Task<AddUserResponseGrpc> AddUser(AddUserRequestGrpc request, ServerCallContext context)
        {
            var cancellationToken = context.CancellationToken;
            var addUserRequest = new RequestAddUser
            {
                Email = request.Email,
                Name = request.Name,
                Password = request.Password,
                ConfirmedPassword = request.ConfirmedPassword,
                IsRefreshTokenRevokable = request.IsRefreshTokenRevokable,
                ExpiryDate = DateTime.TryParse(request.ExpiryDate, out var dt) ? dt : DateTime.UtcNow,
                //RoleIds = request.RoleIds.ToList(),
                UserType = request.UserType
            };
            try
            {
                // You may want to get updatedBy from context (e.g., claims)
                var updatedBy = "grpc";
                var result = await _userService.AddUserWithId(addUserRequest, updatedBy, cancellationToken);
                // If you want to return the userId, you need to get it from addUserRequest or the service
                return new AddUserResponseGrpc
                {
                    Success = result.Success,
                    Message = result.Success ? "User added successfully" : "Failed to add user",
                    UserId = result.Success ? result.UserId : ""
                };
            }
            catch (Exception ex)
            {
                return new AddUserResponseGrpc
                {
                    Success = false,
                    Message = ex.Message,
                    UserId = ""
                };
            }
        }

        public override async Task<MarkUserInactiveResponseGrpc> MarkUserInactive(MarkUserInactiveRequestGrpc request, ServerCallContext context)
        {
            var cancellationToken = context.CancellationToken;
            var deleteRequest = new RequestDeleteUser
            {
                UserId = request.UserId
            };

            try
            {
                var updatedBy = string.IsNullOrWhiteSpace(request.UpdatedBy) ? "grpc" : request.UpdatedBy;
                var result = await _userService.DeleteUser(deleteRequest, updatedBy, cancellationToken);

                return new MarkUserInactiveResponseGrpc
                {
                    Success = result,
                    Message = result ? "User marked inactive successfully" : "Failed to mark user inactive"
                };
            }
            catch (Exception ex)
            {
                return new MarkUserInactiveResponseGrpc
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }
    }
}
