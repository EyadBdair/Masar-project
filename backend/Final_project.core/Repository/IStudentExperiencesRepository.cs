using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Repository
{
    public interface IStudentExperiencesRepository
    {
        List<StudentExperiance> GetAllStudentExperience();

        void CreateStudentExperience(StudentExperiance studentExperience);

        void UpdateStudentExperience(StudentExperiance studentExperience);

        void DeleteStudentExperience(int id);

        StudentExperiance GetStudentExperienceById(int id);

        List<StudentExperiance> GetExperiencesByUser(int userId);
    }
}