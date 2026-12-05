using System.Security.Claims;
using HelpDeskWebIA.Web.Security;
using Microsoft.AspNetCore.Http;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class UsuarioActualTests
{
    [Fact]
    public void SinContextoHttp_NoEstaAutenticadoNiTieneUsuarioId()
    {
        UsuarioActual usuarioActual = new(new HttpContextAccessor());

        Assert.False(usuarioActual.EstaAutenticado);
        Assert.Null(usuarioActual.UsuarioId);
        Assert.False(usuarioActual.TieneRol("Administrador"));
    }

    [Fact]
    public void UsuarioAutenticado_ExponeSuIdDeIdentity()
    {
        DefaultHttpContext contexto = new();
        contexto.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "42"),
            new Claim(ClaimTypes.Role, "Agente")
        ],
        "prueba"));
        UsuarioActual usuarioActual = new(new HttpContextAccessor { HttpContext = contexto });

        Assert.True(usuarioActual.EstaAutenticado);
        Assert.Equal(42, usuarioActual.UsuarioId);
        Assert.True(usuarioActual.TieneRol("Agente"));
        Assert.False(usuarioActual.TieneRol("Administrador"));
    }

    [Fact]
    public void UsuarioAutenticadoSinIdValido_LanzaErrorExplicito()
    {
        DefaultHttpContext contexto = new();
        contexto.User = new ClaimsPrincipal(new ClaimsIdentity("prueba"));
        UsuarioActual usuarioActual = new(new HttpContextAccessor { HttpContext = contexto });

        Assert.Throws<InvalidOperationException>(() => _ = usuarioActual.UsuarioId);
    }
}
