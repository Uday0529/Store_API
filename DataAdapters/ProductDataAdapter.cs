using AutoMapper;
using Uday_Store.DataAdapters.DAInterfaces;
using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Mapping_Repository;

namespace Uday_Store.DataAdapters
{
    public class ProductDataAdapter : Repository<TblProduct>, IProductDataAdapter
    {
        public ProductDataAdapter(GoodsStoreApiContext context) : base(context)
        {

        }
    }
}
