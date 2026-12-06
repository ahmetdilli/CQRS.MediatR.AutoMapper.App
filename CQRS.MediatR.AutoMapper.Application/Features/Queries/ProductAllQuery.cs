using CQRS.MediatR.AutoMapper.Application.Interfaces.Repositories;
using CQRS.MediatR.AutoMapper.Domain.Models.Entities;
using MediatR;

namespace CQRS.MediatR.AutoMapper.Application.Features.Queries
{
    public class ProductAllQuery : IRequest<List<Product>>
    {
        public class ProductAllQueryHandler : IRequestHandler<ProductAllQuery, List<Product>>
        {
            public IProductRepository _repository { get; }
            public ProductAllQueryHandler(IProductRepository repository)
            {
                _repository = repository;
            }

            public async Task<List<Product>> Handle(ProductAllQuery request, CancellationToken cancellationToken)
            {
                var result = await _repository.GetAllAsync(cancellationToken: cancellationToken);

                return result;
            }
        }
    }
}
