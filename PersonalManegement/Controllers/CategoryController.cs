using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PersonalManegement.Models;
using System.Security.Claims;
using System.Xml.Linq;

namespace PersonalManegement.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CategoryController(AppDbContext db)
        {
            _db = db;
        }
        public int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        [HttpPost]
        [Route("AddCategory")]
        public ActionResult AddCategory(CategoryDto categoryDto)
        {
            categoryDto.Name = categoryDto.Name.Trim(); // "  CP   " --> "CP"
            if (categoryDto.Name.Length == 0)
            {
                return BadRequest("Name cannot be empty");
            }
            if(_db.Categories.Any(c=> c.UserId == UserId && c.Name == categoryDto.Name)) // Duplicate
            {
                return BadRequest("Category already exists.");
            }
            var category = new Category
            {
                Name = categoryDto.Name, 
                UserId = UserId
            };
            _db.Categories.Add(category);
            _db.SaveChanges();
            return Ok(category.CategoryId);
        }

        [HttpPut]
        [Route("EditCategory/{categoryId}")]
        public ActionResult EditCategory(int categoryId, CategoryDto categoryDto)
        {
            categoryDto.Name = categoryDto.Name.Trim(); // "  CP   " --> "CP"
            if (categoryDto.Name.Length == 0)
            {
                return BadRequest("Name cannot be empty");
            }
            var categories = _db.Categories.Where(c=> c.UserId == UserId);
            if (categories.Any(c => c.Name == categoryDto.Name && c.CategoryId != categoryId)) // Duplicate
            {
                return BadRequest("Category already exists.");
            }
            var category = categories.FirstOrDefault(c => c.CategoryId == categoryId); 
            if (category == null)
            {
                return BadRequest("Category isn't found");
            }
            category.Name = categoryDto.Name;
            _db.SaveChanges();
            return Ok(category.CategoryId);
        }

        [HttpDelete]
        [Route("DeleteCategory/{CategoryId}")]
        public ActionResult DeleteCategory(int CategoryId)
        {
            var category = _db.Categories.FirstOrDefault(c=> c.UserId == UserId && c.CategoryId == CategoryId);
            if(category == null)
            {
                return BadRequest("Category isn't found");
            }
            _db.Categories.Remove(category);
            _db.SaveChanges();
            return Ok("Category and all its seesions are deleted permanently");
        }
        [HttpGet]
        [Route("GetCategories")]
        public ActionResult GetCategories()
        {
            var categories = _db.Categories.Where(c => c.UserId == UserId).Select(c => new
            {
                Id = c.CategoryId,
                c.Name,
            });
            return Ok(categories);
        }
    }
}
 