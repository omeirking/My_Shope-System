
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using myshop.Utilities;
using MyShope.Models.DTOModels;
using MyShope.Models.models;
using MyShope.Models.Repository;
using Shoping.web.Migrations;

namespace Shoping.web.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles =ConstProp.AdminRole)]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IUnitOfWork _UnitOfWork;
       
        public ProductController(IUnitOfWork UnitOfWork)
        {
            _UnitOfWork = UnitOfWork;
            
        }
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var Results = _UnitOfWork.Product.GetAll();



            return Ok(Results);

        }

        [HttpPost]
        public IActionResult CreateProduct([FromForm] ProductCreateDTO productDto)
        {
           
            if (productDto.PhotoFile == null || productDto.PhotoFile.Length == 0)
            {
                return BadRequest("the photo is arady in db");
            }

            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "Images", "Photos");// Get Path
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            // random string and type of photo                                       
            var FileName = Guid.NewGuid().ToString()+Path.GetExtension(productDto.PhotoFile.FileName); 
            
            var FilePath = Path.Combine(uploadFolder, FileName); // put photo in File 

            using (var stream = new FileStream(FilePath, FileMode.Create)) // save title in Db
            {
                productDto.PhotoFile.CopyTo(stream);
            }

            var product = new Produtc
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                CategoryId = productDto.CategoryId,
                Photo = $"/Images/Photos/{FileName}"    // Fill Propraty
            };
            _UnitOfWork. Product.Create(product);
            _UnitOfWork.Compleate();
            return Ok();


        }
        [HttpPut]
        public IActionResult EditProduct([FromForm]ProductCreateDTO productDto, int? id)
        {
            if (ModelState.IsValid)
            {
            
                var productInDb = _UnitOfWork.Product.GetByID(i => i.Id == id);

                if (productInDb == null)
                {
                    return NotFound("The ptoduct is not Exist");
                }

      
                productInDb.Name = productDto.Name;
                productInDb.Description = productDto.Description;
                productInDb.Price = productDto.Price;
                productInDb.CategoryId = productDto.CategoryId;

           
                if (productDto.PhotoFile != null && productDto.PhotoFile.Length > 0)
                {
          
                    var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "Images", "Photos");

           
                 

                  
                    if (!string.IsNullOrEmpty(productInDb.Photo))
                    {
                        var oldPath = Path.Combine(Directory.GetCurrentDirectory(), productInDb.Photo.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(productDto.PhotoFile.FileName);
                    var filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        productDto.PhotoFile.CopyTo(stream);
                    }

          
                    productInDb.Photo = $"/Images/Photos/{fileName}";
                }
             

              
                _UnitOfWork.Product.Update(productInDb);
                _UnitOfWork.Compleate();

                return Ok(new { message = "the product is already update ", product = productInDb });
            }

            return BadRequest(ModelState);


        }
        [HttpDelete]

        public IActionResult DeleteProduct(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var  ProductInDb = _UnitOfWork. Product.GetByID(i => i.Id == id);

            if ( ProductInDb == null)
            {
                return NotFound("THe category has this Name not found ");
            }

            if (!string.IsNullOrEmpty(ProductInDb.Photo))
            {
                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), ProductInDb.Photo.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }

            _UnitOfWork. Product.Remove( ProductInDb);
            _UnitOfWork.Compleate();
            return Ok();
        }
    }
}
