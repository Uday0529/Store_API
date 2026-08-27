using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Uday_Store.Business.Interfaces;
using Uday_Store.Models;

namespace Uday_Store.Controllers
{
    [Route("api/customers/{customerId}/orders")]
    [ApiController]
    public class OrderController(IOrderService orderSerivce) : ControllerBase
    {
        private readonly IOrderService _orderService = orderSerivce;

        // Method to add order for customer
        [HttpPost]
        public async Task<IEnumerable<OrderFullDetails>> AddOrder([FromRoute, Required] string customerId, [FromBody] IEnumerable<Add_OrderDetails> orderDetails, CancellationToken cancellationToken)
        {
            return await _orderService.AddOrder(customerId, orderDetails, cancellationToken);
        }

        // method to update order for customer
        [HttpPut("{orderId}")]
        public Task<bool> UdpateOrder([FromRoute] string customerId, [FromRoute] int orderId, [FromBody] UpdateOrderViewModel updateOrder, CancellationToken cancellationToken)
        {
            return _orderService.UpdateOrder(customerId, updateOrder, cancellationToken);
        }

        [HttpGet]
        public Task<IEnumerable<OrderViewModel>> GetOrderByCustomerId([FromRoute] string customerId, CancellationToken cancellationToken)
        {
            return _orderService.GetOrderByCustomerId(customerId, cancellationToken);
        }
    }
}
