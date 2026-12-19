using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Repository
{
    public interface ICategoriesRepository
    {
        List<Category> GetAllCategory();

        void CreateCategory(Category category);

        void UpdateCategory(Category category);

        void DeleteCategory(int id);

        Category GetCategoryById(int id);
    }
}
