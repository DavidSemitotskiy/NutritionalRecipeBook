using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    [Collection(MapperConfigurationCollection.Name)]
    public class RegistrationDTOMappingProfileTests
    {
        private readonly IFixture _fixture;
        private readonly Mapper _systemUnderTest;

        public RegistrationDTOMappingProfileTests(MapperConfigurationFixture mapperConfigurationFixture)
        {
            _fixture = new Fixture();
            _systemUnderTest = new Mapper(mapperConfigurationFixture.Configuration);
        }

        [Fact]
        public void Map_ShouldReturnExpectedUser_WhenRegistrationDTOPassed()
        {
            // Arrange
            var registrationDTO = _fixture.Create<RegistrationDTO>();

            // Act
            var actualResult = _systemUnderTest.Map<User>(registrationDTO);

            // Assert
            actualResult.Should().BeEquivalentTo(registrationDTO, options => options.ExcludingMissingMembers());
        }
    }
}