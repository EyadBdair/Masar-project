using System.Data;
using System.Data.Common;
using Dapper;
using Final_project.Core.Common;
using Final_project.Core.Models;
using Final_project.Core.Repository;

namespace Final_project.Infra.Repository
{
    /// <summary>
    /// Operations that touch several tables and must succeed or fail together.
    /// The stored packages COMMIT after every call, so these use parameterised SQL in one transaction.
    /// </summary>
    public class StudentAccountRepository : IStudentAccountRepository
    {
        private readonly IDbContext dbContext;

        public StudentAccountRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void Register(User user, string? university, string? major)
        {
            using var tx = dbContext.Connection.BeginTransaction();

            var parameter = new DynamicParameters();
            parameter.Add("P_EMAIL", user.UserEmail, DbType.String);
            parameter.Add("P_NAME", user.UserFullName, DbType.String);
            parameter.Add("P_PHONE", user.UserPhone, DbType.String);
            parameter.Add("P_HASH", user.UserPasswordHash, DbType.String);
            parameter.Add("P_ROLE", user.UserRole, DbType.String);
            parameter.Add("P_NEW_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);

            dbContext.Connection.Execute(
                @"INSERT INTO USERS (USER_EMAIL, USER_FULL_NAME, USER_PHONE, USER_PASSWORD_HASH, USER_ROLE)
                  VALUES (:P_EMAIL, :P_NAME, :P_PHONE, :P_HASH, :P_ROLE)
                  RETURNING USER_ID INTO :P_NEW_ID", parameter, tx);

            UpsertProfile(tx, parameter.Get<int>("P_NEW_ID"), university, major);
            tx.Commit();
        }

        public StudentProfile? GetProfileByUser(int userId)
        {
            DefaultTypeMap.MatchNamesWithUnderscores = true;
            return dbContext.Connection.QueryFirstOrDefault<StudentProfile>(
                @"SELECT STUDENT_ID, STUDENT_UNIVERSITY, STUDENT_MAJOR, GRADUATION_YEAR, STUDENT_BIO, CV_FILE_PATH, USER_ID
                  FROM STUDENT_PROFILES WHERE USER_ID = :P_USER_ID", new { P_USER_ID = userId });
        }

        public void Save(int userId, StudentAccountUpdate update)
        {
            using var tx = dbContext.Connection.BeginTransaction();

            dbContext.Connection.Execute(
                @"UPDATE USERS SET USER_FULL_NAME = :P_NAME, USER_EMAIL = :P_EMAIL, USER_PHONE = :P_PHONE
                  WHERE USER_ID = :P_USER_ID",
                new { P_NAME = update.FullName, P_EMAIL = update.Email, P_PHONE = update.Phone, P_USER_ID = userId }, tx);

            UpsertProfile(tx, userId, update.University, update.Major);

            // Skills: only add / remove the differences, so the level of an unchanged skill is kept.
            var current = dbContext.Connection.Query<string>(
                "SELECT SKILL_NAME FROM STUDENT_SKILLS WHERE USER_ID = :P_USER_ID", new { P_USER_ID = userId }, tx).ToList();
            foreach (var removed in current.Where(c => !update.Skills.Contains(c, StringComparer.OrdinalIgnoreCase)))
                dbContext.Connection.Execute(
                    "DELETE FROM STUDENT_SKILLS WHERE USER_ID = :P_USER_ID AND SKILL_NAME = :P_NAME",
                    new { P_USER_ID = userId, P_NAME = removed }, tx);
            foreach (var added in update.Skills.Where(s => !current.Contains(s, StringComparer.OrdinalIgnoreCase)))
                dbContext.Connection.Execute(
                    "INSERT INTO STUDENT_SKILLS (USER_ID, SKILL_NAME) VALUES (:P_USER_ID, :P_NAME)",
                    new { P_USER_ID = userId, P_NAME = added }, tx);

            dbContext.Connection.Execute(
                "DELETE FROM STUDENT_EXPERIANCES WHERE USER_ID = :P_USER_ID", new { P_USER_ID = userId }, tx);
            foreach (var e in update.Experiences)
            {
                var parameter = new DynamicParameters();
                parameter.Add("P_TITLE", e.Title, DbType.String);
                parameter.Add("P_ORG", e.Organization, DbType.String);
                parameter.Add("P_START", e.StartDate, DbType.Date);
                parameter.Add("P_END", e.EndDate, DbType.Date);
                parameter.Add("P_USER_ID", userId, DbType.Int32);
                dbContext.Connection.Execute(
                    @"INSERT INTO STUDENT_EXPERIANCES
                        (EXPERIENCE_TITLE, EXPERIENCE_ORGANIZATION, EXPERIENCE_STARTDATE, EXPERIENCE_ENDDATE, USER_ID)
                      VALUES (:P_TITLE, :P_ORG, :P_START, :P_END, :P_USER_ID)", parameter, tx);
            }

            tx.Commit();
        }

        public void SetCvPath(int userId, string path)
        {
            var values = new { P_PATH = path, P_USER_ID = userId };
            var updated = dbContext.Connection.Execute(
                "UPDATE STUDENT_PROFILES SET CV_FILE_PATH = :P_PATH WHERE USER_ID = :P_USER_ID", values);
            if (updated == 0)
                dbContext.Connection.Execute(
                    "INSERT INTO STUDENT_PROFILES (CV_FILE_PATH, USER_ID) VALUES (:P_PATH, :P_USER_ID)", values);
        }

        public PortalStats GetStats()
        {
            return dbContext.Connection.QuerySingle<PortalStats>(
                @"SELECT
                    (SELECT COUNT(*) FROM OPPORTUNITIES
                      WHERE OPPORTUNITY_STATUS = 'Published' AND APPLICATION_DEADLINE >= TRUNC(SYSDATE)) AS Opportunities,
                    (SELECT COUNT(*) FROM COMPANY) AS Companies,
                    (SELECT COUNT(*) FROM USERS WHERE USER_ROLE = 'Student') AS Students,
                    (SELECT COUNT(*) FROM APPLICATIONS) AS Applications
                  FROM DUAL");
        }

        private void UpsertProfile(DbTransaction tx, int userId, string? university, string? major)
        {
            var values = new { P_UNI = university, P_MAJOR = major, P_USER_ID = userId };
            var updated = dbContext.Connection.Execute(
                @"UPDATE STUDENT_PROFILES SET STUDENT_UNIVERSITY = :P_UNI, STUDENT_MAJOR = :P_MAJOR
                  WHERE USER_ID = :P_USER_ID", values, tx);
            if (updated == 0)
                dbContext.Connection.Execute(
                    @"INSERT INTO STUDENT_PROFILES (STUDENT_UNIVERSITY, STUDENT_MAJOR, USER_ID)
                      VALUES (:P_UNI, :P_MAJOR, :P_USER_ID)", values, tx);
        }
    }
}
