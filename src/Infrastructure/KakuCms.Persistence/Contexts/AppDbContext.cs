using KakuCms.Application.Abstractions;          
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Abstractions.Services;
using KakuCms.Domain.Common;
using KakuCms.Domain.Entities.Content;
using KakuCms.Domain.Entities.Identity;
using KakuCms.Domain.Entities.Media;
using KakuCms.Domain.Entities.Settings;
using KakuCms.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace KakuCms.Persistence.Contexts
{
    public class AppDbContext : DbContext, IUnitOfWork
    {
        private readonly ICurrentUserService _currentUserService;  

        public AppDbContext(
            DbContextOptions options,
            ICurrentUserService currentUserService) : base(options) 
        {
            _currentUserService = currentUserService;
        }

        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Page> Pages => Set<Page>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Comment> Comments => Set<Comment>();

        public DbSet<Slider> Sliders => Set<Slider>();
        public DbSet<SliderItem> SliderItems => Set<SliderItem>();

        public DbSet<MediaFile> MediaFiles => Set<MediaFile>();

        public DbSet<ThemeSettings> ThemeSettings => Set<ThemeSettings>();
        public DbSet<AdsSettings> AdsSettings => Set<AdsSettings>();
        public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
        public DbSet<HomeSectionVisibility> HomeSectionVisibilities => Set<HomeSectionVisibility>();
        public DbSet<CommentSettings> CommentSettings => Set<CommentSettings>();
        public DbSet<ContactSettings> ContactSettings => Set<ContactSettings>();
        public DbSet<User> Users => Set<User>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);


            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(AppDbContext)
                        .GetMethod(nameof(SetSoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)!
                        .MakeGenericMethod(entityType.ClrType);

                    method.Invoke(null, new object[] { modelBuilder });
                }
            }

            modelBuilder.Seed();
        }

        private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
            where TEntity : class, ISoftDelete
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.UserId ?? "system";
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.SetCreated(userId, now);
                        break;

                    case EntityState.Modified:
                        entry.Entity.SetModified(userId, now);
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }



        Task<int> IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken)
            => SaveChangesAsync(cancellationToken);
    }
}
