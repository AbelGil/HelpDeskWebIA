namespace HelpDeskWebIA.Negocio.Interfaces.Services;

public interface IAccountService
{
    Task<bool> SignInAsync(
        string correo,
        string contrasena,
        bool recordarSesion,
        CancellationToken cancellationToken = default);

    Task SignOutAsync(CancellationToken cancellationToken = default);

    Task<string?> GetNombreCompletoActualAsync(CancellationToken cancellationToken = default);
}
