using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using NutritionalRecipeBook.Infrastructure.Constants;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Utils;

namespace NutritionalRecipeBook.Infrastructure.Wrappers
{
    public class NutritionixHttpClientWrapper : HttpClient, INutritionixHttpClient
    {
        private const string RequiredOptionMessage = "The '{0}:{1}' setting should be configured.";
        private const string AppIdHeader = "x-app-id";
        private const string AppKeyHeader = "x-app-key";

        private readonly NutritionixApiOptions _nutritionixApiOptions;

        public NutritionixHttpClientWrapper(IOptions<NutritionixApiOptions> options)
        {
            ValidateOptions(options);
            _nutritionixApiOptions = options.Value;
            ConfigureHttpClient();
        }

        public async Task<HttpResponseMessage> PostAsJsonAsync<TValue>(string requestUri, TValue value) where TValue : class
        {
            return await HttpClientJsonExtensions.PostAsJsonAsync(this, requestUri, value);
        }

        private void ValidateOptions(IOptions<NutritionixApiOptions> options)
        {
            ArgumentNullException.ThrowIfNull(
                options.Value.AppId,
                string.Format(RequiredOptionMessage, SectionNames.NutritionixApiOptions, nameof(options.Value.AppId)));

            ArgumentNullException.ThrowIfNull(
                options.Value.AppKey,
                string.Format(RequiredOptionMessage, SectionNames.NutritionixApiOptions, nameof(options.Value.AppKey)));
        }

        private void ConfigureHttpClient()
        {
            BaseAddress = new Uri(_nutritionixApiOptions.HostDomain);
            DefaultRequestHeaders.Add(AppIdHeader, _nutritionixApiOptions.AppId);
            DefaultRequestHeaders.Add(AppKeyHeader, _nutritionixApiOptions.AppKey);
        }
    }
}