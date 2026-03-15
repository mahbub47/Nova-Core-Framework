using NovaCoreFramework.Controller;
using NovaCoreFramework.Controller.ActionResults;
using NovaCoreFramework.Controller.ActionResults.ActionResultTypes;
using NovaCoreFramework.Controller.Attributes;
using NovaCoreFramework.NovaCoreFramework.App.Dtos;
using NovaCoreFramework.NovaCoreFramework.App.Models;
using NovaCoreFramework.NovaCoreFramework.App.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.NovaCoreFramework.App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private IUserService _service => GetServices<IUserService>()!;

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var user = _service.GetById(id);
            return user == null ? NotFound($"User {id} not found") : Ok(user);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? name)
        {
            var users = _service.GetAll();

            if (!string.IsNullOrEmpty(name))
                users = users.Where(u => u.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

            return Ok(users);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateUserDto dto)
        {
            var result = Validate(dto);

            if (!result.IsValid)
                return ValidationError(result.Errors);

            return Created(_service.Create(new User
            {
                Name = result.Value!.Name,
                Email = result.Value!.Email,
            }));
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromRoute] int id, [FromBody] UpdateUserDto dto)
        {
            var result = Validate(dto);

            if (!result.IsValid)
                return ValidationError(result.Errors);

            var existing = _service.GetById(id);

            if (existing == null) return NotFound($"User {id} not found");

            existing.Name = dto.Name;
            existing.Email = dto.Email;

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            bool deleted = _service.Delete(id);
            return deleted ? NoContent() : NotFound($"User not found");
        }
    }
}
