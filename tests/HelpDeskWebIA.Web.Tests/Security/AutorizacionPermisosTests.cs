using System.Reflection;
using System.Security.Claims;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class AutorizacionPermisosTests
{
    [Fact]
    public async Task PermisoHandler_AutorizaSoloCuandoExisteElClaimRequerido()
    {
        PermisoRequirement requisito = new("Inicio.Ver");
        ClaimsPrincipal usuario = new(new ClaimsIdentity(
            [new Claim(PermisoRequirement.TipoClaim, "Inicio.Ver")],
            "Prueba"));
        AuthorizationHandlerContext contexto = new([requisito], usuario, null);

        await new PermisoHandler().HandleAsync(contexto);

        Assert.True(contexto.HasSucceeded);
    }

    [Fact]
    public async Task PermisoHandler_DeniegaCuandoFaltaElClaimRequerido()
    {
        PermisoRequirement requisito = new("Inicio.Ver");
        ClaimsPrincipal usuario = new(new ClaimsIdentity([], "Prueba"));
        AuthorizationHandlerContext contexto = new([requisito], usuario, null);

        await new PermisoHandler().HandleAsync(contexto);

        Assert.False(contexto.HasSucceeded);
    }

    [Fact]
    public async Task PermisoPolicyProvider_CreaUnaPoliticaDinamicaParaElPermiso()
    {
        PermisoPolicyProvider proveedor = new(Options.Create(new AuthorizationOptions()));

        AuthorizationPolicy? policy = await proveedor.GetPolicyAsync(
            $"{TienePermisoAttribute.PrefijoPolitica}Inicio.Ver");

        PermisoRequirement requisito = Assert.IsType<PermisoRequirement>(
            Assert.Single(policy!.Requirements, requisito => requisito is PermisoRequirement));
        Assert.Equal("Inicio.Ver", requisito.NombrePermiso);
        Assert.Contains(policy.Requirements, requisito => requisito is DenyAnonymousAuthorizationRequirement);
    }

    [Fact]
    public async Task UsuarioClaimsPrincipalFactory_AgregaLosPermisosEfectivosComoClaims()
    {
        Usuario usuario = new() { Id = 17, UserName = "solicitante" };
        UserManager<Usuario> userManager = CreateUserManager(usuario);
        RoleManager<Rol> roleManager = CreateRoleManager();
        IPermisosEfectivosProvider permisosProvider = Substitute.For<IPermisosEfectivosProvider>();
        IReadOnlyCollection<string> permisos = ["Inicio.Ver", "Sesion.Cerrar"];
        permisosProvider.GetPermisosEfectivosAsync(usuario.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(permisos));
        UsuarioClaimsPrincipalFactory factory = new(
            userManager,
            roleManager,
            Options.Create(new IdentityOptions()),
            permisosProvider,
            new HttpContextAccessor());

        ClaimsPrincipal principal = await factory.CreateAsync(usuario);

        Assert.Equal(permisos.Order(), principal.Claims
            .Where(claim => claim.Type == PermisoRequirement.TipoClaim)
            .Select(claim => claim.Value)
            .Order());
    }

    [Fact]
    public void VerificadorEndpoints_EncuentraAccionesSinPermisoYAnonimosNoPermitidos()
    {
        ControllerActionDescriptor[] acciones =
        [
            CreateActionDescriptor(typeof(ControladorPrueba), nameof(ControladorPrueba.SinProteccion), "Tickets"),
            CreateActionDescriptor(typeof(ControladorPrueba), nameof(ControladorPrueba.AnonimaNoPermitida), "Tickets"),
            CreateActionDescriptor(typeof(ControladorPrueba), nameof(ControladorPrueba.Protegida), "Tickets"),
            CreateActionDescriptor(typeof(ControladorPrueba), nameof(ControladorPrueba.Login), "Account")
        ];

        IReadOnlyList<string> accionesInvalidas = VerificadorEndpoints.GetAccionesInvalidas(acciones);

        Assert.Equal(["Tickets.AnonimaNoPermitida", "Tickets.SinProteccion"], accionesInvalidas);
    }

    private static UserManager<Usuario> CreateUserManager(Usuario usuario)
    {
        IUserStore<Usuario> userStore = Substitute.For<IUserStore<Usuario>>();
        userStore.GetUserIdAsync(usuario, Arg.Any<CancellationToken>()).Returns("17");
        userStore.GetUserNameAsync(usuario, Arg.Any<CancellationToken>()).Returns("solicitante");
        return new UserManager<Usuario>(
            userStore,
            Options.Create(new IdentityOptions()),
            Substitute.For<IPasswordHasher<Usuario>>(),
            [],
            [],
            Substitute.For<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            Substitute.For<ILogger<UserManager<Usuario>>>());
    }

    private static RoleManager<Rol> CreateRoleManager()
    {
        IRoleStore<Rol> roleStore = Substitute.For<IRoleStore<Rol>>();
        return new RoleManager<Rol>(
            roleStore,
            [],
            Substitute.For<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Substitute.For<ILogger<RoleManager<Rol>>>());
    }

    private static ControllerActionDescriptor CreateActionDescriptor(
        Type controllerType,
        string actionName,
        string controllerName)
    {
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
