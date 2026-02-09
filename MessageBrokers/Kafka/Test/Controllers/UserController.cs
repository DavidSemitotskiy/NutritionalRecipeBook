using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Messaging.Interfaces;
using Test.Messages;
using Test.Models;

namespace Test.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Produces(MediaTypeNames.Application.Json)]
    public class UserController : ControllerBase
    {
        private readonly IMessageProducer<UserCreatedMessage> _messageProducer;

        public UserController(IMessageProducer<UserCreatedMessage> messageProducer)
        {
            _messageProducer = messageProducer;
        }

        [Route("create")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateTest([FromBody] CreateUserModel createUserModel)
        {
            await _messageProducer.ProduceAsync(new UserCreatedMessage
            {
                FirstName = createUserModel.FirstName,
                LastName = createUserModel.LastName
            });

            return Ok(createUserModel);
        }
    }
}