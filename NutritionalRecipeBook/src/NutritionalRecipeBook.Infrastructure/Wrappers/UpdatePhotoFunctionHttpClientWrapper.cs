using Microsoft.Extensions.Options;
using NutritionalRecipeBook.Infrastructure.Constants;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Utils;

namespace NutritionalRecipeBook.Infrastructure.Wrappers
{
    public class UpdatePhotoFunctionHttpClientWrapper : HttpClient, IUpdatePhotoFunctionHttpClient
    {
        private const string RequiredOptionMessage = "The '{0}:{1}' setting should be configured.";
        private const string FunctionsKeyHeader = "x-functions-key";

        private readonly UpdatePhotoFunctionOptions _updatePhotoFunctionOptions;

        public UpdatePhotoFunctionHttpClientWrapper(IOptions<UpdatePhotoFunctionOptions> options)
        {
            ValidateOptions(options);
            _updatePhotoFunctionOptions = options.Value;
            ConfigureHttpClient();
        }

        public async Task<HttpResponseMessage> PutAsync(string requestUri, MultipartFormDataContent multipartFormDataContent)
        {
            return await base.PutAsync(requestUri, multipartFormDataContent);
        }

        private void ValidateOptions(IOptions<UpdatePhotoFunctionOptions> options)
        {
            ArgumentNullException.ThrowIfNull(
                options.Value.FunctionsKey,
                string.Format(RequiredOptionMessage, SectionNames.UpdatePhotoFunctionOptions, nameof(options.Value.FunctionsKey)));
        }

        private void ConfigureHttpClient()
        {
            BaseAddress = new Uri(_updatePhotoFunctionOptions.Uri);
            DefaultRequestHeaders.Add(FunctionsKeyHeader, _updatePhotoFunctionOptions.FunctionsKey);
        }
    }
}