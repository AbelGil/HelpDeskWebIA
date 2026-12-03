using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskWebIA.Web.Security;

public sealed class AccountService(SignInManager<Usuario> signInManager) : IAccountService
{
    public async Task<bool> SignInAsync(
        string correo,
        string contrasena,
        bool recordarSesion,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Usuario? usuario = await signInManager.UserManager.FindByEmailAsync(correo);
        cancellationToken.ThrowIfCancellationRequested();
        if (usuario is null)
        {
            return false;
        }

        SignInResult resultado = await signInManager.PasswordSignInAsync(
            usuario,
            contrasena,
            recordarSesion,
            lockoutOnFailure: true);
        cancellationToken.ThrowIfCancellationRequested();
        return resultado.Succeeded;
    }

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await signInManager.SignOutAsync();
        cancellationToken.ThrowIfCancellationRequested();
    }

    public async Task<string?> GetNombreCompletoActualAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Usuario? usuario = await signInManager.UserManager.GetUserAsync(signInManager.Context.User);
        cancellationToken.ThrowIfCancellationRequested();
        return usuario?.NombreCompleto;
    }
}
