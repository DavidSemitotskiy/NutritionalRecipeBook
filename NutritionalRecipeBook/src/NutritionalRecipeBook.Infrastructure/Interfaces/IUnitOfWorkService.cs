namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface IUnitOfWorkService : IDisposable
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}