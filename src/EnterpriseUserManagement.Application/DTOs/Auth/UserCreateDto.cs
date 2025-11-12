using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EnterpriseUserManagement.Application.DTOs.Auth
{
    public class UserCreateDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public bool IsActive { get; set; } = true;

        public List<Guid> RoleIds { get; set; } = new List<Guid>();
    }
}
