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
    public class StudentProfilesRepository : IStudentProfilesRepository
    {
        private IDbContext dbContext;
        public StudentProfilesRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<StudentProfile> GetAllStudentProfile()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<StudentProfile> result = dbContext.Connection.Query<StudentProfile>("STUDENT_PROFILES_PACKAGE.P_STUDENT_PROFILES",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateStudentProfile(StudentProfile studentProfile)
        {
            var parameter = new DynamicParameters();

            parameter.Add("INS_STUDENT_UNIVERSITY", studentProfile.StudentUniversity, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("INS_STUDENT_MAJOR", studentProfile.StudentMajor, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("INS_GRADUATION_YEAR", studentProfile.GraduationYear, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("INS_STUDENT_BIO", studentProfile.StudentBio, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("INS_CV_FILE_PATH", studentProfile.CvFilePath, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("INS_USER_ID", studentProfile.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("STUDENT_PROFILES_PACKAGE.INS_STUDENT_PROFILE", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateStudentProfile(StudentProfile studentProfile)
        {
            var parameter = new DynamicParameters();

            parameter.Add("UPD_STUDENT_ID", studentProfile.StudentId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_STUDENT_UNIVERSITY", studentProfile.StudentUniversity, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_STUDENT_MAJOR", studentProfile.StudentMajor, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_GRADUATION_YEAR", studentProfile.GraduationYear, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_STUDENT_BIO", studentProfile.StudentBio, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_CV_FILE_PATH", studentProfile.CvFilePath, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_USER_ID", studentProfile.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("STUDENT_PROFILES_PACKAGE.UPD_STUDENT_PROFILE", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteStudentProfile(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("DEL_STUDENT_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("STUDENT_PROFILES_PACKAGE.DEL_STUDENT_PROFILE", parameter, commandType: CommandType.StoredProcedure);
        }

        public StudentProfile GetStudentProfileById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("GET_STUDENT_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<StudentProfile> result = dbContext.Connection.Query<StudentProfile>("STUDENT_PROFILES_PACKAGE.GET_STUDENT_PROFILE_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }
    }
}