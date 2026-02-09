using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    [Collection(MapperConfigurationCollection.Name)]
    public class UserDTOMappingProfileTests
    {
        private readonly IFixture _fixture;
        private readonly Mapper _systemUnderTest;

        public UserDTOMappingProfileTests(MapperConfigurationFixture mapperConfigurationFixture)
        {
            _fixture = new Fixture();
            _systemUnderTest = new Mapper(mapperConfigurationFixture.Configuration);
        }

        [Fact]
        public void Map_ShouldReturnExpectedUserDTO_WhenUserPassed()
        {
            // Arrange
            var user = _fixture.Create<User>();

            // Act
            var actualResult = _systemUnderTest.Map<UserDTO>(user);

            // Assert
            actualResult.Should().BeEquivalentTo(user, options => options.ExcludingMissingMembers());
        }
    }
}