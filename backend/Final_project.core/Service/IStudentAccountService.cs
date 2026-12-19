using Final_project.Core.Models;

namespace Final_project.Core.Service
{
    public interface IStudentAccountService
    {
        void Register(User user, string? university, string? major);

        StudentAccount? GetAccount(int userId);

        StudentProfile? GetProfileByUser(int userId);

        void Save(int userId, StudentAccountUpdate update);

        void SetCvPath(int userId, string path);

        PortalStats GetStats();
    }
}
