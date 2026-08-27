using AutoMapper;
using System.Data;
using Uday_Store.Business.Interfaces;
using Uday_Store.DataAdapters.DAInterfaces;
using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Models;

namespace Uday_Store.Business
{
    public class OrderService(IOrderDataAdapter orderDataAdapter,
        IMapper mapper,
        IProductDataAdapter productDataAdapter,
        ICustomerDataAdapter customerDataAdapter,
        IOrderDetailDataAdapter orderDetailDataAdapter,
        OrderDetailService orderDetailService) : IOrderService
    {
        private readonly IOrderDataAdapter _orderDataAdapter = orderDataAdapter;
        private readonly IProductDataAdapter _productDataAdapter = productDataAdapter;
        private readonly ICustomerDataAdapter _customerDataAdapter = customerDataAdapter;
        private readonly IOrderDetailDataAdapter _orderDetailDataAdapter = orderDetailDataAdapter;
        private readonly IMapper _mapper = mapper;

        public async Task<OrderViewModel> GetbyIdOrder(string id, CancellationToken cancellationToken)
        {
            var getOrder = await _orderDataAdapter.GetById(id, cancellationToken);
            var mapOrder = _mapper.Map<OrderViewModel>(getOrder);
            return mapOrder;

        }

        
        public async Task<bool> DeleteOrder(string id, CancellationToken cancellationToken)
        {
            var response = true;
            var tblOrderDetails = await _orderDetailDataAdapter.GetAllAsync(cancellationToken);
            var orderDetails = tblOrderDetails.Where(od => od.FkOrderId == Convert.ToInt32(id)).ToList();
            foreach (var order in orderDetails)
            {
                response = await _orderDetailDataAdapter.DeleteEntity(Convert.ToString(order.PkOrderDetailId), cancellationToken);
            }
            response = await _orderDataAdapter.DeleteEntity(id, cancellationToken);
            return response;
        }

        public async Task<IEnumerable<OrderViewModel>> GetAllOrder(CancellationToken cancellationToken)
        {
            var tblOrder = await _orderDataAdapter.GetAllAsync(cancellationToken);
            var mapOrder = _mapper.Map<IEnumerable<OrderViewModel>>(tblOrder);
            return mapOrder;
        }

        public async Task<bool> UpdateOrder(string id, UpdateOrderViewModel updateOrder, CancellationToken cancellationToken)
        {
            if (id != updateOrder.id)
            {
                throw new BadHttpRequestException(nameof(id));
            }
            var tblOrder = await _orderDataAdapter.GetById(id, cancellationToken);
            var updOrder = _mapper.Map(updateOrder, tblOrder);
            if (updOrder.Status == "completed")
            {
                updOrder.CompleteDate = DateTime.Now;
            }
            var response = await _orderDataAdapter.UpdateAsync(updOrder, cancellationToken);
           return response;

        }

        public async Task<IEnumerable<OrderViewModel>> GetOrderByCustomerId(string customerId, CancellationToken cancellationToken)
        {
            var tblOrders = await _orderDataAdapter.GetAllAsync(cancellationToken);
            var filterOrders = tblOrders.Where(or => or.FkCustomerId == Convert.ToInt32(customerId)).ToList();
            if (filterOrders.Any())
            {
                return _mapper.Map<IEnumerable<OrderViewModel>>(filterOrders);
            }
            return [];
        }

        public async Task<IEnumerable<OrderFullDetails>> GetOrderByOrderNumber(string orderNumber, CancellationToken cancellationToken)
        {
            OrderFullDetails orderFullDetail = new();
            List<OrderFullDetails> orderFullDetails = new();
            var tblOrders = await _orderDataAdapter.GetAllAsync(cancellationToken);
            var tblOrderDetails = await _orderDetailDataAdapter.GetAllAsync(cancellationToken);
            var getOrder = tblOrders.FirstOrDefault(or => or.OrderNumber == orderNumber) ?? throw new KeyNotFoundException(nameof(orderNumber));
            getOrder.OrderItemCount = 0;
            var orderSku = await orderDetailService.GetAllSkuByOrderId(Convert.ToString(getOrder.PkOrderId), cancellationToken);
            int orderCount = 0;
            foreach (var orders in orderSku)
            {
                orderCount++;
                var getOrderDetails = tblOrderDetails.FirstOrDefault(od => od.FkOrderId == getOrder.PkOrderId);
                orderFullDetail = _mapper.Map<OrderFullDetails>(getOrder);
                orderFullDetail.orderItemCount = orderCount;
                var discount = getOrderDetails.Quantity * orders.RatePerItem * orders.Discount / 100;
                orderFullDetail.totalPrice = (int)((getOrderDetails.Quantity * orders.RatePerItem) - discount);
                orderFullDetail.quantity = getOrderDetails.Quantity;
                orderFullDetail.sku = orders.SKU;
                orderFullDetails.Add(orderFullDetail);
            }
            return orderFullDetails;
        }

        public Task<IEnumerable<OrderFullDetails>> AddOrder(string id, IEnumerable<Add_OrderDetails> orderDetails, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
