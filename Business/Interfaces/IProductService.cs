using Uday_Store.Models;

namespace Uday_Store.Business.Interfaces
{
    public interface IProductService
    {
        Task<UpsertProductViewModel> AddProduct(UpsertProductViewModel add_UpdateProductViewModel, CancellationToken cancellationToken);
        Task<bool> DeleteProduct(string id, CancellationToken cancellationToken);
        Task<IEnumerable<ProductViewModel>> GetAllProduct(CancellationToken cancellationToken);
        Task<ProductViewModel> GetByIdProduct(string id, CancellationToken cancellationToken);
        Task<ProductViewModel> GetQuantityBySku(string sku, CancellationToken cancellationToken);
        Task<bool> UpdateProduct(string id, UpsertProductViewModel updateProduct, CancellationToken cancellationToken);
    }
}