using System;
using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using DomainLayer.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace iCapPortal.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            userIdentity.AddClaims(new[]{
                new Claim("MyApp:FirstName", this.FirstName), //presuming FirstName is part of ApplicationUser class
                new Claim("MyApp:LastName", this.LastName),
            });
            return userIdentity;
        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUserId { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string UpdateUserId { get; set; }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
                : base("ICapWeb", throwIfV1Schema: false)
        {
        }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<UserType> UserTypes { get; set; }
        public DbSet<MeterReading> MeterReadings { get; set; }
        public DbSet<MeterReadingLine> MeterReadingLines { get; set; }
        public DbSet<ScheduledVisit> ScheduledVisits { get; set; }
        public DbSet<TransactionLogModel> TransactionLogs { get; set; }
        public DbSet<SyncUserModel> SyncUsers { get; set; }
        public DbSet<SyncUploadModel> SyncUploads { get; set; }
        public DbSet<UserTransactionLogModel> UserTransactionLogs { get; set; }
        public DbSet<GasTankModel> GasTanks { get; set; }
        public DbSet<TankLevelMaintenanceModel> TankLevelMaintenance { get; set; }
        public DbSet<TruckMeterModel> TruckMeters { get; set; }
        public DbSet<TenantFormModel> TenantForms { get; set; }
        public DbSet<PaymentAttachmentModel> PaymentAttachment { get; set; }
        public DbSet<MonthsModel> Months { get; set; }


        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public System.Data.Entity.DbSet<DomainLayer.ViewModels.ViewUser> ViewUsers { get; set; }

        public System.Data.Entity.DbSet<DomainLayer.ViewModels.TenantFormViewModel> TenantFormViewModels { get; set; }
    }
}