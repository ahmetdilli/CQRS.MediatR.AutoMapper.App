using AutoMapper;
using CQRS.MediatR.AutoMapper.Application.Dtos;
using CQRS.MediatR.AutoMapper.Application.Features.Commands;
using CQRS.MediatR.AutoMapper.Domain.Models.Entities;

namespace CQRS.MediatR.AutoMapper.Application.Mappings
{
    public sealed class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Product, ProductCreateCommand>().ReverseMap();
        }
    }
}
