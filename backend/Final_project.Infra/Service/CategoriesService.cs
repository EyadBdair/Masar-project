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
    public class CategoriesService : ICategoriesService
    {
        private readonly ICategoriesRepository categoriesRepository;

        public CategoriesService(ICategoriesRepository _categoriesRepository)
        {
            categoriesRepository = _categoriesRepository;
        }

        public List<Category> GetAllCategory()
        {
            return categoriesRepository.GetAllCategory();
        }

        public void CreateCategory(Category category)
        {
            categoriesRepository.CreateCategory(category);
        }

        public void UpdateCategory(Category category)
        {
            categoriesRepository.UpdateCategory(category);
        }

        public void DeleteCategory(int id)
        {
            categoriesRepository.DeleteCategory(id);
        }

        public Category GetCategoryById(int id)
        {
            return categoriesRepository.GetCategoryById(id);
        }
    }
}