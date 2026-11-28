using CustomerManagement.Application.Interfaces;
using CustomerManagement.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerManagement.Infraestructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraestructure(this IServiceCollection services)
        {
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddDbContext<CustomerDbContext>(options => options.UseSqlServer("DbConnectionString"));
            return services;
        }
    }
}
