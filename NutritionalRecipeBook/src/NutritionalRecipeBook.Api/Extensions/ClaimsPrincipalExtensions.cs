using System.Security.Claims;

namespace NutritionalRecipeBook.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetId(this ClaimsPrincipal claimsPrincipal)
        {
            var nameIdentifierClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier);

            return nameIdentifierClaim.Value;
        }
    }
}