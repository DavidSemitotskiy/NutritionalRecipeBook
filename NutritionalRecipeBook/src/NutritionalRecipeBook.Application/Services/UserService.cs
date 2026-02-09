using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using AutoMapper;
using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Extensions;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly IUserManager _userManager;
        private readonly IEmailSenderService _emailSenderService;
        private readonly IValidator<RegistrationDTO> _registrationDTOValidator;

        public UserService(
            IMapper mapper,
            IUserManager userManager,
            IEmailSenderService emailSenderService,
            IValidator<RegistrationDTO> registrationDTOValidator)
        {
            _mapper = mapper;
            _userManager = userManager;
            _emailSenderService = emailSenderService;
            _registrationDTOValidator = registrationDTOValidator;
        }

        public async Task<User> GetByLoginAsync(string login)
        {
            var user = await _userManager.FindByNameAsync(login) ??
                await _userManager.FindByEmailAsync(login);

            return user;
        }

        public async Task<IdentityResult> RegisterAsync(RegistrationDTO registrationDTO, string confirmEmailUrl)
        {
            var validationResult = _registrationDTOValidator.Validate(registrationDTO);

            if (!validationResult.IsValid)
            {
                return validationResult.ToFailedIdentityResult();
            }

            var user = _mapper.Map<User>(registrationDTO);
            user.RegistrationDate = DateTime.UtcNow;

            var result = await _userManager.CreateAsync(user, registrationDTO.Password);

            if (!result.Succeeded)
            {
                return result;
            }

            var confirmEmailLink = await GenerateEmailConfirmationLinkAsync(user, confirmEmailUrl);
            await _emailSenderService.SendConfirmationEmailAsync(user.Email, confirmEmailLink);

            return result;
        }

        public async Task<IdentityResult> ConfirmEmailAsync(string token, string login)
        {
            var user = await GetByLoginAsync(login);
            
            if (user == null)
            {
                var error = new IdentityError
                {
                    Code = "InvalidUser",
                    Description = "Invalid user."
                };

                return IdentityResult.Failed(error);
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);

            return result;
        }

        public async Task<UserDTO> GetInfoAsync(ClaimsPrincipal principal)
        {
            var user = await _userManager.GetUserAsync(principal);
            var userDTO = _mapper.Map<UserDTO>(user);

            return userDTO;
        }

        private async Task<string> GenerateEmailConfirmationLinkAsync(User user, string confirmEmailUrl)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var queryParameters = $"?token={token}&login={user.UserName}";
            var confirmEmailLink = $"{confirmEmailUrl}{queryParameters}";

            return confirmEmailLink;
        }
    }
}