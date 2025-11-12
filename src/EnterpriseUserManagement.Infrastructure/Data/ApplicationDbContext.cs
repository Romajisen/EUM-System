using EnterpriseUserManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace EnterpriseUserManagement.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Assume a way to get the current user's ID. In a real app, this would be injected.
        private Guid CurrentUserId => Guid.Parse("00000000-0000-0000-0000-000000000001"); // Placeholder

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite key for UserRole
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            // Configure composite key for RolePermission
            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);

            // Configure soft delete global query filter
            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var adminRoleId = Guid.NewGuid();
            var managerRoleId = Guid.NewGuid();
            var userRoleId = Guid.NewGuid();

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = adminRoleId, Name = "Admin", Description = "Administrator with full access" },
                new Role { Id = managerRoleId, Name = "Manager", Description = "Manager with specific permissions" },
                new Role { Id = userRoleId, Name = "User", Description = "Standard user with basic permissions" }
            );

            var viewUsersPermissionId = Guid.NewGuid();
            var manageUsersPermissionId = Guid.NewGuid();
            var viewRolesPermissionId = Guid.NewGuid();
            var manageRolesPermissionId = Guid.NewGuid();

            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = viewUsersPermissionId, Name = "users.view", Description = "View users list" },
                new Permission { Id = manageUsersPermissionId, Name = "users.manage", Description = "Create, update, delete users" },
                new Permission { Id = viewRolesPermissionId, Name = "roles.view", Description = "View roles and permissions" },
                new Permission { Id = manageRolesPermissionId, Name = "roles.manage", Description = "Manage roles and assign permissions" }
            );

            modelBuilder.Entity<RolePermission>().HasData(
                // Admin has all permissions
                new RolePermission { RoleId = adminRoleId, PermissionId = viewUsersPermissionId },
                new RolePermission { RoleId = adminRoleId, PermissionId = manageUsersPermissionId },
                new RolePermission { RoleId = adminRoleId, PermissionId = viewRolesPermissionId },
                new RolePermission { RoleId = adminRoleId, PermissionId = manageRolesPermissionId },

                // Manager can view users and roles
                new RolePermission { RoleId = managerRoleId, PermissionId = viewUsersPermissionId },
                new RolePermission { RoleId = managerRoleId, PermissionId = viewRolesPermissionId }
            );

            var adminUserId = Guid.NewGuid();
            var adminUser = new User
            {
                Id = adminUserId,
                Username = "admin",
                Email = "admin@example.com",
                // NOTE: This is a placeholder. In a real app, hash the password securely.
                PasswordHash = "ADMIN_PASSWORD_HASH_PLACEHOLDER",
                FirstName = "Super",
                LastName = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            modelBuilder.Entity<User>().HasData(adminUser);

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { UserId = adminUserId, RoleId = adminRoleId }
            );
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var auditEntries = OnBeforeSaveChanges();
            var result = await base.SaveChangesAsync(cancellationToken);
            await OnAfterSaveChanges(auditEntries);
            return result;
        }

        private List<AuditEntry> OnBeforeSaveChanges()
        {
            ChangeTracker.DetectChanges();
            var auditEntries = new List<AuditEntry>();
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                    continue;

                var auditEntry = new AuditEntry(entry)
                {
                    TableName = entry.Metadata.GetTableName(),
                    UserId = CurrentUserId
                };
                auditEntries.Add(auditEntry);

                foreach (var property in entry.Properties)
                {
                    if (property.IsTemporary)
                    {
                        auditEntry.TemporaryProperties.Add(property);
                        continue;
                    }

                    string propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[propertyName] = property.CurrentValue;
                        continue;
                    }

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.NewValues[propertyName] = property.CurrentValue;
                            auditEntry.Action = "Create";
                            break;

                        case EntityState.Deleted:
                            auditEntry.OldValues[propertyName] = property.OriginalValue;
                            auditEntry.Action = "Delete";
                            break;

                        case EntityState.Modified:
                            if (property.IsModified)
                            {
                                auditEntry.OldValues[propertyName] = property.OriginalValue;
                                auditEntry.NewValues[propertyName] = property.CurrentValue;
                                auditEntry.Action = "Update";
                            }
                            break;
                    }
                }
            }
            return auditEntries;
        }

        private async Task OnAfterSaveChanges(List<AuditEntry> auditEntries)
        {
            if (auditEntries == null || auditEntries.Count == 0)
                return;

            foreach (var auditEntry in auditEntries)
            {
                foreach (var prop in auditEntry.TemporaryProperties)
                {
                    if (prop.Metadata.IsPrimaryKey())
                    {
                        auditEntry.KeyValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                    else
                    {
                        auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                }

                AuditLogs.Add(auditEntry.ToAuditLog());
            }

            await SaveChangesAsync();
        }
    }

    public class AuditEntry
    {
        public AuditEntry(EntityEntry entry)
        {
            Entry = entry;
        }

        public EntityEntry Entry { get; }
        public Guid UserId { get; set; }
        public string TableName { get; set; }
        public string Action { get; set; }
        public Dictionary<string, object> KeyValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
        public List<PropertyEntry> TemporaryProperties { get; } = new List<PropertyEntry>();

        public bool HasTemporaryProperties => TemporaryProperties.Any();

        public AuditLog ToAuditLog()
        {
            var audit = new AuditLog
            {
                UserId = UserId,
                Action = Action,
                EntityName = TableName,
                Timestamp = DateTime.UtcNow,
                EntityId = Guid.Parse(KeyValues.FirstOrDefault().Value.ToString()),
                OldValues = OldValues.Count == 0 ? null : JsonSerializer.Serialize(OldValues),
                NewValues = NewValues.Count == 0 ? null : JsonSerializer.Serialize(NewValues),
            };
            return audit;
        }
    }
}
