using System.ComponentModel.DataAnnotations;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace HelpDeskWebIA.Web.Security;

public sealed class IdentityInitializer(
    UserManager<Usuario> userManager,
    RoleManager<Rol> roleManager,
    IContextoAuditoria contextoAuditoria,
    IConfiguration configuration)
{
    private const string RolSolicitante = "Solicitante";
    private const string RolAgente = "Agente";
    private const string RolAdministrador = "Administrador";
    private const string RutaConfiguracion = "HelpDeskWebIA:AdministradorInicial";
    private const string VariableNombreCompleto = "HelpDeskWebIA__AdministradorInicial__NombreCompleto";
    private const string VariableCorreo = "HelpDeskWebIA__AdministradorInicial__Correo";
    private const string VariableContrasena = "HelpDeskWebIA__AdministradorInicial__Contrasena";

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        using IDisposable alcance = contextoAuditoria.BeginEscriturasDeArranque();
        await EnsureRoleAsync(RolSolicitante, cancellationToken);
        await EnsureRoleAsync(RolAgente, cancellationToken);
        await EnsureRoleAsync(RolAdministrador, cancellationToken);

        IList<Usuario> administradores = await userManager.GetUsersInRoleAsync(RolAdministrador);
        ConfiguracionAdministrador? configuracion = GetConfiguracionAdministrador();
        if (configuracion is null)
        {
            if (administradores.Count > 0)
            {
                return;
            }

            throw CrearErrorConfiguracionFaltante();
        }

        Usuario? usuarioExistente = await userManager.FindByEmailAsync(configuracion.Correo);
        if (usuarioExistente is not null)
        {
            await ValidateAdministradorExistenteAsync(usuarioExistente, cancellationToken);
            return;
        }

        if (administradores.Count > 0)
        {
            return;
        }

        await CreateAdministradorAsync(configuracion, cancellationToken);
    }

    private async Task EnsureRoleAsync(string nombre, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (await roleManager.RoleExistsAsync(nombre))
        {
            return;
        }

        Rol rol = new() { Name = nombre, UrlId = Ulid.NewUlid() };
        IdentityResult resultado = await roleManager.CreateAsync(rol);
        EnsureIdentitySucceeded(resultado, "crear un rol inicial");
    }

    private ConfiguracionAdministrador? GetConfiguracionAdministrador()
    {
        string? nombreCompleto = configuration[$"{RutaConfiguracion}:NombreCompleto"];
        string? correo = configuration[$"{RutaConfiguracion}:Correo"];
        string? contrasena = configuration[$"{RutaConfiguracion}:Contrasena"];
        if (string.IsNullOrWhiteSpace(nombreCompleto)
            && string.IsNullOrWhiteSpace(correo)
            && string.IsNullOrWhiteSpace(contrasena))
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(nombreCompleto)
            || string.IsNullOrWhiteSpace(correo)
            || string.IsNullOrWhiteSpace(contrasena))
        {
            throw CrearErrorConfiguracionFaltante();
        }

        if (!new EmailAddressAttribute().IsValid(correo))
        {
            throw new InvalidOperationException($"El valor de {VariableCorreo} no tiene un formato de correo válido.");
        }

        return new ConfiguracionAdministrador(nombreCompleto, correo, contrasena);
    }

    private async Task ValidateAdministradorExistenteAsync(
        Usuario usuario,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!await userManager.IsInRoleAsync(usuario, RolAdministrador))
        {
            throw new InvalidOperationException(
                "El correo configurado ya pertenece a una cuenta sin el rol Administrador.");
        }
    }

    private async Task CreateAdministradorAsync(
        ConfiguracionAdministrador configuracion,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Usuario usuario = new()
        {
            UrlId = Ulid.NewUlid(),
            UserName = configuracion.Correo,
            Email = configuracion.Correo,
            EmailConfirmed = true,
            NombreCompleto = configuracion.NombreCompleto
        };

        IdentityResult resultadoCrearUsuario = await userManager.CreateAsync(usuario, configuracion.Contrasena);
        EnsureIdentitySucceeded(resultadoCrearUsuario, "crear el administrador inicial");

        cancellationToken.ThrowIfCancellationRequested();
        IdentityResult resultadoAsignarRol = await userManager.AddToRoleAsync(usuario, RolAdministrador);
        EnsureIdentitySucceeded(resultadoAsignarRol, "asignar el rol Administrador a la cuenta inicial");
    }

    private static void EnsureIdentitySucceeded(IdentityResult resultado, string operacion)
    {
        if (resultado.Succeeded)
        {
            return;
        }

        string codigosError = string.Join(", ", resultado.Errors.Select(error => error.Code));
        throw new InvalidOperationException($"No se pudo {operacion}. Códigos de Identity: {codigosError}.");
    }

    private static InvalidOperationException CrearErrorConfiguracionFaltante()
    {
        return new InvalidOperationException(
            $"Configure {VariableNombreCompleto}, {VariableCorreo} y {VariableContrasena} para provisionar el administrador inicial.");
    }

    private sealed record ConfiguracionAdministrador(string NombreCompleto, string Correo, string Contrasena);
}
