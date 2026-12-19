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
    public class StudentExperiencesRepository : IStudentExperiencesRepository
    {
        private IDbContext dbContext;
        public StudentExperiencesRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<StudentExperiance> GetAllStudentExperience()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<StudentExperiance> result = dbContext.Connection.Query<StudentExperiance>("PKG_STUDENT_EXPERIENCES.SP_GET_ALL_STUDENT_EXPERIENCES",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateStudentExperience(StudentExperiance studentExperience)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_EXPERIENCE_TITLE", studentExperience.ExperienceTitle, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_EXPERIENCE_ORGANIZATION", studentExperience.ExperienceOrganization, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_EXPERIENCE_STARTDATE", studentExperience.ExperienceStartdate, dbType: DbType.DateTime, direction: ParameterDirection.Input);

            parameter.Add("P_EXPERIENCE_ENDDATE", studentExperience.ExperienceEnddate, dbType: DbType.DateTime, direction: ParameterDirection.Input);

            parameter.Add("P_USER_ID", studentExperience.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_STUDENT_EXPERIENCES.SP_INSERT_STUDENT_EXPERIENCE", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateStudentExperience(StudentExperiance studentExperience)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_EXPERIENCE_ID", studentExperience.ExperienceId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_EXPERIENCE_TITLE", studentExperience.ExperienceTitle, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_EXPERIENCE_ORGANIZATION", studentExperience.ExperienceOrganization, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_EXPERIENCE_STARTDATE", studentExperience.ExperienceStartdate, dbType: DbType.DateTime, direction: ParameterDirection.Input);

            parameter.Add("P_EXPERIENCE_ENDDATE", studentExperience.ExperienceEnddate, dbType: DbType.DateTime, direction: ParameterDirection.Input);

            parameter.Add("P_USER_ID", studentExperience.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_STUDENT_EXPERIENCES.SP_UPDATE_STUDENT_EXPERIENCE", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteStudentExperience(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_EXPERIENCE_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_STUDENT_EXPERIENCES.SP_DELETE_STUDENT_EXPERIENCE", parameter, commandType: CommandType.StoredProcedure);
        }

        public StudentExperiance GetStudentExperienceById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_EXPERIENCE_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<StudentExperiance> result = dbContext.Connection.Query<StudentExperiance>("PKG_STUDENT_EXPERIENCES.SP_GET_EXPERIENCE_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }

        public List<StudentExperiance> GetExperiencesByUser(int userId)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_USER_ID", userId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<StudentExperiance> result = dbContext.Connection.Query<StudentExperiance>("PKG_STUDENT_EXPERIENCES.SP_GET_EXPERIENCES_BY_USER", parameter, commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
    }
}