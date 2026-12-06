using AutoMapper;
using CQRS.MediatR.AutoMapper.Application.Dtos;
using CQRS.MediatR.AutoMapper.Application.Interfaces.Repositories;
using MediatR;

namespace CQRS.MediatR.AutoMapper.Application.Features.Queries
{
    public class ProductByIdQuery : IRequest<ProductDto>
    {
        public Guid Id { get; set; }
        public class ProductByIdQueryHandler : IRequestHandler<ProductByIdQuery, ProductDto>
        {
            public IProductRepository _repository { get; }
            public IMapper _mapper { get; }

            public ProductByIdQueryHandler(IProductRepository repository, IMapper mapper)
            {
                _repository = repository;
                _mapper = mapper;
            }

            public async Task<ProductDto> Handle(ProductByIdQuery request, CancellationToken cancellationToken)
            {
                var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

                var mapperProductResult = _mapper.Map<ProductDto>(product);

                return mapperProductResult;
            }
        }
    }
}
