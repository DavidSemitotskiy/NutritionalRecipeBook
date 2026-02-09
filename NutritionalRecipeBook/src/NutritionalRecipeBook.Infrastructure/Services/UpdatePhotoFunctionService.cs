using System.Net;
using System.Net.Http.Headers;
using NutritionalRecipeBook.Domain.Constants;
using NutritionalRecipeBook.Domain.Models;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Infrastructure.Services
{
    public class UpdatePhotoFunctionService : IUpdatePhotoFunctionService
    {
        private const string UpdatePhotoEndpoint = "/api/recipe/photo/update";
        private const string PhotoFormProperty = "photo";
        private const string PreviousNameFormProperty = "previousName";

        private readonly IUpdatePhotoFunctionHttpClient _updatePhotoFunctionHttpClient;

        public UpdatePhotoFunctionService(IUpdatePhotoFunctionHttpClient updatePhotoFunctionHttpClient)
        {
            _updatePhotoFunctionHttpClient = updatePhotoFunctionHttpClient;
        }

        public async Task<string> UpdateAsync(string previousName, MultimediaFile photo)
        {
            using var formData = new MultipartFormDataContent();

            AddPhotoContentIfNotNull(formData, photo);
            AddPreviousNameContentIfNotNull(formData, previousName);

            var httpResponse = await _updatePhotoFunctionHttpClient.PutAsync(UpdatePhotoEndpoint, formData);

            return await ResolveResponseAsync(httpResponse);
        }

        private void AddPhotoContentIfNotNull(MultipartFormDataContent formData, MultimediaFile photo)
        {
            if (photo == null)
            {
                return;
            }

            var photoContent = new StreamContent(photo.Content);
            photoContent.Headers.ContentType = new MediaTypeHeaderValue(ContentTypeNames.Image);
            formData.Add(photoContent, PhotoFormProperty, photo.GetFullName());
        }

        private void AddPreviousNameContentIfNotNull(MultipartFormDataContent formData, string previousName)
        {
            if (previousName == null)
            {
                return;
            }

            var previosPhotoNameContent = new StringContent(previousName);
            previosPhotoNameContent.Headers.ContentType = new MediaTypeHeaderValue(ContentTypeNames.Text);
            formData.Add(previosPhotoNameContent, PreviousNameFormProperty);
        }

        private async Task<string> ResolveResponseAsync(HttpResponseMessage httpResponse)
        {
            if (!httpResponse.IsSuccessStatusCode || httpResponse.StatusCode == HttpStatusCode.NoContent)
            {
                return null;
            }

            return await httpResponse.Content.ReadAsStringAsync();
        }
    }
}