using CQRS.Infrastruc.Persistence.Repositories;
using CQRS.MediatR.AutoMapper.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CQRS.Infrastruc.Persistence
{
    public static class ServiceRegistration
    {
        public static void AddPersistenceInfrastructure(this IServiceCollection services)
        {
            services.AddDbContext<Context.ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase("CqrsMemoryDb");
            });

            services.AddScoped<IProductRepository, ProductRepository>();
        }
    }
}
