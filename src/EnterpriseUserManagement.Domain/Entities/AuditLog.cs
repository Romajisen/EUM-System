using System;

namespace EnterpriseUserManagement.Domain.Entities
{
    public class AuditLog
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; } // User who performed the action
        public string Action { get; set; } // e.g., "Create", "Update", "Delete"
        public string EntityName { get; set; } // e.g., "User", "Role"
        public Guid EntityId { get; set; } // The ID of the affected entity
        public DateTime Timestamp { get; set; }
        public string OldValues { get; set; } // JSON string of old values
        public string NewValues { get; set; } // JSON string of new values
    }
}
