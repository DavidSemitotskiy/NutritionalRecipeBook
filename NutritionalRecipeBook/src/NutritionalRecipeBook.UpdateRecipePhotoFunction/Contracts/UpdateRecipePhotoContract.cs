using Microsoft.AspNetCore.Http;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Contracts
{
    public class UpdateRecipePhotoContract
    {
        public string PreviousPhotoName { get; set; }

        public IFormFile Photo { get; set; }
    }
}