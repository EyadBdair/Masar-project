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
    public class StudentSkillsService : IStudentSkillsService
    {
        private readonly IStudentSkillsRepository studentSkillsRepository;

        public StudentSkillsService(IStudentSkillsRepository _studentSkillsRepository)
        {
            studentSkillsRepository = _studentSkillsRepository;
        }

        public List<StudentSkill> GetAllStudentSkill()
        {
            return studentSkillsRepository.GetAllStudentSkill();
        }

        public void CreateStudentSkill(StudentSkill studentSkill)
        {
            studentSkillsRepository.CreateStudentSkill(studentSkill);
        }

        public void UpdateStudentSkill(StudentSkill studentSkill)
        {
            studentSkillsRepository.UpdateStudentSkill(studentSkill);
        }

        public void DeleteStudentSkill(int id)
        {
            studentSkillsRepository.DeleteStudentSkill(id);
        }

        public StudentSkill GetStudentSkillById(int id)
        {
            return studentSkillsRepository.GetStudentSkillById(id);
        }

        public List<StudentSkill> GetSkillsByUser(int userId)
        {
            return studentSkillsRepository.GetSkillsByUser(userId);
        }
    }
}