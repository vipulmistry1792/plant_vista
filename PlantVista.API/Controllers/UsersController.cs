using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Models;
using PlantVista.API.Services;
using System.Threading.Tasks;

namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserManagementService _userService;

        public UsersController(UserManagementService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _userService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] bool isActive)
        {
            var updated = await _userService.UpdateStatusAsync(id, isActive);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpGet("{id}/permissions")]
        public async Task<IActionResult> GetPermissions(int id) =>
            Ok(await _userService.GetUserPermissionsAsync(id));

        [HttpPut("{id}/permissions")]
        public async Task<IActionResult> UpdatePermissions(int id, [FromBody] List<UserPermission> permissions)
        {
            await _userService.UpdateUserPermissionsAsync(id, permissions);
            return NoContent();
        }
    }
}
