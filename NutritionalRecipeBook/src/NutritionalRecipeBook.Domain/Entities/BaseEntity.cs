using NutritionalRecipeBook.Domain.Interfaces;

namespace NutritionalRecipeBook.Domain.Entities
{
    public abstract class BaseEntity : IBaseEntity
    {
        public int Id { get; set; }
    }
}