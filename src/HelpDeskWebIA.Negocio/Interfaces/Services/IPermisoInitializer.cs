namespace HelpDeskWebIA.Negocio.Interfaces.Services;

public interface IPermisoInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
