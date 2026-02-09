using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IUserService
    {
        public Task<User> GetByLoginAsync(string login);

        public Task<IdentityResult> RegisterAsync(RegistrationDTO registrationDTO, string confirmEmailUrl);

        public Task<IdentityResult> ConfirmEmailAsync(string token, string login);

        public Task<UserDTO> GetInfoAsync(ClaimsPrincipal principal);
    }
}