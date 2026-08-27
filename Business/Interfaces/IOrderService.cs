using Uday_Store.Models;

namespace Uday_Store.Business.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderFullDetails>> AddOrder(string id, IEnumerable<Add_OrderDetails> orderDetails, CancellationToken cancellationToken);
        Task<bool> DeleteOrder(string id, CancellationToken cancellationToken);
        Task<IEnumerable<OrderViewModel>> GetAllOrder(CancellationToken cancellationToken);
        Task<OrderViewModel> GetbyIdOrder(string id, CancellationToken cancellationToken);
        Task<bool> UpdateOrder(string id, UpdateOrderViewModel updateOrder, CancellationToken cancellationToken);
        Task<IEnumerable<OrderViewModel>> GetOrderByCustomerId(string id, CancellationToken cancellationToken);
        Task<IEnumerable<OrderFullDetails>> GetOrderByOrderNumber(string orderNumber, CancellationToken cancellationToken);
    }
}