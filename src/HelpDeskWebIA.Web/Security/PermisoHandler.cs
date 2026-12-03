using Microsoft.AspNetCore.Authorization;

namespace HelpDeskWebIA.Web.Security;

public sealed class PermisoHandler : AuthorizationHandler<PermisoRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext contexto,
        PermisoRequirement requisito)
    {
        if (contexto.User.HasClaim(PermisoRequirement.TipoClaim, requisito.NombrePermiso))
        {
            contexto.Succeed(requisito);
        }

        return Task.CompletedTask;
    }
}
