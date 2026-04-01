using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SuperAnnAI.Application.Common.Interfaces;
using SuperAnnAI.Domain.Common;
using SuperAnnAI.Domain.Entities;
using System.Linq.Expressions;
using System.Reflection;

namespace SuperAnnAI.Infrastructure.Data
{
    public class SuperAnnDbContext : IdentityDbContext<ApplicationUser>, ISuperAnnDbContext
    {
        private readonly ITenantService _tenantService;

        public SuperAnnDbContext(DbContextOptions<SuperAnnDbContext> options, ITenantService tenantService)
            : base(options)
        {
            _tenantService = tenantService;
        }

        public DbSet<Employer> Employers => Set<Employer>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Contribution> Contributions => Set<Contribution>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Apply global query filters for TenantId
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(TenantEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var tenantIdProperty = Expression.Property(parameter, nameof(TenantEntity.TenantId));
                    var tenantServiceMethod = Expression.Call(Expression.Constant(_tenantService), typeof(ITenantService).GetMethod(nameof(ITenantService.GetTenantId))!);
                    
                    // Filter: e.TenantId == _tenantService.GetTenantId()
                    // But we need to handle nulls if any, but usually tenant context is required
                    var filter = Expression.Lambda(Expression.Equal(tenantIdProperty, tenantServiceMethod), parameter);
                    builder.Entity(entityType.ClrType).HasQueryFilter(filter);
                }
            }
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantService.GetTenantId();
            
            foreach (var entry in ChangeTracker.Entries<TenantEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        if (tenantId.HasValue)
                        {
                            entry.Entity.TenantId = tenantId.Value;
                        }
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                }
            }

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
