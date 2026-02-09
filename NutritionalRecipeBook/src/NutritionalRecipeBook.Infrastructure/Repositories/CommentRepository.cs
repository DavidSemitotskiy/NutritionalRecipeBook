using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Services;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class CommentRepository : GenericRepository<Comment>, ICommentRepository
    {
        public CommentRepository(ApplicationContext applicationContext) : base(applicationContext)
        {
        }
    }
}