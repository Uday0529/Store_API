using Uday_Store.Models;

namespace Uday_Store.Business.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerViewModel>> GetAllCustomer(CancellationToken cancellationToken);
        Task<CustomerViewModel> GetByIdCustomer(string Id, CancellationToken cancellationToken);
        Task<CustomerViewModel> AddCustomer(UpsertCustomerViewModel addCustomer, CancellationToken cancellationToken);
        Task<bool> UpdateCustomer(string id, UpsertCustomerViewModel updateCustomer, CancellationToken cancellationToken);
        Task<bool> DeleteCustomer(string id, CancellationToken cancellationToken);
        Task<IEnumerable<CustomerViewModel>> GetFilterCustomer(SearchViewModel search, CancellationToken cancellationToken);
    }
}