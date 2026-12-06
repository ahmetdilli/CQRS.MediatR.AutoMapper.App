using CQRS.MediatR.AutoMapper.Application.Features.Commands;
using CQRS.MediatR.AutoMapper.Application.Features.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.MediatR.AutoMapper.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public IMediator _mediator { get; }
        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllProducts()
        {
            var query = new ProductAllQuery();

            return Ok(await _mediator.Send(query));
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromBody] ProductCreateCommand request)
        {
            return Ok(await _mediator.Send(request));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var product = await _mediator.Send(new ProductByIdQuery { Id = id });

            return Ok(product);
        }
    }
}
