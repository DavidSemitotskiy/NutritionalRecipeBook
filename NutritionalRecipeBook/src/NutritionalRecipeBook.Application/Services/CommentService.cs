using Microsoft.EntityFrameworkCore;
using AutoMapper;
using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IUnitOfWorkService _unitOfWorkService;
        private readonly IValidator<CommentDTO> _commentDTOValidator;
        private readonly IMapper _mapper;

        public CommentService(
            ICommentRepository commentRepository,
            IUnitOfWorkService unitOfWorkService,
            IValidator<CommentDTO> commentDTOValidator,
            IMapper mapper)
        {
            _commentRepository = commentRepository;
            _unitOfWorkService = unitOfWorkService;
            _commentDTOValidator = commentDTOValidator;
            _mapper = mapper;
        }

        public async Task<Comment> AddAsync(int userId, int recipeId, CommentDTO commentDTO)
        {
            var validationResult = _commentDTOValidator.Validate(commentDTO);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var commentToAdd = _mapper.Map<Comment>(commentDTO);
            commentToAdd.UserId = userId;
            commentToAdd.RecipeId = recipeId;

            var addedComment = _commentRepository.Add(commentToAdd);
            
            try
            {
                await _unitOfWorkService.SaveChangesAsync();
            }
            catch (DbUpdateException exception)
            {
                return null;
            }

            return addedComment;
        }
    }
}