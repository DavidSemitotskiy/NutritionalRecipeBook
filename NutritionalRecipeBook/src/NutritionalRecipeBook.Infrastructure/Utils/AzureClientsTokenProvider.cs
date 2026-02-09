using Azure.Core;
using Azure.Identity;

namespace NutritionalRecipeBook.Infrastructure.Utils
{
    public static class AzureClientsTokenProvider
    {
        public static TokenCredential Get()
        {
            return new ChainedTokenCredential(new VisualStudioCredential());
        }
    }
}