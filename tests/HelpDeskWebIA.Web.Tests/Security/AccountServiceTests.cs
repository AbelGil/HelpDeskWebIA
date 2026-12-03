using HelpDeskWebIA.Entidades;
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
        AccountService servicio = new(signInManager);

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
        AccountService servicio = new(signInManager);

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
        AccountService servicio = new(signInManager);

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
    public async Task SignOutAsync_RevocaLaSesion()
    {
        (SignInManager<Usuario> signInManager, _) = CreateSignInManager();
        AccountService servicio = new(signInManager);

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
        AccountService servicio = new(signInManager);

        string? nombreCompleto = await servicio.GetNombreCompletoActualAsync(TestContext.Current.CancellationToken);

        Assert.Equal("Persona de prueba", nombreCompleto);
        await userManager.Received(1).GetUserAsync(Arg.Any<System.Security.Claims.ClaimsPrincipal>());
    }

    [Fact]
    public async Task SignInAsync_NoInvocaIdentitySiLaSolicitudYaFueCancelada()
    {
        (SignInManager<Usuario> signInManager, UserManager<Usuario> userManager) = CreateSignInManager();
        AccountService servicio = new(signInManager);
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
        AccountService servicio = new(signInManager);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => servicio.SignInAsync("persona@example.com", "Contrasena1!", false, cancellation.Token));

        await signInManager.DidNotReceive()
            .PasswordSignInAsync(Arg.Any<Usuario>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>());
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
