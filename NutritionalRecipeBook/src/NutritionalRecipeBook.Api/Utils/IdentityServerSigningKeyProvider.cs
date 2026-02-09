using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace NutritionalRecipeBook.Api.Utils
{
    public static class IdentityServerSigningKeyProvider
    {
        public static SecurityKey Get(string modulus, string exponent)
        {
            var rsaParameters = new RSAParameters
            {
                Modulus = Base64UrlEncoder.DecodeBytes(modulus),
                Exponent = Base64UrlEncoder.DecodeBytes(exponent)
            };

            return new RsaSecurityKey(rsaParameters);
        }
    }
}