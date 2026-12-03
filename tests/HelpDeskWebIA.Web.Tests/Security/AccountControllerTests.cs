using System.Reflection;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Controllers;
using HelpDeskWebIA.Web.ViewModels.Account;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class AccountControllerTests
{
    [Fact]
    public async Task Register_Post_InvalidModelDoesNotCallService()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        AccountController controller = CreateController(accountService);
        RegisterViewModel modelo = CreateValidModel();
        controller.ModelState.AddModelError(nameof(modelo.Correo), "Correo inválido.");

        IActionResult resultado = await controller.Register(modelo, TestContext.Current.CancellationToken);

        ViewResult vista = Assert.IsType<ViewResult>(resultado);
        Assert.Same(modelo, vista.Model);
        await accountService.DidNotReceive()
            .RegisterAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Register_Post_ExitosoRedirigeAlInicio()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.RegisterAsync(
                "Solicitante de prueba",
                "persona@example.com",
                "Contrasena1!",
                Arg.Any<CancellationToken>())
            .Returns(new AccountRegistrationResult(true, Array.Empty<string>()));
        AccountController controller = CreateController(accountService);
        RegisterViewModel modelo = CreateValidModel();

        IActionResult resultado = await controller.Register(modelo, TestContext.Current.CancellationToken);

        RedirectToActionResult redireccion = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal("Index", redireccion.ActionName);
        Assert.Equal("Home", redireccion.ControllerName);
    }

    [Fact]
    public async Task Register_Post_ErrorDeRegistroSeMuestraEnElFormulario()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.RegisterAsync(
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns(new AccountRegistrationResult(false, ["El correo electrónico ya está registrado."]));
        AccountController controller = CreateController(accountService);
        RegisterViewModel modelo = CreateValidModel();

        IActionResult resultado = await controller.Register(modelo, TestContext.Current.CancellationToken);

        ViewResult vista = Assert.IsType<ViewResult>(resultado);
        Assert.Same(modelo, vista.Model);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            error => error.ErrorMessage == "El correo electrónico ya está registrado.");
    }

    [Fact]
    public void Register_Post_ExigeTokenAntifalsificacion()
    {
        MethodInfo? accion = typeof(AccountController).GetMethod(
            nameof(AccountController.Register),
            [typeof(RegisterViewModel), typeof(CancellationToken)]);

        Assert.NotNull(accion);
        Assert.NotNull(accion.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    private static AccountController CreateController(IAccountService accountService)
    {
        return new AccountController(accountService);
    }

    private static RegisterViewModel CreateValidModel()
    {
        return new RegisterViewModel
        {
            NombreCompleto = "Solicitante de prueba",
            Correo = "persona@example.com",
            Contrasena = "Contrasena1!"
        };
    }
}
