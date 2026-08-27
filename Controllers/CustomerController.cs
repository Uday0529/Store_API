using Microsoft.AspNetCore.Mvc;
using Uday_Store.Business.Interfaces;
using Uday_Store.Models;

namespace Uday_Store.Controllers
{
    [Route("api/customers")]
    [ApiController]
    public class CustomerController(ICustomerService customerService) : ControllerBase
    {
        private readonly ICustomerService _customerService = customerService;

        [HttpGet]
        public Task<IEnumerable<CustomerViewModel>> GetAllCustomer(CancellationToken cancellationToken)
        {
            return _customerService.GetAllCustomer(cancellationToken);
        }
        [HttpGet("{id}")]
        public Task<CustomerViewModel> GetByIdCustomer([FromRoute] string id, CancellationToken cancellationToken)
        {
            return _customerService.GetByIdCustomer(id, cancellationToken);
        }

        [HttpPost]
        public Task<CustomerViewModel> AddCustomer([FromBody] UpsertCustomerViewModel addCustomer, CancellationToken cancellationToken)
        {
            return _customerService.AddCustomer(addCustomer, cancellationToken);
        }

        [HttpPut("{id}")]
        public Task<bool> UpdateCustomer([FromRoute] string id, UpsertCustomerViewModel updateCustomer, CancellationToken cancellationToken)
        {
            return _customerService.UpdateCustomer(id, updateCustomer, cancellationToken);
        }

        [HttpDelete("{id}")]
        public Task<bool> DeleteCustomer([FromRoute] string id, CancellationToken cancellationToken)
        {
            return _customerService.DeleteCustomer(id, cancellationToken);
        }

        [HttpGet("filter")]
        public Task<IEnumerable<CustomerViewModel>> GetFilterCustomer([FromQuery] SearchViewModel search, CancellationToken cancellationToken)
        {
            return _customerService.GetFilterCustomer(search, cancellationToken);
        }

    }
}
