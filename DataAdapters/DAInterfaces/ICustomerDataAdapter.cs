using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Mapping_Repository.RInterface;
using Uday_Store.Models;

namespace Uday_Store.DataAdapters.DAInterfaces
{
    public interface ICustomerDataAdapter : IRepository<TblCustomer>
    {
    }
}