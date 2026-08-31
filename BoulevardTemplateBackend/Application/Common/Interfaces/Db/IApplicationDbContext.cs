using System.Runtime.InteropServices.Marshalling;
using Domain.Entities;

namespace Application.Common.Interfaces.Db
{
    public interface IApplicationDbContext
    {
        public DbSet<Country> Countries { get; }
        public DbSet<Language> Languages { get; }
        public DbSet<Notification> Notifications { get; }
        public DbSet<NotificationGroup> NotificationGroups { get; }
        public DbSet<NotificationGroupDetail> NotificationGroupDetails { get; }
        //public DbSet<UserNotification> UserNotifications { get; }
        public DbSet<UserNotificationGroup> UserNotificationGroups { get; }
        public DbSet<OnboardingPage> OnboardingPages { get; }
        public DbSet<OnboardingPageLocalization> OnboardingPageLocalization { get; }
        public DbSet<Glossary> Glossaries { get; }
        //Generate Here

        //public DbSet<Domain.Entities.Version> Versions { get; }
        //public DbSet<VersionDetail> VersionDetails { get; }




        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }

    //public interface IIdentityDbContext
    //{

    //    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    //}
}
