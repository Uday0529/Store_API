using AutoMapper;
using Uday_Store.Business.Interfaces;
using Uday_Store.DataAdapters;
using Uday_Store.DataAdapters.DAInterfaces;
using Uday_Store.DataAdapters.DBModels;
using Uday_Store.Models;

namespace Uday_Store.Business
{
    public class ProductService : IProductService
    {
        private readonly IProductDataAdapter _productDataAdapter;
        private readonly IMapper _mapper;
        public ProductService(IProductDataAdapter productDataAdapter, IMapper mapper)
        {
            _productDataAdapter = productDataAdapter;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductViewModel>> GetAllProduct(CancellationToken cancellationToken)
        {
            var tblProducts = await _productDataAdapter.GetAllAsync(cancellationToken);
            var mapProducts = _mapper.Map<IEnumerable<ProductViewModel>>(tblProducts);
            return mapProducts;
        }

        public async Task<ProductViewModel> GetByIdProduct(string id, CancellationToken cancellationToken)
        {
            var productData = await _productDataAdapter.GetById(id, cancellationToken);
            var mapProduct = _mapper.Map<ProductViewModel>(productData);
            return mapProduct;
        }

        public async Task<UpsertProductViewModel> AddProduct(UpsertProductViewModel add_UpdateProductViewModel, CancellationToken cancellationToken)
        {
            var mapDb = _mapper.Map<TblProduct>(add_UpdateProductViewModel);
            var addProduct = await _productDataAdapter.AddAsync(mapDb, cancellationToken);
            var mapVw = _mapper.Map<UpsertProductViewModel>(addProduct);
            return mapVw;
        }

        public async Task<bool> UpdateProduct(string id, UpsertProductViewModel updateProduct, CancellationToken cancellationToken)
        {
            if (id != updateProduct.Id.ToString())
            {
                throw new InvalidDataException(nameof(id));
            }
            var tblProduct = await _productDataAdapter.GetById(id, cancellationToken);
            var updPro = _mapper.Map(updateProduct, tblProduct);
            var updatePro = await _productDataAdapter.UpdateAsync(updPro, cancellationToken);

            if (updatePro != true)
            {
                return false;
            }
            return true;
        }

        public Task<bool> DeleteProduct(string id, CancellationToken cancellationToken)
        {
            return _productDataAdapter.DeleteEntity(id, cancellationToken);
        }

        public async Task<ProductViewModel> GetQuantityBySku(string sku, CancellationToken cancellationToken)
        {
            var tblProduct = await _productDataAdapter.GetAllAsync(cancellationToken);
            var checkProduct = tblProduct.FirstOrDefault(p => p.Sku == sku) ?? throw new KeyNotFoundException(nameof(sku));
            var mapProductVm = _mapper.Map<ProductViewModel>(checkProduct);
            return mapProductVm;
        }
    }
}
