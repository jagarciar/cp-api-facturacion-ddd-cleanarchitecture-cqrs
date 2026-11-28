using CustomerManagement.Application.Handlers;
using CustomerManagement.Application.Mappings;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { },
            typeof(CustomerManagementProfile));
            services.AddScoped<QueryGetAllCustomersHandler>();
            services.AddScoped<QueryGetCustomerByIdHandler>();
            services.AddScoped<CommandCreateCustomerHandler>();
            services.AddScoped<CommandUpdateCustomerHandler>();
            services.AddScoped<CommandDeleteCustomerHandler>();
            return services;
        }
    }
}
