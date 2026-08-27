using Uday_Store.Models;

namespace Uday_Store.Business.Interfaces
{
    public interface IOrderDetailService
    {
        Task<OrderDetailsViewModel> AddOrderDetails(OrderDetailsViewModel orderDetailsViewModel, CancellationToken cancellationToken);
        Task<bool> DeleteOrderDetail(string id, CancellationToken cancellationToken);
        Task<IEnumerable<OrderDetailsViewModel>> GetAllOrderDetails(CancellationToken cancellationToken);
        Task<IEnumerable<ProductViewModel>> GetAllSkuByOrderId(string orderId, CancellationToken cancellationToken);
        Task<OrderDetailsViewModel> GetByOrdDetId(string id, CancellationToken cancellationToken);
        Task<bool> UpdateOrderDetail(string id, UpdateOrderDetailViewModel updateOrderDetail, CancellationToken cancellationToken);
    }
}