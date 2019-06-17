using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Clinic.Core.Constants;
using Clinic.DB.Entitities;
using Clinic.DB.Entitities.EntityConfigurations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Clinic.DB
{
    public class ClinicContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContext;

        #region Tables
        public virtual DbSet<Audit> Audits { get; set; }
        public virtual DbSet<HealthCenter> HealthCenters { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Therapist> Therapists { get; set; }
        public virtual DbSet<Patient> Patients { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<TreatmentRoom> TreatmentRooms { get; set; }
        #endregion

        public ClinicContext()
        {
        }

        public ClinicContext(DbContextOptions<ClinicContext> options, IHttpContextAccessor httpContext)
            : base(options) => _httpContext = httpContext;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Entity configurations
            modelBuilder.ApplyConfiguration(new AuditConfiguration());
            modelBuilder.ApplyConfiguration(new HealthCenterConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new TherapistConfiguration());
            modelBuilder.ApplyConfiguration(new PatientConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new TreatmentRoomConfiguration());
            #endregion

            #region Add IsDeleted flag
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (entityType.ClrType != typeof(Audit))
                {
                    entityType.GetOrAddProperty(ShadowProperty.IsDeleted, typeof(bool));

                    var parameter = Expression.Parameter(entityType.ClrType);

                    var propertyMethodInfo = typeof(EF).GetMethod("Property").MakeGenericMethod(typeof(bool));
                    var isDeletedProperty = Expression.Call(propertyMethodInfo, parameter, Expression.Constant(ShadowProperty.IsDeleted));

                    var compareExpression = Expression.MakeBinary(ExpressionType.Equal, isDeletedProperty, Expression.Constant(false));

                    var lambda = Expression.Lambda(compareExpression, parameter);

                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
            #endregion
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();

            // dev módban figyelmezetések a rosszul megfogalmazott lekérésekre
#if DEBUG
            optionsBuilder.ConfigureWarnings(warnings =>
            {
                warnings.Throw(RelationalEventId.QueryClientEvaluationWarning);
                warnings.Throw(RelationalEventId.QueryPossibleExceptionWithAggregateOperator);
                warnings.Throw(RelationalEventId.QueryPossibleUnintendedUseOfEqualsWarning);
            });
#endif

            base.OnConfiguring(optionsBuilder);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            var auditEntries = OnBeforeSaveChanges();

            var result = base.SaveChanges(acceptAllChangesOnSuccess);

            OnAfterSaveChanges(auditEntries);

            return result;
        }

        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            var auditEntries = OnBeforeSaveChanges();

            var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken).ConfigureAwait(false);

            await OnAfterSaveChangesAsync(auditEntries).ConfigureAwait(false);

            return result;
        }

        private List<AuditEntry> OnBeforeSaveChanges()
        {
            ChangeTracker.DetectChanges();

            var auditEntries = new List<AuditEntry>();

            long.TryParse(_httpContext.HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value, out var userId);

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is Audit || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                {
                    continue;
                }

                // beállítjuk a törölt flag értékét
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.CurrentValues[ShadowProperty.IsDeleted] = false;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.CurrentValues[ShadowProperty.IsDeleted] = true;
                        break;
                }

                var auditEntry = new AuditEntry
                {
                    Entry = entry,
                    Table = entry.Metadata.Relational().TableName,
                    UserId = userId
                };

                auditEntries.Add(auditEntry);

                foreach (var property in entry.Properties)
                {
                    if (property.IsTemporary)
                    {
                        auditEntry.TemporaryProperties.Add(property);
                        continue;
                    }

                    var propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        long.TryParse(property.CurrentValue.ToString(), out var key);
                        auditEntry.Key = key;
                        continue;
                    }

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.NewValues[propertyName] = property.CurrentValue;
                            break;

                        case EntityState.Deleted:
                            auditEntry.OldValues[propertyName] = property.OriginalValue;
                            break;

                        case EntityState.Modified:
                            if (property.IsModified)
                            {
                                auditEntry.OldValues[propertyName] = property.OriginalValue;
                                auditEntry.NewValues[propertyName] = property.CurrentValue;
                            }

                            break;
                    }
                }
            }

            foreach (var auditEntry in auditEntries.Where(_ => !_.HasTemporaryProperties))
            {
                Audits.Add(auditEntry.ToAudit());
            }

            return auditEntries.Where(_ => _.HasTemporaryProperties).ToList();
        }

        private Task OnAfterSaveChangesAsync(List<AuditEntry> auditEntries)
        {
            if (auditEntries == null || auditEntries.Count == 0)
            {
                return Task.CompletedTask;
            }

            AddAudits(auditEntries);

            return SaveChangesAsync();
        }

        private void OnAfterSaveChanges(List<AuditEntry> auditEntries)
        {
            if (auditEntries?.Count > 0)
            {
                AddAudits(auditEntries);

                SaveChanges();
            }
        }

        private void AddAudits(List<AuditEntry> auditEntries)
        {
            foreach (var auditEntry in auditEntries)
            {
                foreach (var property in auditEntry.TemporaryProperties)
                {
                    if (property.Metadata.IsPrimaryKey())
                    {
                        long.TryParse(property.CurrentValue.ToString(), out var key);
                        auditEntry.Key = key;
                    }
                    else
                    {
                        auditEntry.NewValues[property.Metadata.Name] = property.CurrentValue;
                    }
                }

                Audits.Add(auditEntry.ToAudit());
            }
        }
    }
}
