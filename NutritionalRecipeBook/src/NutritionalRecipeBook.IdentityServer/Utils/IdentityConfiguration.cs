using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using NutritionalRecipeBook.IdentityServer.Constants;

namespace NutritionalRecipeBook.IdentityServer.Utils
{
    public static class IdentityConfiguration
    {
        public static IEnumerable<IdentityResource> GetIdentityResources()
        {
            return new IdentityResource[]
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResources.Email()
            };
        }

        public static IEnumerable<ApiScope> GetApiScopes()
        {
            return new ApiScope[]
            {
                new ApiScope(ApiScopes.RecipeBookApi)
            };
        }

        public static IEnumerable<Client> GetClients(IConfiguration config)
        {
            var reactClientOptions = config.GetRequiredSection(SectionNames.ReactClientOptions).Get<ClientOptions>();

            return new Client[]
            {
                new Client
                {
                    ClientId = Clients.ReactClientId,
                    ClientName = Clients.ReactClientName,
                    RequireConsent = true,
                    RequireClientSecret = false,
                    AllowedGrantTypes = GrantTypes.Code,
                    RequirePkce = true,
                    PostLogoutRedirectUris = reactClientOptions.PostLogoutRedirectUris,
                    RedirectUris = reactClientOptions.RedirectUris,
                    AllowedCorsOrigins = reactClientOptions.AllowedCorsOrigins,
                    AllowedScopes = new[]
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        IdentityServerConstants.StandardScopes.Email,
                        ApiScopes.RecipeBookApi
                    }
                }
            };
        }
    }
}