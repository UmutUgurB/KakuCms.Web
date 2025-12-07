using KakuCms.Application.Abstractions.Security;
using KakuCms.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;

namespace KakuCms.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {


            services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();

            return services;
        }
    }
}
