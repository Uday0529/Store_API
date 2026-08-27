using Uday_Store.Business.Interfaces;
using Uday_Store.Models;
using Uday_Store.DataAdapters.DAInterfaces;
using AutoMapper;
using Uday_Store.DataAdapters.DBModels;
using System.Net;
namespace Uday_Store.Business
{
    public class CustomerService(ICustomerDataAdapter customerDataAdapter, IMapper mapper) : ICustomerService
    {
        private readonly ICustomerDataAdapter _customerDataAdapter = customerDataAdapter;
        private readonly IMapper _mapper = mapper;

        public async Task<IEnumerable<CustomerViewModel>> GetAllCustomer(CancellationToken cancellationToken)
        {
            var tblCustomers = await _customerDataAdapter.GetAllAsync(cancellationToken);
            var mapCustomer = _mapper.Map<IEnumerable<CustomerViewModel>>(tblCustomers);
            return mapCustomer;
        }

        public async Task<CustomerViewModel> GetByIdCustomer(string Id, CancellationToken cancellationToken)
        {
            var customer = await _customerDataAdapter.GetById(Id, cancellationToken);
            var mapCustomer = _mapper.Map<CustomerViewModel>(customer);
            return mapCustomer;
        }

        public async Task<CustomerViewModel> AddCustomer(UpsertCustomerViewModel addCustomer, CancellationToken cancellationToken)
        {
            var mapAddCust = _mapper.Map<TblCustomer>(addCustomer);
            var addData = await _customerDataAdapter.AddAsync(mapAddCust, cancellationToken);
            var mapShowCust = _mapper.Map<CustomerViewModel>(addData);
            return mapShowCust;
        }

        public async Task<bool> UpdateCustomer(string id, UpsertCustomerViewModel updateCustomer, CancellationToken cancellationToken)
        {
            if (id != updateCustomer.Id.ToString())
            {
                throw new InvalidDataException(nameof(id));
            }

            var tblCustomer = await _customerDataAdapter.GetById(id, cancellationToken);
            var updCust = _mapper.Map(updateCustomer, tblCustomer);
            return await _customerDataAdapter.UpdateAsync(updCust, cancellationToken);
        }

        public Task<bool> DeleteCustomer(string id, CancellationToken cancellationToken)
        {
            return _customerDataAdapter.DeleteEntity(id, cancellationToken);
        }

        public async Task<IEnumerable<CustomerViewModel>> GetFilterCustomer(SearchViewModel search, CancellationToken cancellationToken)
        {
            var tblCustomers = await _customerDataAdapter.GetAllAsync(cancellationToken);
            List<TblCustomer> tblCustomer = new();
            //var tblCustomers = customers.Where(c => c.CustomerName == search.CustomerName || c.Address == search.Address
            //                                              || c.PkCustomerId == search.Id || c.PhoneNo == search.PhoneNumber
            //                                              || c.Email == search.Email || c.CreatedOn == search.CreatedDate) ?? throw new KeyNotFoundException("Customer not found");
            if (search.Id != null)
            {
                tblCustomer.Add(await _customerDataAdapter.GetById(search.Id, cancellationToken));
            }
            if (search.CustomerName != null)
            {
                tblCustomer.Add(tblCustomers.FirstOrDefault(c => c.CustomerName == search.CustomerName) ?? throw new KeyNotFoundException("Customer not found by Name"));
            }
            if (search.Address != null)
            {
                tblCustomer.Add(tblCustomers.FirstOrDefault(c => c.Address == search.Address) ?? throw new KeyNotFoundException("Customer not found by Address"));
            }
            if (search.PhoneNumber != null)
            {
                tblCustomer.Add(tblCustomers.FirstOrDefault(c => c.PhoneNo == search.PhoneNumber) ?? throw new KeyNotFoundException("Customer not found by Phone Number"));
            }
            if (search.Email != null)
            {
                tblCustomer.Add(tblCustomers.FirstOrDefault(c => c.Email == search.Email) ?? throw new KeyNotFoundException("Customer not found by Email"));
            }
            if (search.CreatedDate != null)
            {
                tblCustomer.Add(tblCustomers.FirstOrDefault(c => c.CreatedOn == search.CreatedDate) ?? throw new KeyNotFoundException("Customer not found by Date"));
            }
            return _mapper.Map<IEnumerable<CustomerViewModel>>(tblCustomer);
        }
    }
}

