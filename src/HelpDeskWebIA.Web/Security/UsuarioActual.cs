using System.Security.Claims;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace HelpDeskWebIA.Web.Security;

public sealed class UsuarioActual(IHttpContextAccessor httpContextAccessor) : IUsuarioActual
{
    public bool EstaAutenticado =>
        httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public bool TieneRol(string nombreRol) =>
        httpContextAccessor.HttpContext?.User.IsInRole(nombreRol) == true;

    public int? UsuarioId
    {
        get
        {
            ClaimsPrincipal? usuario = httpContextAccessor.HttpContext?.User;
            if (usuario?.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            string? usuarioId = usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(usuarioId, out int id))
            {
                return id;
            }

            throw new InvalidOperationException("El usuario autenticado no tiene un identificador válido.");
        }
    }
}
