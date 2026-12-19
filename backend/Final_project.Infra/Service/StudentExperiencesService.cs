using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Service
{
    public class StudentExperiencesService : IStudentExperiencesService
    {
        private readonly IStudentExperiencesRepository studentExperiencesRepository;

        public StudentExperiencesService(IStudentExperiencesRepository _studentExperiencesRepository)
        {
            studentExperiencesRepository = _studentExperiencesRepository;
        }

        public List<StudentExperiance> GetAllStudentExperience()
        {
            return studentExperiencesRepository.GetAllStudentExperience();
        }

        public void CreateStudentExperience(StudentExperiance studentExperience)
        {
            studentExperiencesRepository.CreateStudentExperience(studentExperience);
        }

        public void UpdateStudentExperience(StudentExperiance studentExperience)
        {
            studentExperiencesRepository.UpdateStudentExperience(studentExperience);
        }

        public void DeleteStudentExperience(int id)
        {
            studentExperiencesRepository.DeleteStudentExperience(id);
        }

        public StudentExperiance GetStudentExperienceById(int id)
        {
            return studentExperiencesRepository.GetStudentExperienceById(id);
        }

        public List<StudentExperiance> GetExperiencesByUser(int userId)
        {
            return studentExperiencesRepository.GetExperiencesByUser(userId);
        }
    }
}