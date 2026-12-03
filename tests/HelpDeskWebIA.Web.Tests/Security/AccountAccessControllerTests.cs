using System.Reflection;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Controllers;
using HelpDeskWebIA.Web.Security;
using HelpDeskWebIA.Web.ViewModels.Account;
using HelpDeskWebIA.Web.ViewModels.Home;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;
using NSubstitute;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class AccountAccessControllerTests
{
    [Fact]
    public async Task Login_Post_ExitosoRedirigeAlDestinoLocal()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.SignInAsync(
                "persona@example.com",
                "Contrasena1!",
                false,
                Arg.Any<CancellationToken>())
            .Returns(true);
        AccountController controller = CreateAccountController(accountService);
        LoginViewModel modelo = CreateValidLoginModel("/tickets/recientes");

        IActionResult resultado = await controller.Login(modelo, TestContext.Current.CancellationToken);

        LocalRedirectResult redireccion = Assert.IsType<LocalRedirectResult>(resultado);
        Assert.Equal("/tickets/recientes", redireccion.Url);
    }

    [Fact]
    public async Task Login_Post_DestinoExternoRedirigeAlInicio()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.SignInAsync(
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<bool>(),
                Arg.Any<CancellationToken>())
            .Returns(true);
        AccountController controller = CreateAccountController(accountService);
        LoginViewModel modelo = CreateValidLoginModel("https://sitio-malicioso.example/");

        IActionResult resultado = await controller.Login(modelo, TestContext.Current.CancellationToken);

        RedirectToActionResult redireccion = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("Index", redireccion.ActionName);
        Assert.Equal("Home", redireccion.ControllerName);
    }

    [Fact]
    public async Task Login_Post_CredencialesInvalidasMuestraMensajeGenerico()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.SignInAsync(
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<bool>(),
                Arg.Any<CancellationToken>())
            .Returns(false);
        AccountController controller = CreateAccountController(accountService);
        LoginViewModel modelo = CreateValidLoginModel(null);

        IActionResult resultado = await controller.Login(modelo, TestContext.Current.CancellationToken);

        ViewResult vista = Assert.IsType<ViewResult>(resultado);
        Assert.Same(modelo, vista.Model);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            error => error.ErrorMessage == "El correo o la contraseña no son válidos.");
    }

    [Fact]
    public async Task Login_Post_ModeloInvalidoNoInvocaServicio()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        AccountController controller = CreateAccountController(accountService);
        LoginViewModel modelo = CreateValidLoginModel(null);
        controller.ModelState.AddModelError(nameof(modelo.Correo), "Correo inválido.");

        IActionResult resultado = await controller.Login(modelo, TestContext.Current.CancellationToken);

        Assert.IsType<ViewResult>(resultado);
        await accountService.DidNotReceive()
            .SignInAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Logout_Post_CierraSesionYRedirigeALogin()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        AccountController controller = CreateAccountController(accountService);

        IActionResult resultado = await controller.Logout(TestContext.Current.CancellationToken);

        RedirectToActionResult redireccion = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("Login", redireccion.ActionName);
        await accountService.Received(1).SignOutAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Logout_Post_ExigePermisoYTokenAntifalsificacion()
    {
        MethodInfo? accion = typeof(AccountController).GetMethod(
            nameof(AccountController.Logout),
            [typeof(CancellationToken)]);

        Assert.NotNull(accion);
        Assert.NotNull(accion.GetCustomAttribute<HttpPostAttribute>());
        Assert.NotNull(accion.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        TienePermisoAttribute? permiso = accion.GetCustomAttribute<TienePermisoAttribute>();
        Assert.NotNull(permiso);
        Assert.Equal($"{TienePermisoAttribute.PrefijoPolitica}{Permisos.Sesion.Cerrar}", permiso.Policy);
    }

    [Fact]
    public async Task Home_Index_MuestraElNombreCompletoSinExponerEntidad()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.GetNombreCompletoActualAsync(Arg.Any<CancellationToken>())
            .Returns("Solicitante de prueba");
        HomeController controller = new(accountService);

        IActionResult resultado = await controller.Index(TestContext.Current.CancellationToken);

        ViewResult vista = Assert.IsType<ViewResult>(resultado);
        HomeViewModel modelo = Assert.IsType<HomeViewModel>(vista.Model);
        Assert.Equal("Solicitante de prueba", modelo.NombreCompleto);
    }

    [Fact]
    public void Home_Index_ExigePermisoDeInicio()
    {
        MethodInfo? accion = typeof(HomeController).GetMethod(nameof(HomeController.Index));

        Assert.NotNull(accion);
        TienePermisoAttribute? permiso = accion.GetCustomAttribute<TienePermisoAttribute>();
        Assert.NotNull(permiso);
        Assert.Equal($"{TienePermisoAttribute.PrefijoPolitica}{Permisos.Inicio.Ver}", permiso.Policy);
    }

    private static AccountController CreateAccountController(IAccountService accountService)
    {
        ActionContext contexto = new(new DefaultHttpContext(), new RouteData(), new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor());
        return new AccountController(accountService)
        {
            Url = new UrlHelper(contexto)
        };
    }

    private static LoginViewModel CreateValidLoginModel(string? returnUrl)
    {
        return new LoginViewModel
        {
            Correo = "persona@example.com",
            Contrasena = "Contrasena1!",
            ReturnUrl = returnUrl
        };
    }
}
