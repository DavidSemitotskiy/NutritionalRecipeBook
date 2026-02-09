using Microsoft.AspNetCore.Http;
using FluentValidation;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Constants;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Contracts;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Exceptions;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Interfaces;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Services
{
    public class UpdateRecipePhotoService : IUpdateRecipePhotoService
    {
        private const string UpdateRecipePhotoFailedMessage = "The recipe photo update failed.";

        private readonly IBlobStorageService _blobStorageService;
        private readonly IGuidService _guidService;
        private readonly IValidator<UpdateRecipePhotoContract> _updateRecipePhotoContractValidator;

        public UpdateRecipePhotoService(
            IBlobStorageService blobStorageService,
            IGuidService guidService,
            IValidator<UpdateRecipePhotoContract> updateRecipePhotoContractValidator)
        {
            _blobStorageService = blobStorageService;
            _guidService = guidService;
            _updateRecipePhotoContractValidator = updateRecipePhotoContractValidator;
        }

        public async Task<string> UpdateAsync(UpdateRecipePhotoContract updateRecipePhotoContract)
        {
            var validationResult = _updateRecipePhotoContractValidator.Validate(updateRecipePhotoContract);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            try
            {
                await DeleteAsync(updateRecipePhotoContract.PreviousPhotoName);

                return await UploadAsync(updateRecipePhotoContract.Photo);
            }
            catch (Exception)
            {
                throw new UpdateRecipePhotoException(UpdateRecipePhotoFailedMessage);
            }
        }

        private async Task DeleteAsync(string photoName)
        {
            if (photoName == null)
            {
                return;
            }

            await _blobStorageService.DeleteBlobIfExistsAsync(photoName);
        }

        private async Task<string> UploadAsync(IFormFile photo)
        {
            if (photo == null)
            {
                return null;
            }

            using var photoStream = photo.OpenReadStream();
            var photoName = GenerateRecipePhotoFileName(photo);

            await _blobStorageService.UploadAsync(photoName, photoStream, ContentTypeNames.Image);

            return photoName;
        }

        private string GenerateRecipePhotoFileName(IFormFile recipePhoto)
        {
            var fileName = Path.GetFileNameWithoutExtension(recipePhoto.FileName);
            var extension = Path.GetExtension(recipePhoto.FileName);

            return $"{fileName}_{_guidService.NewGuid()}{extension}";
        }
    }
}