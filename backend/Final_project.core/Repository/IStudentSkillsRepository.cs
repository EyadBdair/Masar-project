using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Repository
{
    public interface IStudentSkillsRepository
    {
        List<StudentSkill> GetAllStudentSkill();

        void CreateStudentSkill(StudentSkill studentSkill);

        void UpdateStudentSkill(StudentSkill studentSkill);

        void DeleteStudentSkill(int id);

        StudentSkill GetStudentSkillById(int id);

        List<StudentSkill> GetSkillsByUser(int userId);
    }
}


























