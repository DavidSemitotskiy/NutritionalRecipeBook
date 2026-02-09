using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Messaging.Interfaces;
using Test.Messages;
using Test.Models;

namespace Test.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Produces(MediaTypeNames.Application.Json)]
    public class OrderController : ControllerBase
    {
        private readonly IMessageProducer<OrderCreatedMessage> _messageProducer;

        public OrderController(IMessageProducer<OrderCreatedMessage> messageProducer)
        {
            _messageProducer = messageProducer;
        }

        [Route("create")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderModel createOrderModel)
        {
            await _messageProducer.ProduceAsync(new OrderCreatedMessage
            {
                CreatedAt = DateTime.UtcNow,
                CustomerName = createOrderModel.CustomerName,
                ProductName = createOrderModel.ProductName,
                Quantity = createOrderModel.Quantity
            });

            return Ok(createOrderModel);
        }
    }
}