using AutoMapper;
using CQRS.MediatR.AutoMapper.Application.Interfaces.Repositories;
using CQRS.MediatR.AutoMapper.Domain.Models.Entities;
using MediatR;

namespace CQRS.MediatR.AutoMapper.Application.Features.Commands
{
    public class ProductCreateCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; }

        public class ProductCreateCommandHandler : IRequestHandler<ProductCreateCommand, Guid>
        {
            private readonly IProductRepository _repository;
            private readonly IMapper _mapper;

            public ProductCreateCommandHandler(IProductRepository repository, IMapper mapper)
            {
                this._repository = repository;
                this._mapper = mapper;
            }
            public async Task<Guid> Handle(ProductCreateCommand request, CancellationToken cancellationToken)
            {
                var product = _mapper.Map<Product>(request);

                return await _repository.AddResultAsync(product, cancellationToken);
            }
        }
    }
}