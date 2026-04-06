


using DA.AppDbContexts;

using DM.DomainModels;
using GenericRepository;

namespace DA
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;

        public UnitOfWork(AppDbContext db)
        {
            _db = db;
        }

        public IGenericRepository<Role, string> Role => new GenericRepository<Role, string>(_db);
        public IGenericRepository<Actions, string> policy => new GenericRepository<Actions, string>(_db);
        public IGenericRepository<RoleAction, string> rolePolicy => new GenericRepository<RoleAction,string>(_db);

        public IGenericRepository<User, string> User => new GenericRepository<User, string>(_db);

        public IGenericRepository<Credential, string> Creadential => new GenericRepository<Credential, string>(_db);
        public IGenericRepository<Actions, string> Action => new GenericRepository<Actions, string>(_db);

        public IGenericRepository<UserRole, string> UserRole => new GenericRepository<UserRole, string>(_db);
        public IGenericRepository<RoleAction, string> RoleAction => new GenericRepository<RoleAction, string>(_db);

        public IGenericRepository<RefreshToken, string> RefereshToken => new GenericRepository<RefreshToken, string>(_db);

        public IGenericRepository<OTPVerification, string> Otp => new GenericRepository<OTPVerification, string>(_db);

        public IGenericRepository<HL_OTPVerification, string> Lotp => new GenericRepository<HL_OTPVerification, string>(_db);

        public IGenericRepository<NotificationSeen, string> NotificationSeen => new GenericRepository<NotificationSeen, string>(_db);

        public IGenericRepository<Notification, string> Notification => new GenericRepository<Notification, string>(_db);

        public void Commit()
        {
            _db.SaveChanges();
        }
        public async Task CommitAsync(CancellationToken cancellationToken)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        public async Task CommitAsync()
        {
            await _db.SaveChangesAsync();
        }

        public virtual void Dispose()
        {
            _db.Dispose();
            GC.SuppressFinalize(this);

        }

    }
}
