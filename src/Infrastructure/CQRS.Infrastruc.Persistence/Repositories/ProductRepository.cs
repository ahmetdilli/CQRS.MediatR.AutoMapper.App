using CQRS.Infrastruc.Persistence.Context;
using CQRS.MediatR.AutoMapper.Application.Interfaces.Repositories;
using CQRS.MediatR.AutoMapper.Domain.Models.Entities;

namespace CQRS.Infrastruc.Persistence.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
