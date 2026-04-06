using BS.CustomExceptions.Common;
using BS.Services.NotificationManagementService.Models;
using BS.Services.NotificationManagementService.Models.Request;
using BS.Services.NotificationManagementService.Models.Response;
using DA;
using DM.DomainModels;
using Helpers.CustomExceptionThrower;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.NotificationManagementService
{
    public class NotificationManagementService : INotificationManagementService
    {
        private IUnitOfWork _uow;
        public NotificationManagementService(IUnitOfWork uot)
        {
            _uow = uot;
        }



        public async Task<bool> AddNotification(RequestAddNotification request, string userId, CancellationToken cancellationToken)
        {

            var existingUser = await _uow.User.GetByIdAsync(request.UserId, cancellationToken);
            ArgumentThrowCustom.ThrowIfNull<RecordNotFoundException>(existingUser.Data,"no user with userId found");
            var entity = request.ToDomain(userId);
            await _uow.Notification.AddAsync(entity, userId, cancellationToken);
            await _uow.CommitAsync(cancellationToken);
            return true;
        }



        public async Task<List<ResponseNotificationLogs>> ListAll(CancellationToken cancellationToken)
        {
            List<ResponseNotificationLogs> response = new List<ResponseNotificationLogs>();
            var result = await _uow.Notification.GetAsync(cancellationToken, includeProperties:$"IsSeen");
            if(result.Data == null || result.Data.Count() == 0)
            {
                throw new RecordNotFoundException("no notification records found");
            }

            response = result.Data.Select(x => new ResponseNotificationLogs()
            {
                SendToUserType = x.SendToUserType,
                At = x.At,
                Description = x.Description,
                IsOnClick = x.IsSeen != null,
                Message = x.Message,
                OnClickDate = x.IsSeen != null ? x.IsSeen.OnClickDate.ToString() : "NA",
                NotificationId = x.Id,
                Tag = x.Tag,
                TargetNamespace = x.TargetNamespace,
                Title = x.Title,
                UserId=x.UserId,
                
            }).ToList();

            return response;
        }



        public async Task<List<ResponseNotificationLogs>> ListNotificationUserWise(string userId, CancellationToken cancellationToken, int lastCount, int skipRecords)
        {
            List<ResponseNotificationLogs> response = new List<ResponseNotificationLogs>();
            var query = _uow.Notification.GetQueryable();
            ArgumentFalseException.ThrowIfFalse(query.Status, query.Message);

            var result = await query.Data
                                        .Where(x => x.UserId == userId)
                                        .OrderByDescending(x => x.At).Skip(skipRecords).Take(lastCount)
                                        .Include(x => x.IsSeen)
                                        .ToListAsync(cancellationToken);

            if (result == null)
            {
                throw new RecordNotFoundException("No notification records found");
            }

            response = result.Select(x => new ResponseNotificationLogs()
            {
                SendToUserType = x.SendToUserType,
                At = x.At,
                Description = x.Description,
                IsOnClick = x.IsSeen != null,
                Message = x.Message,
                OnClickDate = x.IsSeen != null ? x.IsSeen.OnClickDate.ToString() : "NA",
                NotificationId = x.Id,
                Tag = x.Tag,
                TargetNamespace = x.TargetNamespace,
                Title = x.Title,
                UserId=x.UserId,
                
            }).ToList();

            return response;
        }



        public async Task<bool> UpdateOnClickNotification(RequestUpdateOnClickNotification request, string userId, CancellationToken cancellationToken)
        {
            var result = await _uow.Notification.GetSingleAsync(cancellationToken,x=>x.Id==request.NotificationId);
            ArgumentFalseException.ThrowIfFalse(result.Status, result.Message);

            if (result.Data == null)
            {
                throw new RecordNotFoundException("No record found");
            }

            NotificationSeen notificationSeen = new NotificationSeen() { 
            By = userId,
            CreatedBy=userId,
            CreatedDate=DateTime.UtcNow,
            IsActive=true,
            Id=Guid.NewGuid().ToString(),
            IsArchived=false,
            NotificationId=request.NotificationId,
            OnClickDate=DateTime.UtcNow,
            UpdatedDate=DateTime.UtcNow,
            UpdatedBy=userId,
            
            };
        
            

            await _uow.NotificationSeen.AddAsync(notificationSeen, userId, cancellationToken);
            await _uow.CommitAsync();
            return true;
        }



    }
}
