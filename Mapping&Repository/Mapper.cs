using AutoMapper;
using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Models;

namespace Uday_Store.Mapping_Repository
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            //Customer
            CreateMap<TblCustomer, CustomerViewModel>()   //for DBTableOfCustomer
                .ForMember(d => d.Id, s => s.MapFrom(src => src.PkCustomerId))
                .ForMember(d => d.CustomerName, s => s.MapFrom(src => src.CustomerName))
                .ForMember(d => d.PhoneNumber, s => s.MapFrom(src => src.PhoneNo))
                .ForMember(d => d.Address, s => s.MapFrom(src => src.Address))
                .ForMember(d => d.CreatedDate, s => s.MapFrom(src => src.CreatedOn))
                .ForMember(d => d.Email, s => s.MapFrom(src => src.Email))
                .ReverseMap();
            CreateMap<UpsertCustomerViewModel, TblCustomer>()  //for AddCustomer
                .ForMember(d => d.PkCustomerId, s => s.MapFrom(src => src.Id))
                .ForMember(d => d.Address, s => s.MapFrom(src => src.Address))
                .ForMember(d => d.CustomerName, s => s.MapFrom(src => src.CustomerName))
                .ForMember(d => d.PhoneNo, s => s.MapFrom(src => src.PhoneNumber))
                .ForMember(d => d.Email, s => s.MapFrom(src => src.Email))
                .ReverseMap();

            //Product
            CreateMap<TblProduct, ProductViewModel>()
                .ForMember(d => d.Id, s => s.MapFrom(src => src.PkProductId))
                .ForMember(d => d.SKU, s => s.MapFrom(src => src.Sku))
                .ForMember(d => d.RatePerItem, s => s.MapFrom(src => src.RatePerItme))
                .ForMember(d => d.Discount, s => s.MapFrom(src => src.Discount))
                .ForMember(d => d.CreatedOn, s => s.MapFrom(src => src.CreatedOn))
                .ForMember(d => d.UpdateOn, s => s.MapFrom(src => src.UpdateOn))
                .ReverseMap();
            CreateMap<UpsertProductViewModel, TblProduct>()
                .ForMember(ds => ds.PkProductId, s => s.MapFrom(src => src.Id))
                .ForMember(ds => ds.Sku, s => s.MapFrom(src => src.SKU))
                .ForMember(ds => ds.RatePerItme, s => s.MapFrom(src => src.RatePerItem))
                .ForMember(ds => ds.Discount, s => s.MapFrom(src => src.Discount)).ReverseMap();

            //Order
            CreateMap<TblOrder, OrderViewModel>()
                .ForMember(ds => ds.id, s => s.MapFrom(src => src.PkOrderId))
                .ForMember(ds => ds.customerId, s => s.MapFrom(src => src.FkCustomerId))
                .ForMember(ds => ds.totalPrice, s => s.MapFrom(src => src.TotalPrice))
                .ForMember(ds => ds.status, s => s.MapFrom(src => src.Status))
                .ForMember(ds => ds.orderNumber, s => s.MapFrom(src => src.OrderNumber))
                .ForMember(ds => ds.orderItemCount, s => s.MapFrom(src => src.OrderItemCount))
                .ForMember(ds => ds.createdOn, s => s.MapFrom(src => src.CreatedOn))
                .ForMember(ds => ds.completeDate, s => s.MapFrom(src => src.CompleteDate))
                .ReverseMap();
            CreateMap<TblOrder, UpdateOrderViewModel>()
                .ForMember(ds => ds.id, s => s.MapFrom(src => src.PkOrderId))
                .ForMember(ds => ds.status, s => s.MapFrom(src => src.Status))
                .ReverseMap();
#pragma warning disable IDE0058 // Expression value is never used
            CreateMap<TblOrder, OrderViewModel>()
                .ForMember(ds => ds.id, s => s.MapFrom(src => src.PkOrderId))
                .ForMember(ds => ds.customerId, s => s.MapFrom(src => src.FkCustomerId))
                .ForMember(ds => ds.totalPrice, s => s.MapFrom(src => src.TotalPrice))
                .ForMember(ds => ds.status, s => s.MapFrom(src => src.Status))
                .ForMember(ds => ds.orderNumber, s => s.MapFrom(src => src.OrderNumber))
                .ForMember(ds => ds.orderItemCount, s => s.MapFrom(src => src.OrderItemCount))
                .ForMember(ds => ds.createdOn, s => s.MapFrom(src => src.CreatedOn))
                .ReverseMap();
#pragma warning restore IDE0058 // Expression value is never used
            CreateMap<OrderFullDetails, OrderViewModel>()
                 .ForMember(ds => ds.id, s => s.MapFrom(src => src.Orderid))
                .ForMember(ds => ds.customerId, s => s.MapFrom(src => src.customerId))
                .ForMember(ds => ds.totalPrice, s => s.MapFrom(src => src.totalPrice))
                .ForMember(ds => ds.status, s => s.MapFrom(src => src.status))
                .ForMember(ds => ds.orderNumber, s => s.MapFrom(src => src.orderNumber))
                .ForMember(ds => ds.orderItemCount, s => s.MapFrom(src => src.orderItemCount))
                .ForMember(ds => ds.createdOn, s => s.MapFrom(src => src.createdOn))
                .ReverseMap();

            //Orderdetails
#pragma warning disable IDE0058 // Expression value is never used
            CreateMap<TblOrderDetail, OrderDetailsViewModel>()
                .ForMember(d => d.id, s => s.MapFrom(src => src.PkOrderDetailId))
                .ForMember(d => d.fkOrderId, s => s.MapFrom(src => src.FkOrderId))
                .ForMember(d => d.fkProductId, s => s.MapFrom(src => src.FkProductId))
                .ForMember(d => d.quantity, s => s.MapFrom(src => src.Quantity))
                .ForMember(d => d.orderPrice, s => s.MapFrom(src => src.OrderPrice))
                .ReverseMap();
#pragma warning restore IDE0058 // Expression value is never used
            //addOrderDetails and Order at sametime

            CreateMap<TblOrder, OrderFullDetails>()
                 .ForMember(d => d.Orderid, s => s.MapFrom(src => src.PkOrderId))
                 .ForMember(d => d.customerId, s => s.MapFrom(src => src.FkCustomerId))
                 .ForMember(d => d.orderNumber, s => s.MapFrom(src => src.OrderNumber))
                 .ForMember(d => d.completeDate, s => s.MapFrom(src => src.CompleteDate))
                 .ForMember(d => d.createdOn, s => s.MapFrom(src => src.CreatedOn))
                 .ForMember(d => d.status, s => s.MapFrom(src => src.Status))
                 .ForMember(d => d.totalPrice, s => s.MapFrom(src => src.TotalPrice)).ReverseMap();

            CreateMap<UpdateOrderDetailViewModel, TblOrderDetail>()
                .ForMember(d => d.PkOrderDetailId, s => s.MapFrom(src => src.id))
                .ForMember(d => d.FkProductId, s => s.MapFrom(src => src.fkProductId))
                .ForMember(d => d.Quantity, s => s.MapFrom(src => src.quantity))
                .ForMember(d => d.FkOrderId, s => s.MapFrom(src => src.fkOrderId))
                .ForMember(d => d.OrderPrice, s => s.MapFrom(src => src.orderPrice)).ReverseMap();

        }
    }
}
