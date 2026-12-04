using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Negocio.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDeskWebIA.Negocio;

public static class DependencyInjection
{
    public static IServiceCollection AddNegocio(this IServiceCollection services)
    {
        services.AddScoped<ITicketService, TicketService>();
        return services;
    }
}
