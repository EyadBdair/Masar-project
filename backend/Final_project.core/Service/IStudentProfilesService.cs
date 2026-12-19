using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Service
{
    public interface IStudentProfilesService
    {
        List<StudentProfile> GetAllStudentProfile();

        void CreateStudentProfile(StudentProfile studentProfile);

        void UpdateStudentProfile(StudentProfile studentProfile);

        void DeleteStudentProfile(int id);

        StudentProfile GetStudentProfileById(int id);
    }
}