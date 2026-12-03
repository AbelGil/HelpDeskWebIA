using HelpDeskWebIA.Datos.Context;
using HelpDeskWebIA.Datos.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDeskWebIA.Datos;

public static class DependencyInjection
{
    public static IServiceCollection AddDatos(this IServiceCollection services)
    {
        services.AddScoped<ContextoAuditoria>();
        services.AddScoped<AuditoriaInterceptor>();
        services.AddDbContext<HelpDeskWebIADbContext>((proveedor, opciones) =>
            opciones.AddInterceptors(proveedor.GetRequiredService<AuditoriaInterceptor>()));
        return services;
    }
}
