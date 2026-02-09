namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface IUpdatePhotoFunctionHttpClient
    {
        public Task<HttpResponseMessage> PutAsync(string requestUri, MultipartFormDataContent multipartFormDataContent);
    }
}