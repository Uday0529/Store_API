using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Uday_Store.Business.Interfaces;
using Uday_Store.Models;

namespace Uday_Store.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailsController(IOrderDetailService orderDetailService) : ControllerBase
    {
        private readonly IOrderDetailService _orderDetailService = orderDetailService;

        [HttpGet]
        public Task<IEnumerable<OrderDetailsViewModel>> GetAllOrderDetails(CancellationToken cancellationToken)
        {
            return _orderDetailService.GetAllOrderDetails(cancellationToken);
        }
        [HttpGet("{id}")]
        public Task<OrderDetailsViewModel> GetByOrdDetId([FromRoute, Required] string id, CancellationToken cancellationToken)
        {
            return _orderDetailService.GetByOrdDetId(id, cancellationToken);
        }
        [HttpPost]
        public Task<OrderDetailsViewModel> AddOrderDetails([FromBody] OrderDetailsViewModel orderDetailsViewModel, CancellationToken cancellationToken)
        {
            return _orderDetailService.AddOrderDetails(orderDetailsViewModel, cancellationToken);
        }
        [HttpPut("{id}")]
        public Task<bool> UpdateOrderDetail([FromRoute] string id, UpdateOrderDetailViewModel updateOrderDetail, CancellationToken cancellationToken)
        {
            return _orderDetailService.UpdateOrderDetail(id, updateOrderDetail, cancellationToken);
        }
        [HttpDelete("{id}")]
        public Task<bool> DeleteOrderDetals([FromRoute] string id, CancellationToken cancellationToken)
        {
            return _orderDetailService.DeleteOrderDetail(id, cancellationToken);
        }
        [HttpGet("Orders/{orderId}/GetSkuByOrderId")]
        public Task<IEnumerable<ProductViewModel>> GetAllSkuByOrderId([FromRoute, Required] string orderId, CancellationToken cancellationToken)
        {
            return _orderDetailService.GetAllSkuByOrderId(orderId, cancellationToken);
        }
    }

}
