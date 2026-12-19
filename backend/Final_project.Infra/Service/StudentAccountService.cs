using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;

namespace Final_project.Infra.Service
{
    public class StudentAccountService : IStudentAccountService
    {
        private readonly IStudentAccountRepository accountRepository;
        private readonly IUsersRepository usersRepository;
        private readonly IStudentSkillsRepository skillsRepository;
        private readonly IStudentExperiencesRepository experiencesRepository;

        public StudentAccountService(
            IStudentAccountRepository _accountRepository,
            IUsersRepository _usersRepository,
            IStudentSkillsRepository _skillsRepository,
            IStudentExperiencesRepository _experiencesRepository)
        {
            accountRepository = _accountRepository;
            usersRepository = _usersRepository;
            skillsRepository = _skillsRepository;
            experiencesRepository = _experiencesRepository;
        }

        public void Register(User user, string? university, string? major)
        {
            user.UserPasswordHash = BCrypt.Net.BCrypt.HashPassword(user.UserPasswordHash);
            accountRepository.Register(user, university, major);
        }

        public StudentAccount? GetAccount(int userId)
        {
            var user = usersRepository.GetUserById(userId);
            if (user == null)
                return null;

            var profile = accountRepository.GetProfileByUser(userId);
            return new StudentAccount
            {
                UserId = userId,
                FullName = user.UserFullName ?? "",
                Email = user.UserEmail,
                Phone = user.UserPhone ?? "",
                University = profile?.StudentUniversity ?? "",
                Major = profile?.StudentMajor ?? "",
                CvFileName = CvDisplayName(profile?.CvFilePath),
                Skills = skillsRepository.GetSkillsByUser(userId).Select(s => s.SkillName ?? "").ToList(),
                Experiences = experiencesRepository.GetExperiencesByUser(userId).Select(e => new ExperienceItem
                {
                    Title = e.ExperienceTitle ?? "",
                    Organization = e.ExperienceOrganization,
                    StartDate = e.ExperienceStartdate,
                    EndDate = e.ExperienceEnddate
                }).ToList()
            };
        }

        // Stored as "<random id>__<original name>"; people only see the original name.
        private static string CvDisplayName(string? path)
        {
            if (string.IsNullOrEmpty(path))
                return "";
            var name = path.Substring(path.LastIndexOfAny(new[] { '/', '\\' }) + 1);
            var split = name.IndexOf("__", StringComparison.Ordinal);
            return split < 0 ? name : name.Substring(split + 2);
        }

        public StudentProfile? GetProfileByUser(int userId) => accountRepository.GetProfileByUser(userId);

        public void Save(int userId, StudentAccountUpdate update)
        {
            update.FullName = update.FullName.Trim();
            update.Email = update.Email.Trim();
            update.University = update.University.Trim();
            update.Major = update.Major.Trim();
            update.Skills = update.Skills
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            accountRepository.Save(userId, update);
        }

        public void SetCvPath(int userId, string path) => accountRepository.SetCvPath(userId, path);

        public PortalStats GetStats() => accountRepository.GetStats();
    }
}
