using System.Security.Claims;
using Final_project.Core.Models;
using Final_project.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentProfilesController : ControllerBase
    {
        private const long MaxCvBytes = 5 * 1024 * 1024;
        private static readonly string[] CvExtensions = { ".pdf", ".doc", ".docx" };

        private readonly IStudentProfilesService studentProfilesService;
        private readonly IStudentAccountService accountService;
        private readonly IUsersService usersService;

        // Outside wwwroot on purpose: CVs are only served through DownloadCv, which checks the user.
        private readonly string cvFolder;

        public StudentProfilesController(
            IStudentProfilesService _studentProfilesService,
            IStudentAccountService _accountService,
            IUsersService _usersService,
            IWebHostEnvironment environment)
        {
            studentProfilesService = _studentProfilesService;
            accountService = _accountService;
            usersService = _usersService;
            cvFolder = Path.Combine(environment.ContentRootPath, "App_Data", "cv");
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // An admin may touch any record; a student only their own.
        private bool CanAccess(decimal? ownerId) =>
            User.IsInRole("Admin") || ownerId == CurrentUserId;

        [HttpGet]
        [Route("Me")]
        [Authorize(Roles = "Student")]
        public IActionResult GetMyAccount()
        {
            var account = accountService.GetAccount(CurrentUserId);
            return account == null ? NotFound("User not found") : Ok(account);
        }

        [HttpPut]
        [Route("Me")]
        [Authorize(Roles = "Student")]
        public IActionResult UpdateMyAccount(StudentAccountUpdate update)
        {
            var userId = CurrentUserId;
            var email = update.Email.Trim();
            if (usersService.GetAllUser().Any(u =>
                    u.UserId != userId && string.Equals(u.UserEmail, email, StringComparison.OrdinalIgnoreCase)))
                return Conflict("This email is already used by another account.");

            accountService.Save(userId, update);
            return Ok(accountService.GetAccount(userId));
        }

        [HttpPost]
        [Route("Me/Cv")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> UploadMyCv(IFormFile file)
        {
            var name = Path.GetFileName(file.FileName);
            if (!CvExtensions.Contains(Path.GetExtension(name).ToLowerInvariant()))
                return BadRequest("CV must be a PDF or Word file (.pdf, .doc, .docx).");
            if (file.Length == 0 || file.Length > MaxCvBytes)
                return BadRequest("CV file must be smaller than 5 MB.");
            if (name.Length > 150)
                return BadRequest("The CV file name is too long.");

            var userId = CurrentUserId;
            var previous = CvFullPath(accountService.GetProfileByUser(userId)?.CvFilePath);

            Directory.CreateDirectory(cvFolder);
            var stored = $"{Guid.NewGuid():N}__{name}";
            await using (var stream = System.IO.File.Create(Path.Combine(cvFolder, stored)))
                await file.CopyToAsync(stream);

            accountService.SetCvPath(userId, stored);
            if (previous != null)
                System.IO.File.Delete(previous);

            return Ok(new { cvFileName = name });
        }

        [HttpGet]
        [Route("Cv/{userId}")]
        [Authorize]
        public IActionResult DownloadCv(int userId)
        {
            if (!CanAccess(userId))
                return Forbid();

            var path = CvFullPath(accountService.GetProfileByUser(userId)?.CvFilePath);
            if (path == null)
                return NotFound("The CV file was not found on the server.");

            var name = Path.GetFileName(path);
            return PhysicalFile(path, "application/octet-stream", name.Substring(name.IndexOf("__") + 2));
        }

        // Only files this controller saved: "<id>__<name>" directly inside the CV folder.
        private string? CvFullPath(string? stored)
        {
            if (string.IsNullOrEmpty(stored) || !stored.Contains("__") || stored != Path.GetFileName(stored))
                return null;
            var path = Path.Combine(cvFolder, stored);
            return System.IO.File.Exists(path) ? path : null;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public List<StudentProfile> GetAllStudentProfile()
        {
            return studentProfilesService.GetAllStudentProfile();
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateStudentProfile(StudentProfile studentProfile)
        {
            if (!User.IsInRole("Admin"))
            {
                studentProfile.UserId = CurrentUserId;
                studentProfile.CvFilePath = null;   // only set by the CV upload
            }

            studentProfilesService.CreateStudentProfile(studentProfile);
            return Ok();
        }

        [HttpPut]
        [Authorize]
        public IActionResult UpdateStudentProfile(StudentProfile studentProfile)
        {
            var existing = studentProfilesService.GetStudentProfileById((int)studentProfile.StudentId);
            if (existing == null)
                return NotFound();
            if (!CanAccess(existing.UserId))
                return Forbid();

            studentProfile.UserId = existing.UserId;
            studentProfile.CvFilePath = existing.CvFilePath;   // only changed by the CV upload
            studentProfilesService.UpdateStudentProfile(studentProfile);
            return Ok();
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public void DeleteStudentProfile(int id)
        {
            studentProfilesService.DeleteStudentProfile(id);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        [Authorize]
        public IActionResult GetStudentProfileById(int id)
        {
            var existing = studentProfilesService.GetStudentProfileById(id);
            if (existing == null)
                return NotFound();
            return CanAccess(existing.UserId) ? Ok(existing) : Forbid();
        }
    }
}