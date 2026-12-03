using Microsoft.AspNetCore.Authorization;

namespace HelpDeskWebIA.Web.Security;

public sealed record PermisoRequirement(string NombrePermiso) : IAuthorizationRequirement
{
    public const string TipoClaim = "permiso";
}
