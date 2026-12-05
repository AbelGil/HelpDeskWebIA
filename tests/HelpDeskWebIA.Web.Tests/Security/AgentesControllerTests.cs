using System.Reflection;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Controllers;
using HelpDeskWebIA.Web.Security;
using HelpDeskWebIA.Web.ViewModels.Agentes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class AgentesControllerTests
{
    [Fact]
    public void Create_GetDevuelveViewModelVacio()
    {
        AgentesController controller = new(Substitute.For<IAccountService>());

        IActionResult resultado = controller.Create();

        CrearAgenteViewModel modelo = Assert.IsType<CrearAgenteViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal(string.Empty, modelo.NombreCompleto);
        Assert.Equal(string.Empty, modelo.Correo);
        Assert.Equal(string.Empty, modelo.Contrasena);
    }

    [Fact]
    public async Task Create_PostModeloInvalidoNoInvocaServicio()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        AgentesController controller = CreateController(accountService);
        CrearAgenteViewModel modelo = CreateValidModel();
        controller.ModelState.AddModelError(nameof(modelo.Correo), "Correo inválido.");

        IActionResult resultado = await controller.Create(modelo, TestContext.Current.CancellationToken);

        Assert.Same(modelo, Assert.IsType<ViewResult>(resultado).Model);
        Assert.Empty(modelo.Contrasena);
        await accountService.DidNotReceive()
            .CreateAgentAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_PostExitosoRedirigeAlFormularioSinDevolverElSecreto()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.CreateAgentAsync(
                "Agente de prueba",
                "agente@example.com",
                "Contrasena1!",
                Arg.Any<CancellationToken>())
            .Returns(new AccountRegistrationResult(true, Array.Empty<string>()));
        AgentesController controller = CreateController(accountService);
        CrearAgenteViewModel modelo = CreateValidModel();

        IActionResult resultado = await controller.Create(modelo, TestContext.Current.CancellationToken);

        RedirectToActionResult redireccion = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(AgentesController.Create), redireccion.ActionName);
        Assert.Equal("La cuenta de agente se creó correctamente.", controller.TempData["Mensaje"]);
    }

    [Fact]
    public async Task Create_PostErrorDeServicioSeMuestraEnElFormulario()
    {
        IAccountService accountService = Substitute.For<IAccountService>();
        accountService.CreateAgentAsync(
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns(new AccountRegistrationResult(false, ["El correo electrónico ya está registrado."]));
        AgentesController controller = CreateController(accountService);
        CrearAgenteViewModel modelo = CreateValidModel();

        IActionResult resultado = await controller.Create(modelo, TestContext.Current.CancellationToken);

        Assert.Same(modelo, Assert.IsType<ViewResult>(resultado).Model);
        Assert.Empty(modelo.Contrasena);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            error => error.ErrorMessage == "El correo electrónico ya está registrado.");
    }

    [Fact]
    public void Create_ExigePermisoRolYAntifalsificacion()
    {
        MethodInfo? accionGet = typeof(AgentesController).GetMethod(nameof(AgentesController.Create), Type.EmptyTypes);
        MethodInfo? accionPost = typeof(AgentesController).GetMethod(
            nameof(AgentesController.Create),
            [typeof(CrearAgenteViewModel), typeof(CancellationToken)]);

        AssertProtectedAction(accionGet);
        AssertProtectedAction(accionPost);
        Assert.NotNull(accionPost!.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    private static void AssertProtectedAction(MethodInfo? accion)
    {
        Assert.NotNull(accion);
        TienePermisoAttribute? permiso = accion!.GetCustomAttribute<TienePermisoAttribute>();
        AuthorizeAttribute? autorizacion = accion.GetCustomAttributes<AuthorizeAttribute>()
            .SingleOrDefault(atributo => atributo.Roles is not null);
        Assert.NotNull(permiso);
        Assert.Equal(Permisos.Agentes.Crear, permiso.Policy![TienePermisoAttribute.PrefijoPolitica.Length..]);
        Assert.NotNull(autorizacion);
        Assert.Equal("Administrador", autorizacion.Roles);
    }

    private static AgentesController CreateController(IAccountService accountService)
    {
        AgentesController controller = new(accountService)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Substitute.For<ITempDataProvider>())
        };
        return controller;
    }

    private static CrearAgenteViewModel CreateValidModel()
    {
        return new CrearAgenteViewModel
        {
            NombreCompleto = "Agente de prueba",
            Correo = "agente@example.com",
            Contrasena = "Contrasena1!"
        };
    }
}
