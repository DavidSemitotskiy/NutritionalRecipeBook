using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Infrastructure.Services
{
    public class UnitOfWorkService : IUnitOfWorkService
    {
        private readonly ApplicationContext _applicationContext;

        public UnitOfWorkService(ApplicationContext applicationContext)
        {
            _applicationContext = applicationContext;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _applicationContext.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _applicationContext.Dispose();
        }
    }
}