using AutoMapper;
using Uday_Store.Business.Interfaces;
using Uday_Store.Controllers;
using Uday_Store.DataAdapters;
using Uday_Store.DataAdapters.DAInterfaces;
using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Models;

namespace Uday_Store.Business
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IOrderDetailDataAdapter _orderDetailDataAdapter;
        private readonly IMapper _mapper;
        private readonly IProductDataAdapter _productDataAdapter;
        public OrderDetailService(IOrderDetailDataAdapter orderDetailDataAdapter, IMapper mapper, IProductDataAdapter productDataAdapter)
        {
            _orderDetailDataAdapter = orderDetailDataAdapter;
            _mapper = mapper;
            _productDataAdapter = productDataAdapter;
        }
        public async Task<OrderDetailsViewModel> AddOrderDetails(OrderDetailsViewModel orderDetailsViewModel, CancellationToken cancellationToken)
        {
            var mapDataDb = _mapper.Map<TblOrderDetail>(orderDetailsViewModel);
            var addData = _orderDetailDataAdapter.AddAsync(mapDataDb, cancellationToken);
            var mapDataVp = _mapper.Map<OrderDetailsViewModel>(addData);
            return mapDataVp;

        }

        public async Task<bool> DeleteOrderDetail(string id, CancellationToken cancellationToken)
        {
            var response = true;
            var tblOrderDetails = await _orderDetailDataAdapter.GetAllAsync(cancellationToken);
            var getAllOrderDetails = tblOrderDetails.Where(od => od.PkOrderDetailId == Convert.ToInt32(id)).ToList();
            foreach (var orderDetail in getAllOrderDetails)
            {
                response = await _orderDetailDataAdapter.DeleteEntity(Convert.ToString(orderDetail.PkOrderDetailId), cancellationToken);
            }
            return response;
        }

        public async Task<IEnumerable<OrderDetailsViewModel>> GetAllOrderDetails(CancellationToken cancellationToken)
        {
            var tblOrderDetail = await _orderDetailDataAdapter.GetAllAsync(cancellationToken);
            var mapData = _mapper.Map<IEnumerable<OrderDetailsViewModel>>(tblOrderDetail);
            return mapData;
        }

        public async Task<IEnumerable<ProductViewModel>> GetAllSkuByOrderId(string orderId, CancellationToken cancellationToken)
        {
            var orderDet = new List<ProductViewModel>();
            var tblOrderDetails = await _orderDetailDataAdapter.GetAllAsync(cancellationToken);
            var tblProduct = await _productDataAdapter.GetAllAsync(cancellationToken);
            var filterOrderDetail = tblOrderDetails.Where(od => od.FkOrderId == Int32.Parse(orderId)).ToList();
            foreach (var orderDetail in filterOrderDetail)
            {
                var filterProduct = tblProduct.FirstOrDefault(p => p.PkProductId == orderDetail.FkProductId);
                if (filterProduct != null)
                {
                    var filterData = _mapper.Map<ProductViewModel>(filterProduct);
                    orderDet.Add(filterData);
                }

            }
            return orderDet;

        }

        public async Task<OrderDetailsViewModel> GetByOrdDetId(string id, CancellationToken cancellationToken)
        {
            var orderDetail = await _orderDetailDataAdapter.GetById(id, cancellationToken);
            var mapData = _mapper.Map<OrderDetailsViewModel>(orderDetail);
            return mapData;
        }

        public async Task<bool> UpdateOrderDetail(string id, UpdateOrderDetailViewModel updateOrderDetail, CancellationToken cancellationToken)
        {
            if (id != updateOrderDetail.id)
            {
                throw new BadHttpRequestException(nameof(id));
            }
            var orderDetail = await _orderDetailDataAdapter.GetById(id, cancellationToken);
            var updOrderDetail = _mapper.Map(updateOrderDetail, orderDetail);
            var response = await _orderDetailDataAdapter.UpdateAsync(updOrderDetail, cancellationToken);
            if (response != true)
            {
                return false;
            }
            return true;

        }

    }
}
