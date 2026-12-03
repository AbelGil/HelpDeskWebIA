using System.Reflection;
using HelpDeskWebIA.Web.Controllers;
using HelpDeskWebIA.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class EndpointsPermisosTests
{
    [Fact]
    public void VerificadorEndpoints_ValidaTodasLasAccionesMvcDeLaAplicacion()
    {
        ServiceCollection servicios = new();
        servicios.AddLogging();
        servicios.AddControllersWithViews()
            .AddApplicationPart(typeof(AccountController).Assembly);
        using ServiceProvider proveedor = servicios.BuildServiceProvider();
        IActionDescriptorCollectionProvider proveedorAcciones =
            proveedor.GetRequiredService<IActionDescriptorCollectionProvider>();
        ControllerActionDescriptor[] acciones = proveedorAcciones.ActionDescriptors.Items
            .OfType<ControllerActionDescriptor>()
            .ToArray();

        Assert.NotEmpty(acciones);
        Assert.Contains(acciones, accion => accion.ControllerName == "Account");
        Assert.Contains(acciones, accion => accion.ControllerName == "Home");
        Assert.Empty(VerificadorEndpoints.GetAccionesInvalidas(acciones));
    }

    [Fact]
    public void VerificadorEndpoints_IdentificaAccionesSinPermisoYAnonimasNoPermitidas()
    {
        ControllerActionDescriptor[] acciones =
        [
            CreateActionDescriptor(nameof(ControladorPrueba.SinProteccion)),
            CreateActionDescriptor(nameof(ControladorPrueba.AnonimaNoPermitida)),
            CreateActionDescriptor(nameof(ControladorPrueba.Protegida)),
            CreateActionDescriptor(nameof(ControladorPrueba.Login), "Account")
        ];

        IReadOnlyList<string> accionesInvalidas = VerificadorEndpoints.GetAccionesInvalidas(acciones);

        Assert.Equal(
            ["Tickets.AnonimaNoPermitida", "Tickets.SinProteccion"],
            accionesInvalidas);
    }

    private static ControllerActionDescriptor CreateActionDescriptor(
        string actionName,
        string controllerName = "Tickets")
    {
        Type controllerType = typeof(ControladorPrueba);
        MethodInfo methodInfo = controllerType.GetMethod(actionName)!;
        return new ControllerActionDescriptor
        {
            ActionName = actionName,
            ControllerName = controllerName,
            ControllerTypeInfo = controllerType.GetTypeInfo(),
            MethodInfo = methodInfo
        };
    }

    private sealed class ControladorPrueba
    {
        public void SinProteccion()
        {
        }

        [AllowAnonymous]
        public void AnonimaNoPermitida()
        {
        }

        [TienePermiso("Inicio.Ver")]
        public void Protegida()
        {
        }

        [AllowAnonymous]
        public void Login()
        {
        }
    }
}
