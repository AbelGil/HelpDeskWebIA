using System.Security.Claims;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HelpDeskWebIA.Web.Security;

public sealed class UsuarioClaimsPrincipalFactory(
    UserManager<Usuario> userManager,
    RoleManager<Rol> roleManager,
    IOptions<IdentityOptions> optionsAccessor,
    IPermisosEfectivosProvider permisosEfectivosProvider,
    IHttpContextAccessor httpContextAccessor)
    : UserClaimsPrincipalFactory<Usuario, Rol>(userManager, roleManager, optionsAccessor)
{
    public override async Task<ClaimsPrincipal> CreateAsync(Usuario usuario)
    {
        ClaimsPrincipal principal = await base.CreateAsync(usuario);
        ClaimsIdentity identidad = principal.Identity as ClaimsIdentity
            ?? throw new InvalidOperationException("La identidad generada no admite claims.");
        CancellationToken cancellationToken = httpContextAccessor.HttpContext?.RequestAborted ?? CancellationToken.None;
        IReadOnlyCollection<string> permisos = await permisosEfectivosProvider.GetPermisosEfectivosAsync(
            usuario.Id,
            cancellationToken);

        foreach (string permiso in permisos)
        {
            if (!identidad.HasClaim(PermisoRequirement.TipoClaim, permiso))
            {
                identidad.AddClaim(new Claim(PermisoRequirement.TipoClaim, permiso));
            }
        }

        return principal;
    }
}
