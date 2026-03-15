using NovaCoreFramework.Validation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.NovaCoreFramework.App.Dtos
{
    public class CreateUserDto
    {
        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [MinLength(8, ErrorMessage = "Password must be more than 8 characters")]
        public string Password { get; set; } = "";

        [Range(18,100, ErrorMessage = "Age must be in between 18-100")]
        public int? Age { get; set; }
    }
}
