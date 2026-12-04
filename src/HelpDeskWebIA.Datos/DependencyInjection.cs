using HelpDeskWebIA.Datos.Context;
using HelpDeskWebIA.Datos.Interceptors;
using HelpDeskWebIA.Datos.Repositories;
using HelpDeskWebIA.Datos.Seeders;
using HelpDeskWebIA.Negocio.Interfaces.Repositories;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDeskWebIA.Datos;

public static class DependencyInjection
{
    public static IServiceCollection AddDatos(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("No se configuró la cadena de conexión DefaultConnection.");
        }

        services.AddScoped<ContextoAuditoria>();
        services.AddScoped<IContextoAuditoria>(proveedor => proveedor.GetRequiredService<ContextoAuditoria>());
        services.AddScoped<AuditoriaInterceptor>();
        services.AddScoped<IPermisoInitializer, PermisoInitializer>();
        services.AddScoped<IPermisosEfectivosProvider, PermisosEfectivosProvider>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddDbContext<HelpDeskWebIADbContext>((proveedor, opciones) =>
            opciones.UseSqlServer(connectionString, sqlServer => sqlServer.UseCompatibilityLevel(160))
                .AddInterceptors(proveedor.GetRequiredService<AuditoriaInterceptor>()));
        return services;
    }
}
