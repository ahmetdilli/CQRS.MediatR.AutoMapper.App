using CQRS.MediatR.AutoMapper.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Infrastruc.Persistence.Context
{
    public sealed class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<Product> Products { get; set; } = null!;
    }
}
