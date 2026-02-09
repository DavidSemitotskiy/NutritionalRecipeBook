using NutritionalRecipeBook.UpdateRecipePhotoFunction.Interfaces;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Wrappers
{
    public class GuidServiceWrapper : IGuidService
    {
        public Guid NewGuid()
        {
            return Guid.NewGuid();
        }
    }
}