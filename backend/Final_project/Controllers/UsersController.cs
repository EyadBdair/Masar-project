using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Final_project.API.Services;
using Final_project.Core.Models;
using Final_project.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService usersService;
        private readonly TokenService tokenService;
        private readonly IStudentAccountService accountService;

        public UsersController(
            IUsersService _usersService,
            TokenService _tokenService,
            IStudentAccountService _accountService)
        {
            usersService = _usersService;
            tokenService = _tokenService;
            accountService = _accountService;
        }

        // Id of the logged-in user, read from the JWT (see TokenService).
        private int CurrentUserId =>
            int.Parse(this.User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllUser()
        {
            var users = usersService.GetAllUser();

            var result = users.Select(user => new
            {
                user.UserId,
                user.UserEmail,
                user.UserFullName,
                user.UserPhone,
                user.UserRole
            });

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public void CreateUser(User user)
        {
            usersService.CreateUser(user);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public void UpdateUser(User user)
        {
            usersService.UpdateUser(user);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        [Route("delete/{id}")]
        public void DeleteUser(int id)
        {
            usersService.DeleteUser(id);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        [Authorize]
        public IActionResult GetUserById(int id)
        {
            if (!User.IsInRole("Admin") && id != CurrentUserId)
                return Forbid();

            var user = usersService.GetUserById(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(new
            {
                user.UserId,
                user.UserEmail,
                user.UserFullName,
                user.UserPhone,
                user.UserRole
            });
        }

        [HttpGet]
        [Route("Me")]
        [Authorize]
        public IActionResult GetMe()
        {
            var user = usersService.GetUserById(CurrentUserId);

            if (user == null)
                return NotFound("User not found");

            return Ok(new
            {
                user.UserId,
                user.UserEmail,
                user.UserFullName,
                user.UserPhone,
                user.UserRole
            });
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginModel login)
        {
            var user = usersService.Login(login);

            if (user == null)
                return Unauthorized("Invalid Email or Password");

            var token = tokenService.GenerateToken(
                user.UserId.ToString(),
                user.UserEmail,
                user.UserRole ?? "Student"
            );

            return Ok(new
            {
                token = token,
                tokenType = "Bearer",
                user = new
                {
                    user.UserId,
                    user.UserEmail,
                    user.UserFullName,
                    user.UserRole
                }
            });
        }

        [HttpPost]
        [Route("Register")]
        [AllowAnonymous]
        public IActionResult Register(RegisterModel request)
        {
            var email = request.Email.Trim();

            if (usersService.GetAllUser().Any(u =>
                    string.Equals(u.UserEmail, email, StringComparison.OrdinalIgnoreCase)))
                return Conflict("This email is already registered.");

            accountService.Register(new User
            {
                UserEmail = email,
                UserFullName = request.FullName.Trim(),
                UserPhone = request.Phone,
                UserPasswordHash = request.Password,   // Register hashes it with BCrypt
                UserRole = "Student"                   // always a student, never from the client
            }, request.University?.Trim(), request.Major?.Trim());

            return Ok();
        }
    }

    // Named RegisterModel (not RegisterRequest) so it cannot clash with
    // Microsoft.AspNetCore.Identity.Data.RegisterRequest.
    public class RegisterModel
    {
        [Required, StringLength(100)] public string FullName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, RegularExpression(@"^\+?[0-9]{9,15}$")] public string Phone { get; set; } = "";
        [Required, MinLength(6)] public string Password { get; set; } = "";
        [StringLength(200)] public string? University { get; set; }
        [StringLength(200)] public string? Major { get; set; }
    }
}