
using DA.Common.CommonRoles;
using DM.DomainModels;
using Helpers.StringsExtension;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DA.AppDbContexts
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Actions> Actions { get; set; }
        public DbSet<RoleAction> RoleActions { get; set; }
        public DbSet<UserRole> userRoles { get; set; }
        public DbSet<Credential> Credential { get; set; }
        public DbSet<RefreshToken> RefereshToken { get; set; }
        public DbSet<OTPVerification> OTPVerifications { get; set; }
        public DbSet<HL_OTPVerification> HL_OTPVerifications { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationSeen> NotificationSeen { get; set; }





        public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }
        public override int SaveChanges()
        {
            ConvertDateTimesToUtc();
            return base.SaveChanges();
        }

        private void ConvertDateTimesToUtc()
        {
            var entities = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
                .Select(e => e.Entity);

            foreach (var entity in entities)
            {
                var properties = entity.GetType().GetProperties()
                    .Where(p => p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateTime?));

                foreach (var property in properties)
                {
                    if (property.GetValue(entity) is DateTime dateTime)
                    {
                        property.SetValue(entity, dateTime.ToUniversalTime());
                    }

                }
            }
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ConvertDateTimesToUtc();
            return await base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            SeedSuperAdmin(builder);

        }
        private void SeedSuperAdmin(ModelBuilder builder)
        {
            // Create the super admin user and all default roles
            string userId = "72990663-2edc-4c10-b331-cd1c65e477e0";
            var roleId = KDefinedRoles.SuperAdminId;

            var credsId = "10bcc73c-e40a-4852-a81d-c18d654e8806";
            var userRoleId = "f3df99c7-07fb-4b7f-89e5-89d86b84bd4e";
            var refereshId = "f3df99c7-07fb-4b7f-89e5-89d86b84bd41";
            var now = DateTime.UtcNow;
            
            // Seed all default roles: SuperAdmin, AppUser, Guard, Visitor, Admin
            var adminRoles = new List<Role>() 
            { 
                new Role(KDefinedRoles.SuperAdminId, userId, now, KDefinedRoles.SuperAdmin),
                new Role(KDefinedRoles.AppUserId, userId, now, KDefinedRoles.AppUser),
                new Role(KDefinedRoles.GuardId, userId, now, KDefinedRoles.Guard),
                new Role(KDefinedRoles.VisitorId, userId, now, KDefinedRoles.Visitor),
                new Role(KDefinedRoles.AdminId, userId, now, KDefinedRoles.Admin)
            };

            //TODO Will be taking from env variable
            string pass = "Ageeks!23";
            var helper = PasswordHelper.HashPassword(pass);
            string pH = helper.hash;
            string pS = helper.salt;

            var userRoles = new List<UserRole>() { new UserRole(userId, roleId, userRoleId, userId, now) };
            var credential = new Credential(credsId, userId, now, pPasswordHash: pH, pPasswordSalt: pS, pUserId: userId);
            var adminUser = new User(userId, userId, now, "Oaken", "admin@oaken.com", KDefinedRoles.SuperAdmin);
            var refreshToken = new RefreshToken(pId: refereshId,
                pCreatedby: userId, pCreatedDate: now, userId, pIsrevokable: true, pExpiryDate: DateTime.UtcNow.AddMinutes(100), userId);

            //builders
            builder.Entity<User>().HasData(adminUser);
            builder.Entity<RefreshToken>().HasData(refreshToken);
            builder.Entity<Credential>().HasData(credential);
            builder.Entity<UserRole>().HasData(userRoles);
            builder.Entity<Role>().HasData(adminRoles);
        }
    }
}




