namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Interfaces
{
    public interface IBlobStorageService
    {
        public Task UploadAsync(string name, Stream content, string contentType);

        public Task DeleteBlobIfExistsAsync(string name);
    }
}