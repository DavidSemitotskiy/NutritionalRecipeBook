using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    [Collection(MapperConfigurationCollection.Name)]
    public class CommentDTOMappingProfileTests
    {
        private readonly IFixture _fixture;
        private readonly Mapper _systemUnderTest;

        public CommentDTOMappingProfileTests(MapperConfigurationFixture mapperConfigurationFixture)
        {
            _fixture = new Fixture();
            _systemUnderTest = new Mapper(mapperConfigurationFixture.Configuration);
        }

        [Fact]
        public void Map_ShouldReturnExpectedComment_WhenCommentDTOPassed()
        {
            // Arrange
            var commentDTO = _fixture.Create<CommentDTO>();

            // Act
            var actualResult = _systemUnderTest.Map<Comment>(commentDTO);

            // Assert
            actualResult.Should().BeEquivalentTo(commentDTO, options => options.ExcludingMissingMembers());
        }
    }
}