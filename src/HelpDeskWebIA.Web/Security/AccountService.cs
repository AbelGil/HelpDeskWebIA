using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskWebIA.Web.Security;

public sealed class AccountService(
    SignInManager<Usuario> signInManager,
    IContextoAuditoria contextoAuditoria,
    IUsuarioActual usuarioActual) : IAccountService
{
    private const string RolSolicitante = "Solicitante";
    private const string RolAdministrador = "Administrador";
    private const string RolAgente = "Agente";
    private const int MaximoNombreCompleto = 200;

    public async Task<AccountRegistrationResult> RegisterAsync(
        string nombreCompleto,
        string correo,
        string contrasena,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string correoNormalizado = correo.Trim();
        Usuario usuario = new()
        {
            UrlId = Ulid.NewUlid(),
            UserName = correoNormalizado,
            Email = correoNormalizado,
            EmailConfirmed = true,
            NombreCompleto = nombreCompleto.Trim()
        };

        AccountRegistrationResult resultado;
        using (contextoAuditoria.BeginRegistroPublico())
        {
            resultado = await CreateUserAndAssignRoleAsync(
                usuario,
                contrasena,
                RolSolicitante,
                cancellationToken);
        }

        if (!resultado.EsExito)
        {
            return resultado;
        }

        cancellationToken.ThrowIfCancellationRequested();
        await signInManager.SignInAsync(usuario, isPersistent: false);
        if (cancellationToken.IsCancellationRequested)
        {
            await signInManager.SignOutAsync();
            using (contextoAuditoria.BeginRegistroPublico())
            {
                await DeleteUserAsync(usuario);
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        return resultado;
    }

    public async Task<AccountRegistrationResult> CreateAgentAsync(
        string nombreCompleto,
        string correo,
        string contrasena,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!usuarioActual.TieneRol(RolAdministrador))
        {
            return new AccountRegistrationResult(false, ["No tienes permiso para crear cuentas de agente."]);
        }

        if (string.IsNullOrWhiteSpace(nombreCompleto) || nombreCompleto.Trim().Length > MaximoNombreCompleto)
        {
            return new AccountRegistrationResult(false, ["El nombre es obligatorio y no puede superar los 200 caracteres."]);
        }

        Usuario usuario = CreateUsuario(nombreCompleto, correo);
        return await CreateUserAndAssignRoleAsync(usuario, contrasena, RolAgente, cancellationToken);
    }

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

    private async Task<AccountRegistrationResult> CreateUserAndAssignRoleAsync(
        Usuario usuario,
        string contrasena,
        string rol,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IdentityResult resultadoCrear = await signInManager.UserManager.CreateAsync(usuario, contrasena);
        if (!resultadoCrear.Succeeded)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return CrearResultadoFallido(resultadoCrear);
        }

        await ThrowIfCancelledAndDeleteUserAsync(usuario, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        IdentityResult resultadoRol = await signInManager.UserManager.AddToRoleAsync(usuario, rol);
        await ThrowIfCancelledAndDeleteUserAsync(usuario, cancellationToken);
        if (!resultadoRol.Succeeded)
        {
            await DeleteUserAsync(usuario);
            return CrearResultadoFallido(resultadoRol);
        }

        return new AccountRegistrationResult(true, Array.Empty<string>());
    }

    private static Usuario CreateUsuario(string nombreCompleto, string correo)
    {
        string correoNormalizado = correo.Trim();
        return new Usuario
        {
            UrlId = Ulid.NewUlid(),
            UserName = correoNormalizado,
            Email = correoNormalizado,
            EmailConfirmed = true,
            NombreCompleto = nombreCompleto.Trim()
        };
    }

    private async Task ThrowIfCancelledAndDeleteUserAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            await DeleteUserAsync(usuario);
            cancellationToken.ThrowIfCancellationRequested();
        }
    }

    private async Task DeleteUserAsync(Usuario usuario)
    {
        IdentityResult resultado = await signInManager.UserManager.DeleteAsync(usuario);
        if (!resultado.Succeeded)
        {
            throw new InvalidOperationException(
                "No se pudo limpiar la cuenta incompleta durante el registro público.");
        }
    }

    private static AccountRegistrationResult CrearResultadoFallido(IdentityResult resultado)
    {
        string[] errores = resultado.Errors
            .Select(error => GetMensajeError(error.Code))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        if (errores.Length == 0)
        {
            errores = ["No se pudo crear la cuenta. Revisa los datos e inténtalo de nuevo."];
        }

        return new AccountRegistrationResult(false, errores);
    }

    private static string GetMensajeError(string codigo)
    {
        return codigo switch
        {
            "DuplicateEmail" or "DuplicateUserName" => "El correo electrónico ya está registrado.",
            "InvalidEmail" => "Escribe un correo electrónico válido.",
            "PasswordTooShort" or "PasswordRequiresNonAlphanumeric" or "PasswordRequiresDigit"
                or "PasswordRequiresLower" or "PasswordRequiresUpper" or "PasswordRequiresUniqueChars"
                => "La contraseña no cumple los requisitos predeterminados de seguridad.",
            _ => "No se pudo crear la cuenta. Revisa los datos e inténtalo de nuevo."
        };
    }
}
