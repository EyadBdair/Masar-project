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
    public class UsersRepository : IUsersRepository
    {
        private IDbContext dbContext;
        public UsersRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<User> GetAllUser()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<User> result = dbContext.Connection.Query<User>("USERS_PACKAGE.P_USERS",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateUser(User user)
        {
            var parameter = new DynamicParameters();

            parameter.Add("INS_USER_EMAIL", user.UserEmail, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("INS_USER_FULL_NAME", user.UserFullName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("INS_USER_PHONE", user.UserPhone, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("INS_USER_PASSWORD_HASH", user.UserPasswordHash, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("INS_USER_ROLE", user.UserRole, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("USERS_PACKAGE.INS_USER", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateUser(User user)
        {
            var parameter = new DynamicParameters();

            parameter.Add("UPD_USER_ID", user.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_USER_EMAIL", user.UserEmail, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_USER_FULL_NAME", user.UserFullName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_USER_PHONE", user.UserPhone, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_USER_PASSWORD_HASH", user.UserPasswordHash, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_USER_ROLE", user.UserRole, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("USERS_PACKAGE.UPD_USER", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteUser(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("DEL_USER_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("USERS_PACKAGE.DEL_USER", parameter, commandType: CommandType.StoredProcedure);
        }

        public User GetUserById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("GET_USER_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<User> result = dbContext.Connection.Query<User>("USERS_PACKAGE.GET_USER_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }


        public User Login(string email)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("LOGIN_USER_EMAIL", email,
                dbType: DbType.String,
                direction: ParameterDirection.Input);

            IEnumerable<User> result = dbContext.Connection.Query<User>(
                "USERS_PACKAGE.LOGIN_USER",
                parameter,
                commandType: CommandType.StoredProcedure
            );

            return result.FirstOrDefault();
        }
    }

}

