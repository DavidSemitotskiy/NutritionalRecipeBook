using Microsoft.EntityFrameworkCore;
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class CommentServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<ICommentRepository> _commentRepositoryMock;
        private readonly Mock<IUnitOfWorkService> _unitOfWorkServiceMock;
        private readonly Mock<IValidator<CommentDTO>> _commentDTOValidatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CommentService _systemUnderTest;

        public CommentServiceTests()
        {
            _fixture = new Fixture();
            _commentRepositoryMock = new Mock<ICommentRepository>();
            _unitOfWorkServiceMock = new Mock<IUnitOfWorkService>();
            _commentDTOValidatorMock = new Mock<IValidator<CommentDTO>>();
            _mapperMock = new Mock<IMapper>();

            _systemUnderTest = new CommentService(
                _commentRepositoryMock.Object,
                _unitOfWorkServiceMock.Object,
                _commentDTOValidatorMock.Object,
                _mapperMock.Object);
        }

        [Fact]
        public async Task AddAsync_ShouldThrowValidationException_WhenInvalidCommentDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var commentDTO = _fixture.Create<CommentDTO>();
            var validationResult = _fixture.Create<ValidationResult>();

            _commentDTOValidatorMock.Setup(commentDTOValidator => commentDTOValidator.Validate(commentDTO)).Returns(validationResult);

            // Act
            var actual = () => _systemUnderTest.AddAsync(userId, recipeId, commentDTO);

            // Assert
            var exception = await actual.Should().ThrowExactlyAsync<ValidationException>();
            exception.Which.Errors.Should().BeSameAs(validationResult.Errors);
        }

        [Fact]
        public async Task AddAsync_ShouldReturnNull_WhenDbUpdateExceptionThrown()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var commentDTO = _fixture.Create<CommentDTO>();
            var validationResult = new ValidationResult();
            var comment = _fixture.Create<Comment>();
            var exception = _fixture.Create<DbUpdateException>();

            _commentDTOValidatorMock.Setup(commentDTOValidator => commentDTOValidator.Validate(commentDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<Comment>(commentDTO)).Returns(comment);
            _unitOfWorkServiceMock.Setup(unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(exception);

            // Act
            var actualResult = await _systemUnderTest.AddAsync(userId, recipeId, commentDTO);

            // Assert
            actualResult.Should().BeNull();
        }

        [Fact]
        public async Task AddAsync_ShouldAddExpectedComment_WhenValidCommentDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var commentDTO = _fixture.Create<CommentDTO>();
            var validationResult = new ValidationResult();
            var comment = _fixture.Create<Comment>();

            _commentDTOValidatorMock.Setup(commentDTOValidator => commentDTOValidator.Validate(commentDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<Comment>(commentDTO)).Returns(comment);
            _commentRepositoryMock.Setup(commentRepository => commentRepository.Add(comment)).Returns(comment);


            // Act
            var actualResult = await _systemUnderTest.AddAsync(userId, recipeId, commentDTO);

            // Assert
            actualResult.Should().NotBeNull();
            actualResult.UserId.Should().Be(userId);
            actualResult.RecipeId.Should().Be(recipeId);

            _commentRepositoryMock.Verify(commentRepository => commentRepository.Add(comment), Times.Once);
            _unitOfWorkServiceMock.Verify(unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}