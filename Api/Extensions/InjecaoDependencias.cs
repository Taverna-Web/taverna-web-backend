using Api.Security;
using Application.Interfaces;
using Application.Interfaces.Common;
using Application.Service;
using Domain.Interfaces.Repository;
using Persistence.Repository;

namespace Api.Extensions;

public static class InjecaoDependencias
{
    public static IServiceCollection AddInjecaoDependencias(this IServiceCollection services)
    {
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        services.AddScoped<ILoginService, LoginService>();
        services.AddScoped<ICadastroService, CadastroService>();

        services.AddHttpContextAccessor();
        services.AddScoped<IAspNetUser, AspNetUser>();

        return services;
    }
}
