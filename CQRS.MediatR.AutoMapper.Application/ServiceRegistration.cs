using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CQRS.MediatR.AutoMapper.Application
{
    public static class ServiceRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddAutoMapper(config => config.AddMaps(assembly));

            services.AddMediatR(configuration =>
                configuration.RegisterServicesFromAssembly(assembly));
        }
    }
}
