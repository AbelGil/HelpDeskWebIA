using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class AccountServiceTests
{
    [Fact]
    public async Task SignInAsync_UsaCorreoYSolicitaBloqueoPorIntentosFallidos()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        Usuario usuario = new() { Email = "persona@example.com" };
        userManager.FindByEmailAsync("persona@example.com").Returns(Task.FromResult<Usuario?>(usuario));
        signInManager.PasswordSignInAsync(usuario, "Contrasena1!", true, true)
            .Returns(Task.FromResult(SignInResult.Success));
        AccountService servicio = CreateService(signInManager);

        bool resultado = await servicio.SignInAsync(
            "persona@example.com",
            "Contrasena1!",
            true,
            TestContext.Current.CancellationToken);

        Assert.True(resultado);
        await userManager.Received(1).FindByEmailAsync("persona@example.com");
        await signInManager.Received(1).PasswordSignInAsync(usuario, "Contrasena1!", true, true);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public async Task SignInAsync_DevuelveFalloGenericoParaCredencialesInvalidasOBloqueadas(
        bool recordarSesion,
        bool cuentaBloqueada)
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        Usuario usuario = new() { Email = "persona@example.com" };
        userManager.FindByEmailAsync("persona@example.com").Returns(Task.FromResult<Usuario?>(usuario));
        SignInResult resultadoIdentity = cuentaBloqueada ? SignInResult.LockedOut : SignInResult.Failed;
        signInManager.PasswordSignInAsync(usuario, "incorrecta", recordarSesion, true)
            .Returns(Task.FromResult(resultadoIdentity));
        AccountService servicio = CreateService(signInManager);

        bool resultado = await servicio.SignInAsync(
            "persona@example.com",
            "incorrecta",
            recordarSesion,
            TestContext.Current.CancellationToken);

        Assert.False(resultado);
        await signInManager.Received(1).PasswordSignInAsync(usuario, "incorrecta", recordarSesion, true);
    }

    [Fact]
    public async Task SignInAsync_DevuelveFalloCuandoElCorreoNoExiste()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        userManager.FindByEmailAsync("inexistente@example.com").Returns(Task.FromResult<Usuario?>(null));
        AccountService servicio = CreateService(signInManager);

        bool resultado = await servicio.SignInAsync(
            "inexistente@example.com",
            "incorrecta",
            false,
            TestContext.Current.CancellationToken);

        Assert.False(resultado);
        await signInManager.DidNotReceive()
            .PasswordSignInAsync(Arg.Any<Usuario>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>());
    }

    [Fact]
    public async Task CreateAgentAsync_AdminCreaCuentaConfirmadaConRolAgenteSinIniciarSesion()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        IUsuarioActual usuarioActual = Substitute.For<IUsuarioActual>();
        usuarioActual.TieneRol("Administrador").Returns(true);
        Usuario? usuarioCreado = null;
        userManager.CreateAsync(Arg.Any<Usuario>(), "Contrasena1!").Returns(llamada =>
        {
            usuarioCreado = llamada.Arg<Usuario>();
            return Task.FromResult(IdentityResult.Success);
        });
        userManager.AddToRoleAsync(Arg.Any<Usuario>(), "Agente").Returns(Task.FromResult(IdentityResult.Success));
        AccountService servicio = new(signInManager, Substitute.For<IContextoAuditoria>(), usuarioActual);

        AccountRegistrationResult resultado = await servicio.CreateAgentAsync(
            " Agente de prueba ",
            " agente@example.com ",
            "Contrasena1!",
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.NotNull(usuarioCreado);
        Assert.Equal("Agente de prueba", usuarioCreado.NombreCompleto);
        Assert.Equal("agente@example.com", usuarioCreado.Email);
        Assert.True(usuarioCreado.EmailConfirmed);
        Assert.NotEqual(default, usuarioCreado.UrlId);
        await userManager.Received(1).AddToRoleAsync(usuarioCreado, "Agente");
        await userManager.DidNotReceive().AddToRoleAsync(Arg.Any<Usuario>(), "Administrador");
        await signInManager.DidNotReceive().SignInAsync(Arg.Any<Usuario>(), Arg.Any<bool>(), Arg.Any<string?>());
    }

    [Fact]
    public async Task CreateAgentAsync_SinRolAdministradorNoCreaCuenta()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        IUsuarioActual usuarioActual = Substitute.For<IUsuarioActual>();
        AccountService servicio = new(signInManager, Substitute.For<IContextoAuditoria>(), usuarioActual);

        AccountRegistrationResult resultado = await servicio.CreateAgentAsync(
            "Agente de prueba",
            "agente@example.com",
            "Contrasena1!",
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.NotEmpty(resultado.Errores);
        await userManager.DidNotReceive().CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>());
    }

    [Fact]
    public async Task CreateAgentAsync_SiIdentityRechazaElCorreoNoDejaCuentaParcial()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        IUsuarioActual usuarioActual = Substitute.For<IUsuarioActual>();
        usuarioActual.TieneRol("Administrador").Returns(true);
        userManager.CreateAsync(Arg.Any<Usuario>(), "Contrasena1!")
            .Returns(Task.FromResult(IdentityResult.Failed(new IdentityError { Code = "DuplicateEmail" })));
        AccountService servicio = new(signInManager, Substitute.For<IContextoAuditoria>(), usuarioActual);

        AccountRegistrationResult resultado = await servicio.CreateAgentAsync(
            "Agente de prueba",
            "agente@example.com",
            "Contrasena1!",
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Contains("El correo electrónico ya está registrado.", resultado.Errores);
        await userManager.DidNotReceive().AddToRoleAsync(Arg.Any<Usuario>(), Arg.Any<string>());
        await userManager.DidNotReceive().DeleteAsync(Arg.Any<Usuario>());
    }

    [Fact]
    public async Task RegisterAsync_CreaYActivaSolicitanteConRolYAutentica()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        bool alcanceAuditoriaActivo = false;
        IContextoAuditoria contextoAuditoria = CreateAuditContext(
            () => alcanceAuditoriaActivo = true,
            () => alcanceAuditoriaActivo = false);
        Usuario? usuarioRegistrado = null;
        ConfigureSuccessfulRegistration(
            userManager,
            signInManager,
            usuario => usuarioRegistrado = usuario,
            () => Assert.True(alcanceAuditoriaActivo));
        AccountService servicio = new(
            signInManager,
            contextoAuditoria,
            Substitute.For<IUsuarioActual>());

        AccountRegistrationResult resultado = await RegisterValidAsync(servicio);

        Assert.True(resultado.EsExito);
        Assert.Empty(resultado.Errores);
        Assert.NotNull(usuarioRegistrado);
        Assert.Equal("Solicitante de prueba", usuarioRegistrado.NombreCompleto);
        Assert.Equal("persona@example.com", usuarioRegistrado.Email);
        Assert.True(usuarioRegistrado.EmailConfirmed);
        Assert.NotEqual(default, usuarioRegistrado.UrlId);
        await userManager.Received(1).AddToRoleAsync(usuarioRegistrado, "Solicitante");
        await signInManager.Received(1).SignInAsync(usuarioRegistrado, false, null);
        contextoAuditoria.Received(1).BeginRegistroPublico();
        contextoAuditoria.DidNotReceive().BeginEscriturasDeArranque();
    }

    [Theory]
    [InlineData("DuplicateEmail", "El correo electrónico ya está registrado.")]
    [InlineData("PasswordTooShort", "La contraseña no cumple los requisitos predeterminados de seguridad.")]
    public async Task RegisterAsync_DevuelveErroresEnEspanolSinCrearRolNiIniciarSesion(
        string codigoError,
        string mensajeEsperado)
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        userManager.CreateAsync(Arg.Any<Usuario>(), "Contrasena1!")
            .Returns(Task.FromResult(IdentityResult.Failed(new IdentityError { Code = codigoError })));
        AccountService servicio = CreateService(signInManager);

        AccountRegistrationResult resultado = await servicio.RegisterAsync(
            "Solicitante de prueba",
            "persona@example.com",
            "Contrasena1!",
            TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Contains(mensajeEsperado, resultado.Errores);
        await userManager.DidNotReceive().AddToRoleAsync(Arg.Any<Usuario>(), Arg.Any<string>());
        await signInManager.DidNotReceive().SignInAsync(Arg.Any<Usuario>(), Arg.Any<bool>(), Arg.Any<string?>());
    }

    [Fact]
    public async Task RegisterAsync_SiFallaAsignarRolEliminaLaCuentaYNoAutentica()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        bool alcanceAuditoriaActivo = false;
        IContextoAuditoria contextoAuditoria = CreateAuditContext(
            () => alcanceAuditoriaActivo = true,
            () => alcanceAuditoriaActivo = false);
        userManager.CreateAsync(Arg.Any<Usuario>(), "Contrasena1!")
            .Returns(Task.FromResult(IdentityResult.Success));
        userManager.AddToRoleAsync(Arg.Any<Usuario>(), "Solicitante")
            .Returns(Task.FromResult(IdentityResult.Failed(new IdentityError { Code = "RoleNotFound" })));
        userManager.DeleteAsync(Arg.Any<Usuario>()).Returns(_ =>
        {
            Assert.True(alcanceAuditoriaActivo);
            return Task.FromResult(IdentityResult.Success);
        });
        AccountService servicio = new(
            signInManager,
            contextoAuditoria,
            Substitute.For<IUsuarioActual>());

        AccountRegistrationResult resultado = await RegisterValidAsync(servicio);

        Assert.False(resultado.EsExito);
        Assert.NotEmpty(resultado.Errores);
        await userManager.Received(1).DeleteAsync(Arg.Any<Usuario>());
        await signInManager.DidNotReceive().SignInAsync(Arg.Any<Usuario>(), Arg.Any<bool>(), Arg.Any<string?>());
    }

    [Fact]
    public async Task SignOutAsync_RevocaLaSesion()
    {
        (SignInManager<Usuario> signInManager, _) = CreateSignInManager();
        AccountService servicio = CreateService(signInManager);

        await servicio.SignOutAsync(TestContext.Current.CancellationToken);

        await signInManager.Received(1).SignOutAsync();
    }

    [Fact]
    public async Task GetNombreCompletoActualAsync_DevuelveElNombreDelUsuarioAutenticado()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        Usuario usuario = new() { NombreCompleto = "Persona de prueba" };
        userManager.GetUserAsync(Arg.Any<System.Security.Claims.ClaimsPrincipal>())
            .Returns(Task.FromResult<Usuario?>(usuario));
        AccountService servicio = CreateService(signInManager);

        string? nombreCompleto = await servicio.GetNombreCompletoActualAsync(TestContext.Current.CancellationToken);

        Assert.Equal("Persona de prueba", nombreCompleto);
        await userManager.Received(1).GetUserAsync(Arg.Any<System.Security.Claims.ClaimsPrincipal>());
    }

    [Fact]
    public async Task SignInAsync_NoInvocaIdentitySiLaSolicitudYaFueCancelada()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        AccountService servicio = CreateService(signInManager);
        using CancellationTokenSource cancellation = new();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => servicio.SignInAsync("persona@example.com", "Contrasena1!", false, cancellation.Token));

        await userManager.DidNotReceive().FindByEmailAsync(Arg.Any<string>());
    }

    [Fact]
    public async Task SignInAsync_LanzaCancelacionSiSeCancelaDuranteLaConsultaIdentity()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        Usuario usuario = new() { Email = "persona@example.com" };
        using CancellationTokenSource cancellation = new();
        userManager.FindByEmailAsync("persona@example.com").Returns(_ =>
        {
            cancellation.Cancel();
            return Task.FromResult<Usuario?>(usuario);
        });
        AccountService servicio = CreateService(signInManager);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => servicio.SignInAsync("persona@example.com", "Contrasena1!", false, cancellation.Token));

        await signInManager.DidNotReceive()
            .PasswordSignInAsync(Arg.Any<Usuario>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>());
    }

    private static IContextoAuditoria CreateAuditContext(Action onBegin, Action onEnd)
    {
        IContextoAuditoria contextoAuditoria = Substitute.For<IContextoAuditoria>();
        IDisposable alcanceAuditoria = Substitute.For<IDisposable>();
        alcanceAuditoria.When(alcance => alcance.Dispose()).Do(_ => onEnd());
        contextoAuditoria.BeginRegistroPublico().Returns(_ =>
        {
            onBegin();
            return alcanceAuditoria;
        });
        return contextoAuditoria;
    }

    private static void ConfigureSuccessfulRegistration(
        UserManager<Usuario> userManager,
        SignInManager<Usuario> signInManager,
        Action<Usuario> usuarioCreado,
        Action verificarAlcance)
    {
        userManager.CreateAsync(Arg.Any<Usuario>(), "Contrasena1!").Returns(llamada =>
        {
            verificarAlcance();
            usuarioCreado(llamada.Arg<Usuario>());
            return Task.FromResult(IdentityResult.Success);
        });
        userManager.AddToRoleAsync(Arg.Any<Usuario>(), "Solicitante").Returns(_ =>
        {
            verificarAlcance();
            return Task.FromResult(IdentityResult.Success);
        });
        signInManager.SignInAsync(Arg.Any<Usuario>(), false, null).Returns(Task.CompletedTask);
    }

    private static Task<AccountRegistrationResult> RegisterValidAsync(AccountService servicio)
    {
        return servicio.RegisterAsync(
            "Solicitante de prueba",
            "persona@example.com",
            "Contrasena1!",
            TestContext.Current.CancellationToken);
    }

    private static AccountService CreateService(SignInManager<Usuario> signInManager)
    {
        return new AccountService(
            signInManager,
            Substitute.For<IContextoAuditoria>(),
            Substitute.For<IUsuarioActual>());
    }

    private static (SignInManager<Usuario> SignInManager, UserManager<Usuario> UserManager) CreateSignInManager()
    {
        IUserStore<Usuario> userStore = Substitute.For<IUserStore<Usuario>>();
        UserManager<Usuario> userManager = Substitute.For<UserManager<Usuario>>(
            userStore,
            Options.Create(new IdentityOptions()),
            Substitute.For<IPasswordHasher<Usuario>>(),
            Array.Empty<IUserValidator<Usuario>>(),
            Array.Empty<IPasswordValidator<Usuario>>(),
            Substitute.For<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            Substitute.For<ILogger<UserManager<Usuario>>>());
        IHttpContextAccessor httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
        SignInManager<Usuario> signInManager = Substitute.For<SignInManager<Usuario>>(
            userManager,
            httpContextAccessor,
            Substitute.For<IUserClaimsPrincipalFactory<Usuario>>(),
            Options.Create(new IdentityOptions()),
            Substitute.For<ILogger<SignInManager<Usuario>>>(),
            Substitute.For<IAuthenticationSchemeProvider>(),
            Substitute.For<IUserConfirmation<Usuario>>());
        return (signInManager, userManager);
    }
}
