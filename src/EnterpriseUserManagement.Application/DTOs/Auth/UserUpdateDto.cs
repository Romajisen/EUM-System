using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EnterpriseUserManagement.Application.DTOs.Auth
{
    public class UserUpdateDto
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public bool IsActive { get; set; }

        public List<Guid> RoleIds { get; set; } = new List<Guid>();
    }
}
