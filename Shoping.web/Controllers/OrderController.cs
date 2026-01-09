using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using myshop.Utilities;
using MyShope.Models.models;
using MyShope.Models.ModelVM;
using MyShope.Models.Repository;

namespace Shoping.web.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = ConstProp.AdminRole)]
    [Route("api/[controller]")]
    [ApiController]

    public class OrderController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public OrderController(IUnitOfWork unitOfWork)
        {

            _unitOfWork = unitOfWork;
        }
        [HttpGet("OrdersHeader")]
        public IActionResult GetAllOrdersHeaders()
        {
            var AllOrder = _unitOfWork.OrderHeader.GetAll(includeword: "ApplicationUser");
            return Ok(AllOrder);
        }

        [HttpGet("OrdersDetails")]
        public IActionResult GetAllOrdersDetails(int OrderHeaderId)
        {
            OrderHandD orderVM = new OrderHandD
            {
                OrderHeader = _unitOfWork.OrderHeader.GetByID(i => i.ID == OrderHeaderId, includeword: "ApplicationUser"),
                orderDetails = _unitOfWork.OrderDetails.GetAll(u => u.OrderID == OrderHeaderId, includeword: "Product")
            };
            return Ok(orderVM);
        }

        [HttpPost("UpdateOrder")]
        public IActionResult UpdateOrder(int OrderHeaderId, OrderVM orderVM)
        {
            var OrderInDB = _unitOfWork.OrderHeader.GetByID(u => u.ID == OrderHeaderId, includeword: "ApplicationUser");
            if(OrderInDB is null)
            {
                return NotFound();
            }
            OrderInDB.FirstName = orderVM.OrderHeader.FirstName;
            OrderInDB.LastName = orderVM.OrderHeader.LastName ;
            OrderInDB.Address = orderVM.OrderHeader.Address;
            OrderInDB.Phone = orderVM.OrderHeader.Phone;
            OrderInDB.City = orderVM.OrderHeader.City;

            if (OrderInDB.Carrier != null)
            {
                OrderInDB.Carrier = orderVM.OrderHeader.Carrier;
            }
            if (OrderInDB.TrackingNumber != null)
            {
                OrderInDB.TrackingNumber = orderVM.OrderHeader.TrackingNumber;
            }

            _unitOfWork.OrderHeader.update(OrderInDB);
            _unitOfWork.Compleate();

            return Ok(OrderInDB);

        }

        [HttpPost("StartProccess")]
        public IActionResult StartProccess(int OrderHeaderId)
        {
             _unitOfWork.OrderHeader.updateOrderStatus(OrderHeaderId, ConstProp.Proccessing,null);
            _unitOfWork.Compleate();

            return Ok();

        }

        [HttpPost("Shiped")]
        public IActionResult StartShiped(int OrderHeaderId,OrderVM orderVM)
        {
            var OrderInDB = _unitOfWork.OrderHeader.GetByID(u => u.ID == OrderHeaderId);
            if (OrderInDB is null)
            {
                return NotFound();
            }

            OrderInDB.Carrier = orderVM.OrderHeader.Carrier;
            OrderInDB.TrackingNumber = orderVM.OrderHeader.TrackingNumber;
            OrderInDB.OrderStatus = ConstProp.Shipped;
            OrderInDB.ShippingDate = DateTime.Now;

            _unitOfWork.OrderHeader.update(OrderInDB);
            _unitOfWork.Compleate();

            return Ok(OrderInDB);

        }
        [HttpPost("CancelOrder")]
        public IActionResult CancelOrder(int OrderHeaderId)
        {
            var OrderInDB = _unitOfWork.OrderHeader.GetByID(u => u.ID == OrderHeaderId);
            if (OrderInDB is null)
            {
                return NotFound();
            }
            //     check Approved or Not

            _unitOfWork.OrderHeader.Remove(OrderInDB);
          

     
            

            
            _unitOfWork.Compleate();

            return Ok(OrderInDB);

        }
    } 
}
