using PagedList;
using Microsoft.AspNetCore.Mvc;
using MyShope.Models.DTOModels;
using MyShope.Models.Repository;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Shoping.web.Controllers
{
    [Area("Coustmer")]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CoustmerController : ControllerBase
    {

        private readonly IUnitOfWork _unitOfWork;
        public CoustmerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

        }
        [HttpGet]
        public IActionResult ShowAllProducts(int  ?page)
        {
            var PagedNumber = page ?? 1; // how many pages
            int PageSize = 10; // count products
            var AllProducts = _unitOfWork.Product.GetAll().ToPagedList(PagedNumber,PageSize); ;
            return Ok(AllProducts);
        }

        [HttpPost]
        
        public IActionResult Details([FromForm] ShopingCartDTO shopingCart )
        {
            var product = _unitOfWork.Product.GetByID(i => i.Id == shopingCart.ProductId, "category");

            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (product == null)
            {
                return NotFound(); 
            }

            MyShope.Models.models.ShoppingCart Cartobject = _unitOfWork.Shopingcart.GetByID(u =>
           u.ApplicationUserID == userid && u.ProductId == shopingCart.ProductId
           );

            var shoping = new MyShope.Models.models.ShoppingCart
            {
                ProductId = shopingCart.ProductId,
                Count = shopingCart.Count,
                ApplicationUserID = userid
            };

            if (Cartobject == null) {

                _unitOfWork.Shopingcart.Create(shoping);
            }
            else
            {
                Cartobject.Count += shopingCart.Count;
            }

            _unitOfWork.Compleate();
            return Ok(product);
        }
    }
}
