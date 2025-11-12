using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EnterpriseUserManagement.ApiService
{
    public static class Dependencies
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register FluentValidation
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssembly(typeof(Application.Validators.UserCreateDtoValidator).Assembly);

            return services;
        }
    }
}
