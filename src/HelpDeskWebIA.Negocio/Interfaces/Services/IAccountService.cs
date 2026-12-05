namespace HelpDeskWebIA.Negocio.Interfaces.Services;

public interface IAccountService
{
    Task<AccountRegistrationResult> RegisterAsync(
        string nombreCompleto,
        string correo,
        string contrasena,
        CancellationToken cancellationToken = default);

    Task<AccountRegistrationResult> CreateAgentAsync(
        string nombreCompleto,
        string correo,
        string contrasena,
        CancellationToken cancellationToken = default);

    Task<bool> SignInAsync(
        string correo,
        string contrasena,
        bool recordarSesion,
        CancellationToken cancellationToken = default);

    Task SignOutAsync(CancellationToken cancellationToken = default);

    Task<string?> GetNombreCompletoActualAsync(CancellationToken cancellationToken = default);
}
