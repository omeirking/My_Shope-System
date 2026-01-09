using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myshop.Utilities;
using MyShop.DataAccess;
using MyShope.Models.models;
using MyShope.Models.Repository;



namespace Shoping.web.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =ConstProp.AdminRole)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private IUnitOfWork _UnitOfWork;
        public CategoryController(IUnitOfWork UnitOfWork )
        {
            _UnitOfWork = UnitOfWork;
        }
        [HttpGet]
        public  IActionResult GetAllCategories()
        {
            var Results = _UnitOfWork.Category.GetAll();
        

          
            return Ok(Results);

        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            if (!ModelState.IsValid) 
            {
                Console.WriteLine("Please Enter the Name");
                return BadRequest();

            }
            

            _UnitOfWork.Category.Create(category);
            _UnitOfWork.Compleate();
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> EditCategory(Category category,int ? id )
        {
            if (ModelState.IsValid)
            {
                var CategoryInDb = _UnitOfWork.Category.GetByID(i => i.Id == id);
                if(CategoryInDb == null)
                {
                    return NotFound();
                }

                _UnitOfWork.Category.update(category);

                _UnitOfWork.Compleate();
                return Ok();
            }
            return BadRequest(ModelState);
            

        }
        [HttpDelete]

        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var CategoryInDb = _UnitOfWork.Category.GetByID(i => i.Id == id);

            if(CategoryInDb == null)
            {
                return NotFound("THe category has this Name not found ");
            }
            _UnitOfWork.Category.Remove(CategoryInDb);
            _UnitOfWork.Compleate();
            return Ok();
        }
    }
}
