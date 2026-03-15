using NovaCoreFramework.Validation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.NovaCoreFramework.App.Dtos
{
    public class UpdateUserDto
    {
        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
    }
}
