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
    public class StudentProfilesService : IStudentProfilesService
    {
        private readonly IStudentProfilesRepository studentProfilesRepository;

        public StudentProfilesService(IStudentProfilesRepository _studentProfilesRepository)
        {
            studentProfilesRepository = _studentProfilesRepository;
        }

        public List<StudentProfile> GetAllStudentProfile()
        {
            return studentProfilesRepository.GetAllStudentProfile();
        }

        public void CreateStudentProfile(StudentProfile studentProfile)
        {
            studentProfilesRepository.CreateStudentProfile(studentProfile);
        }

        public void UpdateStudentProfile(StudentProfile studentProfile)
        {
            studentProfilesRepository.UpdateStudentProfile(studentProfile);
        }

        public void DeleteStudentProfile(int id)
        {
            studentProfilesRepository.DeleteStudentProfile(id);
        }

        public StudentProfile GetStudentProfileById(int id)
        {
            return studentProfilesRepository.GetStudentProfileById(id);
        }
    }
}