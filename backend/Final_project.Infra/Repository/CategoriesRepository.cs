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
    public class CategoriesRepository : ICategoriesRepository
    {
        private IDbContext dbContext;
        public CategoriesRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Category> GetAllCategory()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<Category> result = dbContext.Connection.Query<Category>("PKG_CATEGORIES.SP_GET_ALL_CATEGORIES",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateCategory(Category category)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_CATEGORY_NAME", category.CategoryName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_CATEGORY_DESCRIPTION", category.CategoryDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_CATEGORIES.SP_INSERT_CATEGORY", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateCategory(Category category)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_CATEGORY_ID", category.CategoryId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_CATEGORY_NAME", category.CategoryName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_CATEGORY_DESCRIPTION", category.CategoryDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_CATEGORIES.SP_UPDATE_CATEGORY", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteCategory(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_CATEGORY_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_CATEGORIES.SP_DELETE_CATEGORY", parameter, commandType: CommandType.StoredProcedure);
        }

        public Category GetCategoryById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_CATEGORY_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<Category> result = dbContext.Connection.Query<Category>("PKG_CATEGORIES.SP_GET_CATEGORY_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }
    }
}
