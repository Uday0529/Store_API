using Uday_Store.DataAdapters.DAInterfaces;
using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Mapping_Repository;

namespace Uday_Store.DataAdapters
{
    public class OrderDataAdapter(GoodsStoreApiContext context) : Repository<TblOrder>(context), IOrderDataAdapter
    {

    }
}
