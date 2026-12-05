using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class IdentityInitializerTests
{
    [Fact]
    public async Task ConfiguracionValida_CreaRolesYAdministradorInicial()
    {
        IConfiguration configuracion = CrearConfiguracion("Admin Inicial", "admin@example.test", "Test-Pass123!");
        (IdentityInitializer inicializador, UserManager<Usuario> usuarios, RoleManager<Rol> roles, IContextoAuditoria auditoria) =
            CrearInicializador(configuracion);

        await inicializador.InitializeAsync(TestContext.Current.CancellationToken);

        await roles.Received(3).CreateAsync(Arg.Any<Rol>());
        await usuarios.Received(1).CreateAsync(
            Arg.Is<Usuario>(usuario => usuario.NombreCompleto == "Admin Inicial"
                && usuario.Email == "admin@example.test"
                && usuario.EmailConfirmed
                && usuario.UrlId != default),
            "Test-Pass123!");
        await usuarios.Received(1).AddToRoleAsync(Arg.Is<Usuario>(usuario => usuario.Email == "admin@example.test"), "Administrador");
        auditoria.Received(1).BeginEscriturasDeArranque();
    }

    [Fact]
    public async Task ConfiguracionValida_EscriturasDeIdentityOcurrenDentroDelAlcanceDeArranqueSinUsuario()
    {
        IConfiguration configuracion = CrearConfiguracion("Admin Inicial", "admin@example.test", "Test-Pass123!");
        bool alcanceActivo = false;
        IContextoAuditoria auditoria = Substitute.For<IContextoAuditoria>();
        IDisposable alcance = Substitute.For<IDisposable>();
        alcance.When(disposicion => disposicion.Dispose()).Do(_ => alcanceActivo = false);
        auditoria.BeginEscriturasDeArranque().Returns(_ =>
        {
            alcanceActivo = true;
            return alcance;
        });
        (IdentityInitializer inicializador, UserManager<Usuario> usuarios, RoleManager<Rol> roles, _) =
            CrearInicializador(configuracion, auditoria);
        roles.CreateAsync(Arg.Any<Rol>()).Returns(_ =>
        {
            Assert.True(alcanceActivo);
            return Task.FromResult(IdentityResult.Success);
        });
        usuarios.CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>()).Returns(_ =>
        {
            Assert.True(alcanceActivo);
            return Task.FromResult(IdentityResult.Success);
        });
        usuarios.AddToRoleAsync(Arg.Any<Usuario>(), "Administrador").Returns(_ =>
        {
            Assert.True(alcanceActivo);
            return Task.FromResult(IdentityResult.Success);
        });

        await inicializador.InitializeAsync(TestContext.Current.CancellationToken);

        Assert.False(alcanceActivo);
        await roles.Received(3).CreateAsync(Arg.Any<Rol>());
        await usuarios.Received(1).CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>());
        await usuarios.Received(1).AddToRoleAsync(Arg.Any<Usuario>(), "Administrador");
    }

    [Fact]
    public async Task AdministradorExistente_SinVariables_NoCreaOtraCuenta()
    {
        IConfiguration configuracion = CrearConfiguracion(null, null, null);
        (IdentityInitializer inicializador, UserManager<Usuario> usuarios, RoleManager<Rol> roles, _) = CrearInicializador(configuracion);
        usuarios.GetUsersInRoleAsync("Administrador")
            .Returns(Task.FromResult<IList<Usuario>>([new Usuario()]));
        roles.RoleExistsAsync(Arg.Any<string>()).Returns(Task.FromResult(true));

        await inicializador.InitializeAsync(TestContext.Current.CancellationToken);

        await usuarios.DidNotReceive().CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>());
        await roles.DidNotReceive().CreateAsync(Arg.Any<Rol>());
    }

    [Fact]
    public async Task AdministradorExistenteConConfiguracion_NoDuplicaRolesNiModificaLaCuenta()
    {
        IConfiguration configuracion = CrearConfiguracion("Admin Inicial", "admin@example.test", "Test-Pass123!");
        (IdentityInitializer inicializador, UserManager<Usuario> usuarios, RoleManager<Rol> roles, _) =
            CrearInicializador(configuracion);
        Usuario administrador = new() { Email = "admin@example.test" };
        roles.RoleExistsAsync(Arg.Any<string>()).Returns(Task.FromResult(true));
        usuarios.GetUsersInRoleAsync("Administrador")
            .Returns(Task.FromResult<IList<Usuario>>([administrador]));
        usuarios.FindByEmailAsync("admin@example.test").Returns(Task.FromResult<Usuario?>(administrador));
        usuarios.IsInRoleAsync(administrador, "Administrador").Returns(Task.FromResult(true));

        await inicializador.InitializeAsync(TestContext.Current.CancellationToken);

        await roles.DidNotReceive().CreateAsync(Arg.Any<Rol>());
        await usuarios.DidNotReceive().CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>());
        await usuarios.DidNotReceive().UpdateAsync(Arg.Any<Usuario>());
        await usuarios.DidNotReceive().AddToRoleAsync(Arg.Any<Usuario>(), Arg.Any<string>());
    }

    [Fact]
    public async Task ConfiguracionFaltante_SinAdministradorExistente_LanzaErrorSinSecretos()
    {
        IConfiguration configuracion = CrearConfiguracion(null, null, null);
        (IdentityInitializer inicializador, UserManager<Usuario> usuarios, _, _) = CrearInicializador(configuracion);

        InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => inicializador.InitializeAsync(TestContext.Current.CancellationToken));

        Assert.Contains("HelpDeskWebIA__AdministradorInicial__NombreCompleto", error.Message);
        Assert.DoesNotContain("admin@example.test", error.Message);
        await usuarios.DidNotReceive().CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>());
    }

    [Fact]
    public async Task CorreoConCuentaSinRolAdministrador_FallaSinElevarPrivilegiosNiRevelarDatos()
    {
        IConfiguration configuracion = CrearConfiguracion("Admin Inicial", "ocupado@example.test", "Test-Pass123!");
        (IdentityInitializer inicializador, UserManager<Usuario> usuarios, _, _) = CrearInicializador(configuracion);
        Usuario cuentaExistente = new() { Email = "ocupado@example.test" };
        usuarios.FindByEmailAsync("ocupado@example.test").Returns(Task.FromResult<Usuario?>(cuentaExistente));
        usuarios.IsInRoleAsync(cuentaExistente, "Administrador").Returns(Task.FromResult(false));

        InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => inicializador.InitializeAsync(TestContext.Current.CancellationToken));

        Assert.Contains("sin el rol Administrador", error.Message);
        Assert.DoesNotContain("ocupado@example.test", error.Message);
        await usuarios.DidNotReceive().AddToRoleAsync(Arg.Any<Usuario>(), Arg.Any<string>());
        await usuarios.DidNotReceive().CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>());
    }

    [Fact]
    public async Task CorreoInvalido_SinAdministradorExistente_LanzaErrorSeguro()
    {
        IConfiguration configuracion = CrearConfiguracion("Admin Inicial", "no-es-correo", "Test-Pass123!");
        (IdentityInitializer inicializador, UserManager<Usuario> usuarios, _, _) = CrearInicializador(configuracion);

        InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => inicializador.InitializeAsync(TestContext.Current.CancellationToken));

        Assert.Contains("HelpDeskWebIA__AdministradorInicial__Correo", error.Message);
        Assert.DoesNotContain("no-es-correo", error.Message);
        await usuarios.DidNotReceive().CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>());
    }

    private static (IdentityInitializer, UserManager<Usuario>, RoleManager<Rol>, IContextoAuditoria) CrearInicializador(
        IConfiguration configuracion,
        IContextoAuditoria? auditoria = null)
    {
        UserManager<Usuario> usuarios = CrearUserManager();
        RoleManager<Rol> roles = CrearRoleManager();
        if (auditoria is null)
        {
            auditoria = Substitute.For<IContextoAuditoria>();
            auditoria.BeginEscriturasDeArranque().Returns(Substitute.For<IDisposable>());
        }

        roles.RoleExistsAsync(Arg.Any<string>()).Returns(Task.FromResult(false));
        roles.CreateAsync(Arg.Any<Rol>()).Returns(Task.FromResult(IdentityResult.Success));
        usuarios.GetUsersInRoleAsync(Arg.Any<string>()).Returns(Task.FromResult<IList<Usuario>>([]));
        usuarios.FindByEmailAsync(Arg.Any<string>()).Returns(Task.FromResult<Usuario?>(null));
        usuarios.CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>()).Returns(Task.FromResult(IdentityResult.Success));
        usuarios.AddToRoleAsync(Arg.Any<Usuario>(), Arg.Any<string>()).Returns(Task.FromResult(IdentityResult.Success));

        return (new IdentityInitializer(usuarios, roles, auditoria, configuracion), usuarios, roles, auditoria);
    }

    private static UserManager<Usuario> CrearUserManager()
    {
        return Substitute.For<UserManager<Usuario>>(
            Substitute.For<IUserStore<Usuario>>(),
            Options.Create(new IdentityOptions()),
            Substitute.For<IPasswordHasher<Usuario>>(),
            Array.Empty<IUserValidator<Usuario>>(),
            Array.Empty<IPasswordValidator<Usuario>>(),
            Substitute.For<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            Substitute.For<ILogger<UserManager<Usuario>>>());
    }

    private static RoleManager<Rol> CrearRoleManager()
    {
        return Substitute.For<RoleManager<Rol>>(
            Substitute.For<IRoleStore<Rol>>(),
            Array.Empty<IRoleValidator<Rol>>(),
            Substitute.For<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Substitute.For<ILogger<RoleManager<Rol>>>());
    }

    private static IConfiguration CrearConfiguracion(string? nombreCompleto, string? correo, string? contrasena)
    {
        Dictionary<string, string?> valores = new()
        {
            ["HelpDeskWebIA:AdministradorInicial:NombreCompleto"] = nombreCompleto,
            ["HelpDeskWebIA:AdministradorInicial:Correo"] = correo,
            ["HelpDeskWebIA:AdministradorInicial:Contrasena"] = contrasena
        };
        return new ConfigurationBuilder().AddInMemoryCollection(valores).Build();
    }
}
