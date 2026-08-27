using AutoMapper;
using Uday_Store.Business;
using Uday_Store.DataAdapters.DAInterfaces;
using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Mapping_Repository;
using Uday_Store.Mapping_Repository.RInterface;

namespace Uday_Store.DataAdapters
{
    public class CustomerDataAdapter : Repository<TblCustomer>, ICustomerDataAdapter
    {
        public CustomerDataAdapter(GoodsStoreApiContext context) : base(context)
        {

        }
    }
}
