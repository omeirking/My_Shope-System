
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myshop.Utilities;
using MyShope.Models.models;
using MyShope.Models.ModelVM;
using MyShope.Models.Repository;
using System.Security.Claims;

namespace Shoping.web.Controllers
{
    [Area("Coustmer")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private decimal TotalCart;
        public CartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet("GetCart")]
        public IActionResult GetCart()
        {
           var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var ShopingCartVM = new ShopingCartVM
            {
                shopingCarts = _unitOfWork.Shopingcart.GetAll(u=>u.ApplicationUserID == userid, "Product")
            };
            foreach(var item in ShopingCartVM.shopingCarts)
            {
                ShopingCartVM.TotalCarts = (item.Product.Price * item.Count);
            }
            return Ok(ShopingCartVM);
        }

        [HttpGet("Summary")]
        public IActionResult GetSummary()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var ShopingCartVM = new ShopingCartVM
            {
                shopingCarts = _unitOfWork.Shopingcart.GetAll(u => u.ApplicationUserID == userid, "Product"),
                OrderHeader = new()
            };
            ShopingCartVM.OrderHeader.ApplicationUser = _unitOfWork.ApplicationUSer.GetByID(u => u.Id == userid);

            //            Data from register table and I can make DTO for these propraty
            
            ShopingCartVM.OrderHeader.FirstName = ShopingCartVM.OrderHeader.ApplicationUser.FirstName;
            ShopingCartVM.OrderHeader.LastName = ShopingCartVM.OrderHeader.ApplicationUser.LastName;
            ShopingCartVM.OrderHeader.Address = ShopingCartVM.OrderHeader.ApplicationUser.Address;
            ShopingCartVM.OrderHeader.City = ShopingCartVM.OrderHeader.ApplicationUser.City;
            ShopingCartVM.OrderHeader.Phone = ShopingCartVM.OrderHeader.ApplicationUser.Phone;

            foreach(var item in ShopingCartVM.shopingCarts)
            {
                ShopingCartVM.OrderHeader.TotalPrice = (item.Count * item.Product.Price);
            }



            return Ok(ShopingCartVM);
        }

        [HttpPost("PostSummary")] // with bootstrap
        public IActionResult PostSummary(ShopingCartVM shopingCartVM)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            shopingCartVM.shopingCarts = _unitOfWork.Shopingcart.GetAll(u => u.ApplicationUserID == userid, "Product");

            shopingCartVM.OrderHeader.OrderStatus = ConstProp.Pending;
            shopingCartVM.OrderHeader.PaymentStatus = ConstProp.Pending;
            shopingCartVM.OrderHeader.AppliCationUSerID = userid;

            foreach (var item in shopingCartVM.shopingCarts)
            {
                shopingCartVM.OrderHeader.TotalPrice = (item.Count * item.Product.Price);
            }

            _unitOfWork.OrderHeader.Create(shopingCartVM.OrderHeader);
            _unitOfWork.Compleate();
            foreach(var item in shopingCartVM.shopingCarts)
            {
                OrderDetails orderDetails = new OrderDetails
                {
                    ProductId = item.ProductId,
                    OrderID = item.ID, // id for cart
                    Price = item.Product.Price,
                    Count = item.Count
                };
                _unitOfWork.OrderDetails.Create(orderDetails);
                _unitOfWork.Compleate();
            }

            return Ok(shopingCartVM);
        }
        [HttpPost("OrderConfirmition")]
        public IActionResult OrderConfirmition(int orderHeaderID)
        {
            // Edit Order Status 
            var OrderHeasderInDB = _unitOfWork.OrderHeader.GetByID(i => i.ID == orderHeaderID);

            if (OrderHeasderInDB.OrderStatus == ConstProp.Pending)
            {
                _unitOfWork.OrderHeader.updateOrderStatus(orderHeaderID, ConstProp.Approve, ConstProp.Approve);
                _unitOfWork.Compleate();
            }
            // Delelte Cart For User

            var cartwithUer = _unitOfWork.Shopingcart.GetAll(u => u.ApplicationUserID == OrderHeasderInDB.AppliCationUSerID);
            _unitOfWork.Shopingcart.RemoveRange(cartwithUer);
            _unitOfWork.Compleate();
            return Ok(OrderHeasderInDB);

        }


        [HttpDelete]
        public IActionResult DeleteCart(int CartId)
        {
            var CartIdInDB = _unitOfWork.Shopingcart.GetByID(i=>i.ID == CartId);
            if(CartIdInDB is null)
            {
                return NotFound($"the cart id has this id {CartId} not found");
            }
            _unitOfWork.Shopingcart.Remove(CartIdInDB);
            _unitOfWork.Compleate();
            return Ok(CartIdInDB);
        }

        [HttpPost("Plus")]
        public IActionResult Plus(int CartId)
        {
            var CartIdInDB = _unitOfWork.Shopingcart.GetByID(i => i.ID == CartId);
            _unitOfWork.Shopingcart.increaseCount(CartIdInDB,1);
          
            _unitOfWork.Compleate();
            return Ok(CartIdInDB);
        }
        [HttpPost("Mince")]
        public IActionResult Mince(int CartId)
        {
            var CartIdInDB = _unitOfWork.Shopingcart.GetByID(i => i.ID == CartId);
            _unitOfWork.Shopingcart.DecreseCount(CartIdInDB, 1);

            _unitOfWork.Compleate();
            return Ok(CartIdInDB);
        }

    }
}
