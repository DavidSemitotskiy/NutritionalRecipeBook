using System.Data;

namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface IConnectionFactory
    {
        public IDbConnection Create();
    }
}