using Microsoft.Extensions.Options;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Interfaces;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Utils;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Wrappers
{
    public class BlobStorageServiceWrapper : IBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageServiceWrapper(BlobServiceClient blobServiceClient, IOptions<StorageOptions> options)
        {
            _containerClient = blobServiceClient.GetBlobContainerClient(options.Value.Container);
        }

        public async Task UploadAsync(string name, Stream content, string contentType)
        {
            var blobClient = _containerClient.GetBlobClient(name);

            await blobClient.UploadAsync(content, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = contentType
                }
            });
        }

        public async Task DeleteBlobIfExistsAsync(string name)
        {
            await _containerClient.DeleteBlobIfExistsAsync(name);
        }
    }
}