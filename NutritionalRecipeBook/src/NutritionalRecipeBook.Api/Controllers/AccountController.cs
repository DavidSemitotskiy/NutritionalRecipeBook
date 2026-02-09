using System.Net.Mime;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class AccountController : ControllerBase
    {
        private const string InvalidLoginOrPasswordMessage = "Invalid login or password.";
        private const string SuccessfulRegistrationMessage = "The user was successfully registered.";
        private const string EmailConfirmationFailedMessage = "Invalid token or user login.";
        private const string SuccessfulEmailConfirmationMessage = "Thank you for confirming your email.";

        private readonly SignInManager<User> _signInManager;
        private readonly IUserService _userService;

        public AccountController(SignInManager<User> signInManager, IUserService userService)
        {
            _signInManager = signInManager;
            _userService = userService;

            _signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;
        }

        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            var user = await _userService.GetByLoginAsync(loginDTO.Login);

            if (user == null)
            {
                return Problem(InvalidLoginOrPasswordMessage, statusCode: StatusCodes.Status401Unauthorized);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                loginDTO.Password,
                isPersistent: false,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return Problem(InvalidLoginOrPasswordMessage, statusCode: StatusCodes.Status401Unauthorized);
            }

            return Empty;
        }

        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegistrationDTO registrationDTO)
        {
            var confirmEmailUrl = Url.ActionLink(nameof(ConfirmEmail));

            var result = await _userService.RegisterAsync(registrationDTO, confirmEmailUrl);

            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(SuccessfulRegistrationMessage);
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string token, [FromQuery] string login)
        {
            var result = await _userService.ConfirmEmailAsync(token, login);

            if (!result.Succeeded)
            {
                return Problem(EmailConfirmationFailedMessage, statusCode: StatusCodes.Status401Unauthorized);
            }

            return Ok(SuccessfulEmailConfirmationMessage);
        }
    }
}