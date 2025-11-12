using System;
using System.Collections.Generic;

namespace EnterpriseUserManagement.Domain.Entities
{
    public class Permission
    {
        public Guid Id { get; set; }
        public string Name { get; set; } // e.g., "users.create", "users.read", "roles.update"
        public string Description { get; set; }

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
