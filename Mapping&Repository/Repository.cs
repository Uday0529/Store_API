using Microsoft.EntityFrameworkCore;
using Uday_Store.DataAdapters.DBModels;

namespace Uday_Store.Mapping_Repository
{
    public abstract class Repository<U>(GoodsStoreApiContext context) where U : class
    {
        private readonly GoodsStoreApiContext _context = context;

        public async Task<IEnumerable<U>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Set<U>().ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<U> GetById(string Id, CancellationToken cancellationToken)
        {
            return await _context.Set<U>().FindAsync(Convert.ToInt32(Id), cancellationToken) ?? throw new KeyNotFoundException(nameof(Id));
        }

        public async Task<U> AddAsync(U viewModel, CancellationToken cancellationToken)
        {
            var createdOn = viewModel.GetType().GetProperty("CreatedOn");//get property of createdOn
            createdOn?.SetValue(viewModel, DateTime.Now);// to set value of date in createdOn
            await _context.Set<U>().AddAsync(viewModel, cancellationToken);
            await _context.SaveChangesAsync();
            return viewModel;
        }

        public async Task<bool> UpdateAsync(U viewModel, CancellationToken cancellationToken)
        {

            var updateOn = viewModel.GetType().GetProperty("UpdateOn");
            updateOn?.SetValue(viewModel, DateTime.Now);
            _context.Set<U>().Update(viewModel);
            await _context.SaveChangesAsync();
            return true;//
        }

        public async Task<bool> DeleteEntity(string Id, CancellationToken cancellationToken)
        {
            var getEntity = await _context.Set<U>().FindAsync(Convert.ToInt32(Id), cancellationToken) ?? throw new KeyNotFoundException(nameof(Id));
            _context.Set<U>().Remove(getEntity);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
