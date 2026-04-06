using BS.CustomExceptions.Common;
using BS.EnumsAndConstants.Constant;
using BS.Services.RoleService.Models.Request;
using BS.Services.RoleService.Models.Response;
using BS.Services.UserService.Models;
using DA;
using DA.Common.CommonRoles;
using DM.DomainModels;
using Grpc.Core.Logging;
using Helpers.CustomExceptionThrower;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BS.Services.RoleService.Models
{
    public class RoleService : IRoleService
    {
        IUnitOfWork _unitOfWork;
        public RoleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }



        public async Task<bool> AddActionsInRole(RequestAddActionsInRole request, string userId, CancellationToken cancellationToken)
        {
            #region ArgumentNullValidations
            if (request.RoleId == null)
            {
                throw new ArgumentNullException("RoleId can't be empty");
            }
            if (request.Actions == null || !request.Actions.Any(action => !string.IsNullOrWhiteSpace(action)))
            {
                throw new ArgumentNullException("Action list cannot be empty.");
            }
            if (request.Actions.Count != request.Actions.Select(action => action.ToLower()).Distinct().Count())
            {
                throw new ArgumentNullException("Duplicate actions are not allowed.");
            }

            var roleExists = IsRoleExistByRoleId(request.RoleId);

            if(!roleExists)
            {
                throw new RecordNotFoundException("Role with given RoleId does not exist");
            }

            var userRoleResult = await _unitOfWork.UserRole.GetAsync(cancellationToken, x => x.UserId == userId && x.RoleId == request.RoleId);
            if(userRoleResult.Data.Count() != 0)
            {
                throw new ArgumentNullException("Can't assign actions to own role");
            }
            #endregion ArgumentNullValidations

            #region Fetch from DB
            var actionsFromReq = request.Actions.Select(x => x.ToLower());
            var actionsInDb = await _unitOfWork.Action.GetAsync(cancellationToken,
                x => actionsFromReq.Contains(x.Name.ToLower()),
                includeProperties:
                $"{nameof(RoleAction)},"
            );
            if (!actionsInDb.Status || actionsInDb.Data == null)
            {
                throw new RecordNotFoundException("Actions not found");
            }
            #endregion Fetch from DB

            #region Adding new policy and assign it to the role
            // Set for quick lookups
            var actionsInDbSet = new HashSet<string>(actionsInDb.Data.Select(x => x.Name.ToLower()));

            // Filter out actions that already exist in the database
            var newActions = actionsFromReq.Where(x => !actionsInDbSet.Contains(x)).ToList();

            bool isUpdated = false;
            List<RoleAction> roleActions = new List<RoleAction>();

            // Adding new actions and assigning them to the role
            foreach (var item in newActions)
            {
                var action = new Actions(Guid.NewGuid().ToString(), userId, DateTime.UtcNow, item, item);
                var roleAction = new RoleAction(Guid.NewGuid().ToString(), userId, DateTime.UtcNow, request.RoleId, action.Id);

                _unitOfWork.Action.Add(action, userId);
                _unitOfWork.RoleAction.Add(roleAction, userId);

                isUpdated = true;
            }

            // Assigning existing actions to the role
            var oldActions = actionsInDb.Data.Where(x => !newActions.Contains(x.Name.ToLower()));
            foreach (var action in oldActions)
            {
                var alreadyAssignedSameAction = action.RoleAction;

                if (!alreadyAssignedSameAction.Any(x => x.IsRoleIdMatch(request.RoleId)))
                {
                    var roleAction = new RoleAction(Guid.NewGuid().ToString(), userId, DateTime.UtcNow, request.RoleId, action.Id);
                    _unitOfWork.RoleAction.Add(roleAction, userId);
                    isUpdated = true; // Set the flag if any new role-actions are added
                }
            }
            #endregion Adding new policy and assign it to the role

            if (isUpdated)
            {
                await _unitOfWork.CommitAsync(cancellationToken);
                return true;
            }

            return false;
        }



        public async Task<bool> AddRole(RequestAddRole request, string userId, CancellationToken cancellationToken)
        {
            if(request == null || string.IsNullOrEmpty(request.RoleName))
            {
                throw new ArgumentException("RoleName can't be null");
            }

            var roleExists = await _unitOfWork.Role.AnyAsync(cancellationToken, r => r.Name.ToLower() == request.RoleName.ToLower() && r.IsActive);
            if (roleExists.Data)
            {
                throw new ArgumentException($"Role with name '{request.RoleName}' already exists.");
            }

            DM.DomainModels.Role role = new DM.DomainModels.Role(
                Guid.NewGuid().ToString(),
                Createdby: userId,
                pCreatedDate: DateTime.UtcNow,
                request.RoleName);
            role.UpdatedBy = userId;

            var result=await _unitOfWork.Role.AddAsync(role, userId, cancellationToken);
            if (result.Result)
            {
                await _unitOfWork.CommitAsync(cancellationToken);
                return true;
            }
            throw new UnknownException(result.Message);
        }



        public async Task<bool> AddRoleToUser(RequestAddRoleToUser request, string userId, CancellationToken cancellationToken)
        {
            #region Validations
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "The request cannot be null.");
            }
            if (request.UserId == userId)
            {
                throw new InvalidOperationException("Can't add role to self");
            }    
            var userExists = await _unitOfWork.User.GetByIdAsync(request.UserId, cancellationToken);
            if (userExists.Data == null)
            {
                throw new RecordNotFoundException($"User with ID {request.UserId} does not exist.");
            }
            if (userExists.Data.UserType == KDefinedRoles.SuperAdmin)
            {
                throw new InvalidOperationException("Can't assign role to superadmin");
            }
            var roleExists = await _unitOfWork.Role.AnyAsync(cancellationToken, r => r.Id == request.RoleId);
            if (roleExists.Data == false)
            {
                throw new RecordNotFoundException($"Role with ID {request.RoleId} does not exist.");
            }
            var userHasRole = await _unitOfWork.UserRole.AnyAsync(cancellationToken, ur => ur.UserId == request.UserId && ur.RoleId == request.RoleId);
            if (userHasRole.Data)
            {
                throw new InvalidOperationException($"User with ID {request.UserId} already has the role with ID {request.RoleId}.");
            }
            var superAdminRole = await _unitOfWork.Role.AnyAsync(cancellationToken, r => r.Id == request.RoleId && r.Name == "SuperAdmin");
            if (superAdminRole.Data == true)
            {
                throw new InvalidOperationException("Can't assign a SuperAdmin role to user");
            }
            #endregion Validations

            var entity = request.ToDomain(userId);
            if (entity == null)
            {
                throw new ArgumentException("The request is invalid and could not be converted to a domain entity.", nameof(request));
            }

            entity.UpdatedBy = userId;
            entity.UpdatedDate = DateTime.Now;
            entity.IsArchived = false;
            entity.IsActive = true;

            await _unitOfWork.UserRole.AddAsync(entity, userId, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }



        public async Task<IEnumerable<ResponseListRolesWithUsers>> ListRolesWithUsers(CancellationToken cancellationToken)
        {
            // Fetch all roles from the database
            var roleResult = await _unitOfWork.Role.GetAllAsync(cancellationToken);

            if (roleResult.Status && roleResult.Data != null)
            {
                var rolesWithUsers = new List<ResponseListRolesWithUsers>();

                var roles = roleResult.Data.ToList();

                // Iterate through each role to find associated users
                foreach (var role in roles)
                {
                    // Fetch UserRoles for this Role
                    var userRolesResult = await _unitOfWork.UserRole.GetAsync(
                        cancellationToken,
                        ur => ur.RoleId == role.Id && ur.IsActive
                    );

                    if (userRolesResult.Status && userRolesResult.Data != null)
                    {
                        var userIds = userRolesResult.Data
                            .Where(ur => ur.UserId != null)
                            .Select(ur => ur.UserId)
                            .Distinct()
                            .ToList();

                        if (userIds.Any())
                        {
                            // Fetch Users for the selected UserIds
                            var userResult = await _unitOfWork.User.GetAsync(
                                cancellationToken,
                                u => userIds.Contains(u.Id) && u.IsActive
                            );

                            if (userResult.Status && userResult.Data != null)
                            {
                                // Prepare the list of users for this role
                                var users = userResult.Data.ToList();

                                // Add the role with associated users to the final result
                                rolesWithUsers.Add(new ResponseListRolesWithUsers
                                {
                                    RoleId = role.Id,
                                    RoleName = role.Name,
                                    Users = users.Select(u => new UsersInResponseListRolesWithUsers
                                    {
                                        UserId = u.Id,
                                        UserName = u.Name
                                    }).ToList()
                                });
                            }
                        }
                    }
                }

                return rolesWithUsers;
            }
            else
            {
                throw new RecordNotFoundException("No roles found.");
            }
        }



        public async Task<IEnumerable<ResponsePolicyByRoleId>> ListUserRoles(string userId,CancellationToken cancellationToken)
        {
           

            #region Getting user
            var userData = await _unitOfWork.User
                .GetSingleAsync(
                cancellationToken,
                u => u.Id == userId && u.IsActive,
                
                $"{nameof(UserRole)}," +
                $"{nameof(UserRole)}.{nameof(Role)}," +
                $"{nameof(UserRole)}.{nameof(Role)}.{nameof(RoleAction)}," +
                $"{nameof(UserRole)}.{nameof(Role)}.{nameof(RoleAction)}.{nameof(Actions)}"
                );

            #endregion
            ArgumentFalseException.ThrowIfFalse(userData.Status, userData.Message);
            ArgumentThrowCustom.ThrowIfNull<RecordNotFoundException>(userData.Data, "Record not found");
            var roles = userData.Data.UserRole;
            
            return roles.Select(x => x.ToResponse()); 


        }





        public async Task<bool> DeleteRole(RequestDeleteRole request, string userId, CancellationToken cancellationToken)
        {
            #region Validations
            var getterResult = await _unitOfWork.Role.GetByIdAsync(request.RoleId, cancellationToken);
            if (getterResult.Data == null)
            {
                throw new RecordNotFoundException("No role with such RoleId found");
            }
            var role = getterResult.Data;
            if (role.Name == KDefinedRoles.SuperAdmin)
            {
                throw new InvalidOperationException("Can't delete SuperAdmin role");
            }
            var userRolesResult = await _unitOfWork.UserRole.GetAsync(cancellationToken, x => x.RoleId == request.RoleId && x.IsActive);
            if (userRolesResult.Data != null)
            {
                foreach (var userRole in userRolesResult.Data)
                {
                    if (userRole.UserId == userId)
                    {
                        throw new InvalidOperationException("Can't delete role assigned to themselves");
                    }
                }
            }
            #endregion Validations

            #region Detach from all Users
            if (userRolesResult.Status && userRolesResult.Data.Any())
            {
                foreach (var userRole in userRolesResult.Data)
                {
                    userRole.IsActive = false;
                    userRole.UpdatedBy = userId;
                    userRole.UpdatedDate = DateTime.UtcNow;
                }
                await _unitOfWork.CommitAsync(cancellationToken);
            }
            #endregion Detach from all Users

            role.IsActive = false;
            role.UpdatedDate = DateTime.UtcNow;
            role.UpdatedBy = userId;

            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }



        public async Task<bool> DetachUserRole(string roleId, string userId, CancellationToken cancellationToken)
        {
            if (roleId == null)
            {
                throw new ArgumentException("roleId can not be null or empty");
            }

            var setterResult = await _unitOfWork.UserRole.UpdateOnConditionAsync(
            // 1st param: matching condition
            x => x.IsActive == true && x.RoleId == roleId,
            // 2nd param: set the updated value
            x => x.SetProperty((Func<UserRole, string?>)(y => y.RoleId), (string?)null)
                  .SetProperty((Func<UserRole, string>)(y => y.UpdatedBy), userId)
                  .SetProperty((Func<UserRole, DateTime>)(y => y.UpdatedDate), DateTime.UtcNow)
                  , cancellationToken);

            if (setterResult == null)
            {
                throw new RecordNotFoundException("The update operation did not return a result.");
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }



        public async Task<bool> DetachUserRoles(string[] roleId, string userId, CancellationToken cancellationToken)
        {
            if (roleId == null || roleId.Length == 0)
            {
                throw new ArgumentException("Role IDs cannot be null or empty.", nameof(roleId));
            }

            if (string.IsNullOrEmpty(userId))
            {
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));
            }

            var result = await _unitOfWork.UserRole.GetAllAsync(cancellationToken);

            if (result == null || !result.Status || result.Data == null)
            {
                throw new RecordNotFoundException("Could not retrieve UserRoles list");
            }

            var affectedRoles = result.Data.ToList();

            foreach (var role in affectedRoles)
            {
                role.IsActive = false;
                role.UpdatedBy = userId;
                role.UpdatedDate = DateTime.UtcNow;
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }


        public async Task<bool> DetachUserRoleByUserId(string roleId, string userToDetach, string userId, CancellationToken cancellationToken)
        {
            #region Validations
            if(userToDetach == userId)
            {
                throw new ArgumentException("Can't own detach role");
            }
            if (string.IsNullOrWhiteSpace(roleId))
            {
                throw new ArgumentException("Role ID cannot be null or empty.", nameof(roleId));
            }
            if (string.IsNullOrWhiteSpace(userToDetach))
            {
                throw new ArgumentException("User to detach cannot be null or empty.", nameof(userToDetach));
            }
            var userToUpdate = await _unitOfWork.User.GetAsync(cancellationToken, u => u.Id == userToDetach);
            if (userToUpdate.Data.Any(u => u.UserType == KDefinedRoles.SuperAdmin))
            {
                throw new ArgumentException("Cannot detach roles from a SuperAdmin user.");
            }
            var userRoleResult = await _unitOfWork.UserRole.GetAsync(cancellationToken, ur => ur.RoleId == roleId && ur.UserId == userToDetach && ur.IsActive);
            if (userRoleResult == null || !userRoleResult.Status || userRoleResult.Data == null || !userRoleResult.Data.Any())
            {
                throw new RecordNotFoundException("No matching UserRole found to detach.");
            }
            if (userRoleResult.Data.Count() <= 1)
            {
                throw new ArgumentException("Cannot detach the only remaining role from the user.");
            }
            #endregion Validations

            var userRole = userRoleResult.Data.FirstOrDefault();

            userRole.RoleId = null;
            userRole.UpdatedBy = userId;
            userRole.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }



        public async Task<bool> DetachUserRolesByUserId(string[] roleIds, string userToDetach, string userId, CancellationToken cancellationToken)
        {
            #region Validations
            if(userToDetach == userId)
            {
                throw new ArgumentException("Can't detach own roles");
            }
            if (roleIds == null || roleIds.Length == 0)
            {
                throw new ArgumentException("Role IDs cannot be null or empty.", nameof(roleIds));
            }
            if (string.IsNullOrWhiteSpace(userToDetach))
            {
                throw new ArgumentException("User to detach cannot be null or empty.", nameof(userToDetach));
            }
            var userToUpdate = await _unitOfWork.User.GetAsync(cancellationToken, u => u.Id == userToDetach);
            if (userToUpdate.Data.Any(u => u.UserType == KDefinedRoles.SuperAdmin))
            {
                throw new ArgumentException("Cannot detach roles from a SuperAdmin user.");
            }
            var allActiveRolesResult = await _unitOfWork.UserRole.GetAsync(cancellationToken,ur => ur.UserId == userToDetach && ur.IsActive);
            if (allActiveRolesResult == null || !allActiveRolesResult.Status || allActiveRolesResult.Data == null || !allActiveRolesResult.Data.Any())
            {
                throw new RecordNotFoundException("No active roles found for the user.");
            }
           
            var userRolesResult = await _unitOfWork.UserRole.GetAsync(cancellationToken, ur => ur.IsActive && ur.UserId == userToDetach && roleIds.Contains(ur.RoleId));
            if (userRolesResult == null || !userRolesResult.Status || userRolesResult.Data == null || !userRolesResult.Data.Any())
            {
                throw new RecordNotFoundException("No matching UserRoles found to detach.");
            }
            #endregion Validations

            foreach (var userRole in userRolesResult.Data)
            {
                userRole.RoleId = null;
                userRole.UpdatedBy = userId;
                userRole.UpdatedDate = DateTime.UtcNow;
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }



        public async Task<IEnumerable<ResponseListRolesWithActions>> ListRolesWithActions(CancellationToken cancellationToken)
        {
            // Step 1: Fetch all roles from the database
            var rolesResult = await _unitOfWork.Role.GetAllAsync(cancellationToken);

            if (!rolesResult.Status || rolesResult.Data == null)
            {
                throw new RecordNotFoundException("No roles found.");
            }

            var rolesWithActions = new List<ResponseListRolesWithActions>();
            var roles = rolesResult.Data.ToList();

            // Step 2: Iterate through each role to find associated actions
            foreach (var role in roles)
            {
                // Fetch RoleActions for this Role
                var roleActionsResult = await _unitOfWork.RoleAction.GetAsync(
                    cancellationToken,
                    ra => ra.RoleId == role.Id && ra.Actions.IsActive,
                    includeProperties: nameof(RoleAction.Actions)
                );

                if (roleActionsResult.Status && roleActionsResult.Data != null)
                {
                    var actions = roleActionsResult.Data
                        .Select(ra => new ActionInResponseListRolesWithActions
                        {
                            ActionId = ra.ActionId,
                            ActionName = ra.Actions.Name
                        }).ToList();

                    // Add the role with associated actions to the final result
                    rolesWithActions.Add(new ResponseListRolesWithActions
                    {
                        RoleId = role.Id,
                        RoleName = role.Name,
                        Actions = actions
                    });
                }
            }

            return rolesWithActions;
        }

        

        public async Task<List<ResponseGetAllUserRoles>> GetAllUserRoles(string userId, CancellationToken cancellationToken)
        {
            var result = await _unitOfWork.UserRole.GetAllAsync(cancellationToken);
            List<ResponseGetAllUserRoles> response = new List<ResponseGetAllUserRoles>();

            if (result.Status)
            {
                foreach(var record in result.Data)
                {
                    if(record.UserId != null && record.RoleId != null && record.IsActive == true)
                    {
                        response.Add(new ResponseGetAllUserRoles()
                        {
                            UserId = record.UserId,
                            RoleId = record.RoleId
                        });
                    }
                }
                return response;
            }
            else
            {
                throw new InvalidOperationException("Failed to retrieve UserRoles data.");
            }
        }



        public async Task<IEnumerable<ResponsePolicyByRoleId>> GetPoliciesByRoleId(string id, CancellationToken cancellationToken)
        {
            List<ResponsePolicyByRoleId> response = new List<ResponsePolicyByRoleId>();

            var result = await _unitOfWork.Role.GetAsync(cancellationToken,
                 x => x.Id == id && x.RoleAction.Any(ra => ra.Actions.IsActive),
                 x => x.OrderByDescending(x => x.UpdatedDate),
                 includeProperties: $"{nameof(RoleAction)}," +
                                    $"{nameof(RoleAction)}.{nameof(Actions)}");

            if (result.Status && result.Data != null && result.Data.Any())
            {
                response.AddRange(result.Data.Select(item => item.ToSingleWithPolicyAction()));
                return response;
            }
            else
            {
                throw new RecordNotFoundException($"No policies found for Role ID: {id}");
            }
        }



        public async Task<ResponseGetRole> GetRole(string roleId, CancellationToken cancellationToken)
        {
            if(string.IsNullOrEmpty(roleId))
            {
                throw new ArgumentException("Role ID can't be null");
            }

            var result= await _unitOfWork.Role.GetSingleAsync(cancellationToken,x=>x.Id == roleId && x.IsActive);
            if (result.Status)
            {
                if (result.Data == null)
                {
                    throw new RecordNotFoundException($"{roleId} not found.");
                }
                return result.Data.ToSingleResponseModel();
            }
            else
            {
                throw new UnknownException(result.Message);
            }
        }



        public async Task<ResponseGetAllUserRoles> GetUserRoleById(string roleId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(roleId))
            {
                throw new ArgumentException("Role ID cannot be null or empty.", nameof(roleId));
            }

            var userRoles = await _unitOfWork.UserRole.GetAsync(cancellationToken, x => x.RoleId == roleId && x.IsActive);

            if (userRoles == null)
            {
                throw new RecordNotFoundException($"User role with ID {roleId} not found.");
            }

            var userRole = userRoles.Data.FirstOrDefault();

            if (userRole != null && userRole.UserId != null && userRole.RoleId != null)
            {
                return new ResponseGetAllUserRoles()
                {
                    UserId = userRole.UserId,
                    RoleId = userRole.RoleId
                };
            }
            else
            {
                throw new RecordNotFoundException("UserId or RoleId not found");
            }
        }



        public bool IsRoleExist(string roleName)
        {
           var result=  _unitOfWork.Role.Any(x=>x.Name==roleName && x.IsActive);
            if (result.Status)
            {
                return result.Data;
            }
            else
            {
                throw new UnknownException(result.Message);
            }
        }



        public bool IsRoleExistByRoleId(string[] roleIds)
        {
            return roleIds.All(id=> _unitOfWork.Role.Any(x =>x.Id==id && x.IsActive).Data);
        }



        public bool IsRoleExistByRoleId(string roleId)
        {
            var result = _unitOfWork.Role.Any(x => x.Id == roleId && x.IsActive);
            if (result.Status)
            {
                return result.Data;
            }
            else
            {
                throw new RecordNotFoundException(result.Message);
            }
        }



        public async Task<List<ResponseGetRole>> ListRole( CancellationToken cancellationToken)
        {
            var result = await _unitOfWork.Role.GetAllAsync(cancellationToken);
            if (result.Status)
            {
                if (result.Data == null)
                {
                    return new List<ResponseGetRole>();

                }
                return result.Data.ToListResponseModel();
            }
            else
            {
                throw new UnknownException(result.Message);
            }
        }



        public async Task<bool> UpdateRole(RequestUpdateRole request, string userId, CancellationToken cancellationToken)
        {
            #region Validations
            var getterResult = await _unitOfWork.Role.GetByIdAsync(request.RoleId, cancellationToken);
            if (getterResult.Status == false)
            {
                throw new RecordNotFoundException("Could not find role with that ID");
            }
            var role = getterResult.Data;
            if(role.Name == KDefinedRoles.SuperAdmin)
            {
                throw new InvalidOperationException("Can not update SuperAdmin role");
            }
            var userRolesResult = await _unitOfWork.UserRole.GetAsync(cancellationToken, x => x.RoleId == role.Id && x.UserId == userId);
            if(userRolesResult.Data.Count() != 0)
            {
                throw new InvalidOperationException("Can not update own role");
            }
            #endregion Validations

            role.Name = request.RoleName;
            role.UpdatedBy = userId;
            role.UpdatedDate = DateTime.UtcNow;


            await _unitOfWork.CommitAsync(cancellationToken);
            return true;
        }



        public async Task<ResponseGetRbacMatrix> GetRbacMatrix(string featureName, CancellationToken cancellationToken)
        {
            ResponseGetRbacMatrix response = new ResponseGetRbacMatrix
            {
                ActionsInFeature = new List<ActionDto>(),
                AllRoles = new List<RoleDto>(),
                ActionsAssociatedWithRole = new List<RoleActionDto>()
            };

            if (string.IsNullOrWhiteSpace(featureName))
            {
                throw new ArgumentException("Feature name cannot be null or empty.", nameof(featureName));
            }

            #region Fetch Actions in Feature
            var actionsResult = await _unitOfWork.Action.GetAllAsync(cancellationToken);
            if (!actionsResult.Status || actionsResult.Data == null)
            {
                throw new RecordNotFoundException("No actions found.");
            }

            var actionsInFeature = actionsResult.Data
                                                    .Where(a => a.Name.Contains(featureName.Split('/').Last(), StringComparison.OrdinalIgnoreCase))
                                                    .Select(a => new ActionDto
                                                    {
                                                        Id = a.Id,
                                                        Name = a.Name
                                                    }).ToList();

            response.ActionsInFeature.AddRange(actionsInFeature);
            #endregion Fetch Actions in Feature

            #region Fetch Roles
            var rolesResult = await _unitOfWork.Role.GetAllAsync(cancellationToken);
            if (!rolesResult.Status || rolesResult.Data == null)
            {
                throw new RecordNotFoundException("No roles found.");
            }

            var roles = rolesResult.Data.Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name
            }).ToList();

            response.AllRoles.AddRange(roles);
            #endregion Fetch Roles

            #region Find RoleActions
            var actionIdsInFeature = actionsInFeature.Select(a => a.Id).ToList();

            var roleActionsResult = await _unitOfWork.RoleAction.GetAsync(
                cancellationToken,
                ra => ra.IsActive && actionIdsInFeature.Contains(ra.ActionId)
            );

            if (roleActionsResult.Status && roleActionsResult.Data != null)
            {
                var roleActions = roleActionsResult.Data.Select(ra => new RoleActionDto
                {
                    RoleId = ra.RoleId,
                    ActionId = ra.ActionId
                }).ToList();

                response.ActionsAssociatedWithRole.AddRange(roleActions);
            }
            #endregion Find RoleActions

            return response;
        }

        public async Task<IEnumerable<ResponseRole>> ListAssignedRoles(CancellationToken cancellationToken)
        {
            IEnumerable<ResponseRole> response = new List<ResponseRole>();
            var queryable =  _unitOfWork.Role.GetQueryable();
            ArgumentNullException.ThrowIfNull(queryable, $"{queryable.Message}");
            var query = queryable.Data;
            
            response =query.Include(x => x.RoleAction)
                .Where(x => x.IsActive && x.RoleAction.Count>0).OrderByDescending(x => x.CreatedDate)
                .Select(x=>new ResponseRole() { Id=x.Id,Name=x.Name}).AsEnumerable();
            


            return response;


        }

       

        public async Task<IEnumerable<ResponseRole>> ListUnAssignedRoles(CancellationToken cancellationToken)
        {
            IEnumerable<ResponseRole> response = new List<ResponseRole>();
            var queryable=_unitOfWork.Role.GetQueryable();
            ArgumentNullException.ThrowIfNull(queryable, $"{queryable.Message}");
            var query = queryable.Data;
            
            response = query.Include(x => x.RoleAction)
                .Where(x => x.IsActive && x.IsActive && x.RoleAction.Count <= 0).OrderByDescending(x => x.CreatedDate)
                .Select(x => new ResponseRole() { Id = x.Id, Name = x.Name }).AsEnumerable();
            return response;

        }

        public async Task<bool> AddMultipleRolesToUsers(RequestAddMultipleRolesToUsers request, string userId, CancellationToken cancellationToken)
        {

            

            request.RoleAndUserIds.ForEach(async x => {
                var entity = x.ToDomain(userId);
                entity.UpdatedBy = userId;
                entity.UpdatedDate = DateTime.Now;
                entity.IsArchived = false;
                entity.IsActive = true;
                await _unitOfWork.UserRole.AddAsync(entity, userId, cancellationToken);

            });
           

            

           
            await _unitOfWork.CommitAsync(cancellationToken);

            return true;
        }

        public async Task<bool> AddActionInRoles(RequestAddActionInRoles request, string userId, CancellationToken cancellationToken)
        {



            var actionId = String.Empty;

            var data=await _unitOfWork.Action.GetSingleAsync(cancellationToken, x => x.Name.ToLower() == request.Name.ToLower());
            ArgumentFalseException.ThrowIfFalse(data.Status,data.Message);
            
            if (data.Data == null)
            {
                actionId = Guid.NewGuid().ToString();
                await AddAction(request, userId, actionId, cancellationToken);
            }
            else
            {
                actionId = data.Data.Id;
                var isExist= await _unitOfWork.RoleAction.AnyAsync(cancellationToken,x=>x.ActionId==actionId && request.RoleIds.Contains(x.RoleId));
                ArgumentNullException.ThrowIfNull(isExist.Data, isExist.Message);
                if (isExist.Data)
                {
                    throw new RecordAlreadyExistException("role already assigned");
                }
            }


            request.RoleIds.ForEach(async roleId =>
            {
                await AddRoleActions(userId, roleId, actionId, cancellationToken);

            });





            await _unitOfWork.CommitAsync(cancellationToken);

            return true;

        }

        private async Task AddRoleActions(string userId, string roleId, string actionId, CancellationToken cancellationToken)
        {
            var entity = new RoleAction(Guid.NewGuid().ToString(), userId, DateTime.UtcNow, roleId, actionId);
            await _unitOfWork.RoleAction.AddAsync(entity, userId, cancellationToken);
        }

        private async Task AddAction(RequestAddActionInRoles request, string userId, string actionId, CancellationToken cancellationToken)
        {
            var action = new Actions(actionId, userId, DateTime.UtcNow, request.Name, "NA");
            await _unitOfWork.Action.AddAsync(action, userId, cancellationToken);
        }

        public async Task<IEnumerable<ResponseListRolesWithActions>> GetRoleActionsByRoleId(string Roleid,CancellationToken cancellationToken)
        {
            

            if (string.IsNullOrWhiteSpace(Roleid))
            {
                throw new RecordNotFoundException("Invalid  RoleId Provided.");
            }

           var roleResult = await _unitOfWork.Role.GetAsync(cancellationToken, x => x.Id == Roleid);
            
            if (!roleResult.Status || roleResult.Data == null)
            {
                throw new RecordNotFoundException("No roles found.");
            }

            var role=roleResult.Data.FirstOrDefault();

            var roleActionsResult = await _unitOfWork.RoleAction.GetAsync(
                    cancellationToken,
                    ra => ra.RoleId == role!.Id && ra.Actions!.IsActive,
                    includeProperties: nameof(RoleAction.Actions)
                );


            if (!roleActionsResult.Status || roleActionsResult.Data == null)
            {
                throw new RecordNotFoundException($"No actions found for Role ID {Roleid}.");
            }


            var actions = roleActionsResult.Data
        .Select(ra => new ActionInResponseListRolesWithActions
         {
           ActionId = ra.ActionId!,
           ActionName = ra.Actions!.Name
       }).ToList();

            var response = new ResponseListRolesWithActions
            {
                RoleId = role!.Id,
                RoleName = role.Name,
                Actions = actions
            };
            return new List<ResponseListRolesWithActions> { response };
        }
    }
}