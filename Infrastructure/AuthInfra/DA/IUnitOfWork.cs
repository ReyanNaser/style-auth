
using DM.DomainModels;
using GenericRepository;

namespace DA
{
    public interface IUnitOfWork
    {
        IGenericRepository<Role, string> Role { get;  }
        IGenericRepository<User, string> User { get;  }
        IGenericRepository<Credential, string> Creadential { get;  }
        IGenericRepository<Actions, string> Action { get;  }
        IGenericRepository<OTPVerification, string> Otp { get; }
        IGenericRepository<HL_OTPVerification, string> Lotp { get; }
        IGenericRepository<UserRole, string> UserRole { get;  }
        IGenericRepository<RoleAction, string> RoleAction { get;  }
        IGenericRepository<NotificationSeen, string> NotificationSeen { get;  }
        IGenericRepository<Notification, string> Notification { get; }
        IGenericRepository<RefreshToken, string> RefereshToken { get;  }
      
        void Commit();
        Task CommitAsync(CancellationToken cancellationToken);
        Task CommitAsync();
    }
}
