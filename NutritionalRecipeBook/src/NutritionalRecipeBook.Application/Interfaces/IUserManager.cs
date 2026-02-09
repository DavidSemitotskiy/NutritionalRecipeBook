using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IUserManager
    {
        public Task<User> FindByNameAsync(string userName);

        public Task<User> FindByEmailAsync(string email);

        public Task<IdentityResult> CreateAsync(User user, string password);

        public Task<IdentityResult> ConfirmEmailAsync(User user, string token);

        public Task<string> GenerateEmailConfirmationTokenAsync(User user);

        public Task<User> GetUserAsync(ClaimsPrincipal principal);
    }
}