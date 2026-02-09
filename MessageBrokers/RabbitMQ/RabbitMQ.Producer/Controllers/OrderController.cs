using System.Net.Mime;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Producer.Models;
using RabbitMQ.Shared.Messages;

namespace RabbitMQ.Producer.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Produces(MediaTypeNames.Application.Json)]
    public class OrderController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public OrderController(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        [Route("create")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult CreateOrder([FromBody] CreateOrderModel createOrderModel)
        {
            _publishEndpoint.Publish<OrderCreated>(new
            {
                CreatedAt = DateTime.UtcNow,
                createOrderModel.CustomerName,
                createOrderModel.ProductName,
                createOrderModel.Quantity
            });

            return Ok(createOrderModel);
        }
    }
}