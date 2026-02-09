using Dapper;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Resources.Scripts.Comment;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class DapperCommentRepository : ICommentRepository
    {
        private readonly IConnectionFactory _connectionFactory;

        public DapperCommentRepository(IConnectionFactory connection)
        {
            _connectionFactory = connection;
        }

        public Comment Add(Comment comment)
        {
            using var connection = _connectionFactory.Create();
            var commentId = connection.QuerySingle<int>(CommentScripts.Insert, comment);
            comment.Id = commentId;

            return comment;
        }

        public Comment Delete(Comment comment)
        {
            using var connection = _connectionFactory.Create();
            connection.Execute(CommentScripts.Delete, comment);

            return comment;
        }

        public IEnumerable<Comment> GetAll()
        {
            using var connection = _connectionFactory.Create();

            return connection.Query<Comment>(CommentScripts.GetAll);
        }

        public Comment GetById(int id)
        {
            using var connection = _connectionFactory.Create();

            return connection.QueryFirstOrDefault<Comment>(CommentScripts.GetById, new
            {
                Id = id
            });
        }

        public Comment Update(Comment comment)
        {
            using var connection = _connectionFactory.Create();
            connection.Execute(CommentScripts.Update, comment);

            return comment;
        }
    }
}