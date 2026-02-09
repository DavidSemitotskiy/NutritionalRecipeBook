namespace NutritionalRecipeBook.IdentityServer.Utils
{
    public class ClientOptions
    {
        public string[] PostLogoutRedirectUris { get; set; }

        public string[] RedirectUris { get; set; }

        public string[] AllowedCorsOrigins { get; set; }
    }
}