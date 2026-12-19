using GreenLandApi.Domain.Interfaces.Repositories;
using GreenLandApi.Infrastructure.Context;
using GreenLandApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GreenLandApi.Infrastructure.Resilience;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLandApi.Infrastructure
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<GreenLandDbContext>(options => options.UseSqlServer(connectionString));

            services.AddSingleton<ResiliencePipeline>(DatabaseCircuitBreaker.Create());

            services.AddScoped<IContenedorRepository, ContenedorRepository>();


            return services;
        }
    }
}
