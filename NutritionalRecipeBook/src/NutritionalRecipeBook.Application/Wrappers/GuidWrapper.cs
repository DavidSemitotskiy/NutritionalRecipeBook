using NutritionalRecipeBook.Application.Interfaces;

namespace NutritionalRecipeBook.Application.Wrappers
{
    public class GuidWrapper : IGuid
    {
        public Guid NewGuid()
        {
            return Guid.NewGuid();
        }
    }
}