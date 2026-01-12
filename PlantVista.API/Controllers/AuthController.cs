//using Microsoft.AspNetCore.Mvc;
//using PlantVista.API.Models;
//using PlantVista.API.Services;
//using System.Threading.Tasks;

//namespace PlantVista.API.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class AuthController : ControllerBase
//    {
//        private readonly UserService _userService;
//        private readonly JwtTokenService _jwtService;

//        public AuthController(UserService userService, JwtTokenService jwtService)
//        {
//            _userService = userService;
//            _jwtService = jwtService;
//        }

//        [HttpPost("register")]
//        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
//        {
//            try
//            {
//                var user = await _userService.RegisterUserAsync(request.Username, request.Password, request.Email);
//                return Ok(new { user.UserId, user.Username, user.Email });
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }
//        }

//        [HttpPost("login")]
//        public async Task<IActionResult> Login([FromBody] LoginRequest request)
//        {
//            var user = await _userService.ValidateUserAsync(request.Username, request.Password);
//            if (user == null) return Unauthorized(new { message = "Invalid username or password" });

//            var token = _jwtService.GenerateToken(user);
//            return Ok(new { token });
//        }
//    }

//    // DTOs
//    public class RegisterRequest
//    {
//        public string Username { get; set; } = string.Empty;
//        public string Password { get; set; } = string.Empty;
//        public string? Email { get; set; }
//    }

//    public class LoginRequest
//    {
//        public string Username { get; set; } = string.Empty;
//        public string Password { get; set; } = string.Empty;
//    }
//}
using Microsoft.AspNetCore.Mvc;
using PlantVista.API.Services;

namespace PlantVista.API.Controllers
{
    /// <summary>
    /// Authentication controller using enhanced AuthService
    /// Provides login with roles and permissions support
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly UserService _userService;

        public AuthController(AuthService authService, UserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        /// <summary>
        /// Login with username and password
        /// Returns JWT token with roles and permissions
        /// </summary>
        /// <param name="request">Login credentials</param>
        /// <returns>JWT token and user information</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Username and password are required" });
            }

            var (success, token, user) = await _authService.LoginAsync(
                request.Username,
                request.Password);

            if (!success || user == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            return Ok(new
            {
                success = true,
                token,
                user = new
                {
                    user.UserId,
                    user.Username,
                    user.Email,
                    user.RoleId,
                    RoleName = user.Role?.RoleName ?? "Viewer",
                    user.IsActive,
                    user.LastLoginAt,
                    Permissions = user.Role?.PermissionsJson
                }
            });
        }

        /// <summary>
        /// Register new user
        /// </summary>
        /// <param name="request">Registration details</param>
        /// <returns>Created user information</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Username and password are required" });
            }

            try
            {
                var user = await _userService.RegisterUserAsync(
                    request.Username,
                    request.Password,
                    request.Email);

                return Ok(new
                {
                    success = true,
                    user = new
                    {
                        user.UserId,
                        user.Username,
                        user.Email,
                        user.IsActive
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during registration" });
            }
        }
    }

    // Request DTOs
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}
