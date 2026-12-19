using Final_project.Core.Models;
using Final_project.Core.Service;
using Final_project.Infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService categoriesService;

        public CategoriesController(ICategoriesService _categoriesService)
        {
            categoriesService = _categoriesService;
        }

        [HttpGet]
        [AllowAnonymous]
        public List<Category> GetAllCategory()
        {
            return categoriesService.GetAllCategory();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public void CreateCategory(Category category)
        {
            categoriesService.CreateCategory(category);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public void UpdateCategory(Category category)
        {
            categoriesService.UpdateCategory(category);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public void DeleteCategory(int id)
        {
            categoriesService.DeleteCategory(id);
        }
        [HttpGet]
        [Route("GetById/{id}")]
        [AllowAnonymous]
        public Category GetCategoryById(int id)
        {
            return categoriesService.GetCategoryById(id);
        }

    }
}



