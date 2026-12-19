using Dapper;
using Final_project.Core.Common;
using Final_project.Core.Models;
using Final_project.Core.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Repository
{
    public class StudentSkillsRepository : IStudentSkillsRepository
    {
        private IDbContext dbContext;
        public StudentSkillsRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<StudentSkill> GetAllStudentSkill()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<StudentSkill> result = dbContext.Connection.Query<StudentSkill>("STUDENT_DETAILS_PACKAGE.SP_GET_ALL_STUDENT_SKILLS",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateStudentSkill(StudentSkill studentSkill)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_USER_ID", studentSkill.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_SKILL_NAME", studentSkill.SkillName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_SKILL_LEVEL", studentSkill.SkillLevel, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("STUDENT_DETAILS_PACKAGE.SP_INSERT_STUDENT_SKILL", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateStudentSkill(StudentSkill studentSkill)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_STUDENT_SKILLID", studentSkill.StudentSkillid, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_SKILL_NAME", studentSkill.SkillName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_SKILL_LEVEL", studentSkill.SkillLevel, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_USER_ID", studentSkill.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("STUDENT_DETAILS_PACKAGE.SP_UPDATE_STUDENT_SKILL", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteStudentSkill(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_STUDENT_SKILLID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("STUDENT_DETAILS_PACKAGE.SP_DELETE_STUDENT_SKILL", parameter, commandType: CommandType.StoredProcedure);
        }

        public StudentSkill GetStudentSkillById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_STUDENT_SKILLID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<StudentSkill> result = dbContext.Connection.Query<StudentSkill>("STUDENT_DETAILS_PACKAGE.SP_GET_SKILL_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }

        public List<StudentSkill> GetSkillsByUser(int userId)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_USER_ID", userId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<StudentSkill> result = dbContext.Connection.Query<StudentSkill>("STUDENT_DETAILS_PACKAGE.SP_GET_SKILLS_BY_USER", parameter, commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
    }
}