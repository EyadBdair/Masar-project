using Final_project.Core.Models;

namespace Final_project.Core.Repository
{
    public interface IStudentAccountRepository
    {
        void Register(User user, string? university, string? major);

        StudentProfile? GetProfileByUser(int userId);

        void Save(int userId, StudentAccountUpdate update);

        void SetCvPath(int userId, string path);

        PortalStats GetStats();
    }
}
