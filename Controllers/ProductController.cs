using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Uday_Store.Business.Interfaces;
using Uday_Store.Models;

namespace Uday_Store.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductController(IProductService productService) : ControllerBase
    {
        private readonly IProductService _productService = productService;

        [HttpGet]
        public Task<IEnumerable<ProductViewModel>> GetAllProduct(CancellationToken cancellationToken)
        {
            return _productService.GetAllProduct(cancellationToken);
        }
        [HttpGet("{id}")]
        public Task<ProductViewModel> GetByIdProduct([FromRoute, Required] string id, CancellationToken cancellationToken)
        {
            return _productService.GetByIdProduct(id, cancellationToken);
        }
        [HttpPost]
        public Task<UpsertProductViewModel> AddProduct([FromBody] UpsertProductViewModel add_UpdateProductViewModel, CancellationToken cancellationToken)
        {
            return _productService.AddProduct(add_UpdateProductViewModel, cancellationToken);
        }
        [HttpPut("{id}")]
        public Task<bool> UpdateProduct([FromRoute] string id, [FromBody] UpsertProductViewModel updateProduct, CancellationToken cancellationToken)
        {
            return _productService.UpdateProduct(id, updateProduct, cancellationToken);
        }
        [HttpDelete("{id}")]
        public Task<bool> DeleteProduct([FromRoute] string id, CancellationToken cancellationToken)
        {
            return _productService.DeleteProduct(id, cancellationToken);
        }
        [HttpGet("{sku}/count")]
        public Task<ProductViewModel> GetQuantityBySku([FromRoute] string sku, CancellationToken cancellationToken)
        {
            return _productService.GetQuantityBySku(sku, cancellationToken);
        }

    }
}
