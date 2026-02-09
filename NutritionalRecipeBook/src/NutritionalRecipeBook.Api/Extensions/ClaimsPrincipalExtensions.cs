using System.Security.Claims;

namespace NutritionalRecipeBook.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetId(this ClaimsPrincipal claimsPrincipal)
        {
            var nameIdentifierClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier);
            var userId = int.Parse(nameIdentifierClaim.Value);

            return userId;
        }
    }
}