namespace Uday_Store.Mapping_Repository.RInterface
{
    public interface IRepository<U> where U : class
    {
        Task<IEnumerable<U>> GetAllAsync(CancellationToken cancellationToken);
        Task<U> GetById(string Id, CancellationToken cancellationToken);
        Task<U> AddAsync(U viewModel , CancellationToken cancellationToken);
        Task<bool> UpdateAsync(U viewModel , CancellationToken cancellationToken);
        Task<bool> DeleteEntity(string id, CancellationToken cancellationToken);

    }
}
