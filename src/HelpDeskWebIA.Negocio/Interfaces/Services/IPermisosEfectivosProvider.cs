namespace HelpDeskWebIA.Negocio.Interfaces.Services;

public interface IPermisosEfectivosProvider
{
    Task<IReadOnlyCollection<string>> GetPermisosEfectivosAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);
}
