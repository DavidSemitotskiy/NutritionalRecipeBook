using Microsoft.EntityFrameworkCore;
using AutoMapper;
using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Exceptions;

namespace NutritionalRecipeBook.Application.Services
{
    public class RatingService : IRatingService
    {
        private const string RatingAlreadyExistsMessage = "The rating creation failed because it already exists.";

        private readonly IRatingRepository _ratingRepository;
        private readonly IUnitOfWorkService _unitOfWorkService;
        private readonly IValidator<RatingDTO> _ratingDTOValidator;
        private readonly IMapper _mapper;

        public RatingService(
            IRatingRepository ratingRepository,
            IUnitOfWorkService unitOfWorkService,
            IValidator<RatingDTO> ratingDTOValidator,
            IMapper mapper)
        {
            _ratingRepository = ratingRepository;
            _unitOfWorkService = unitOfWorkService;
            _ratingDTOValidator = ratingDTOValidator;
            _mapper = mapper;
        }

        public async Task<Rating> AddAsync(string userId, int recipeId, RatingDTO ratingDTO)
        {
            ValidateRatingDTO(ratingDTO);

            var ratingToCreate = _mapper.Map<Rating>(ratingDTO);
            ratingToCreate.UserId = userId;
            ratingToCreate.RecipeId = recipeId;

            try
            {
                var createdRating = _ratingRepository.Add(ratingToCreate);
                await _unitOfWorkService.SaveChangesAsync();

                return createdRating;
            }
            catch (RatingAlreadyExistsException)
            {
                throw new ValidationException(RatingAlreadyExistsMessage);
            }
            catch (DbUpdateException)
            {
                return null;
            }
        }

        public async Task<Rating> UpdateAsync(string userId, int recipeId, RatingDTO ratingDTO)
        {
            ValidateRatingDTO(ratingDTO);

            var rating = _ratingRepository.Find(userId, recipeId);

            if (rating == null)
            {
                return null;
            }

            rating.Score = ratingDTO.Score;

            var updatedRating = _ratingRepository.Update(rating);
            await _unitOfWorkService.SaveChangesAsync();

            return updatedRating;
        }

        private void ValidateRatingDTO(RatingDTO ratingDTO)
        {
            var validationResult = _ratingDTOValidator.Validate(ratingDTO);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
        }
    }
}