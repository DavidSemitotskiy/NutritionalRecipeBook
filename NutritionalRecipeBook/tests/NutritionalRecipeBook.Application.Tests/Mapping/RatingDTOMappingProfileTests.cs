using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    [Collection(MapperConfigurationCollection.Name)]
    public class RatingDTOMappingProfileTests
    {
        private readonly IFixture _fixture;
        private readonly Mapper _systemUnderTest;

        public RatingDTOMappingProfileTests(MapperConfigurationFixture mapperConfigurationFixture)
        {
            _fixture = new Fixture();
            _systemUnderTest = new Mapper(mapperConfigurationFixture.Configuration);
        }

        [Fact]
        public void Map_ShouldReturnExpectedRating_WhenRatingDTOPassed()
        {
            // Arrange
            var ratingDTO = _fixture.Create<RatingDTO>();

            // Act
            var actualResult = _systemUnderTest.Map<Rating>(ratingDTO);

            // Assert
            actualResult.Should().BeEquivalentTo(ratingDTO, options => options.ExcludingMissingMembers());
        }
    }
}