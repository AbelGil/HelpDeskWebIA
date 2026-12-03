using Microsoft.AspNetCore.Authorization;

namespace HelpDeskWebIA.Web.Security;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class TienePermisoAttribute : AuthorizeAttribute
{
    public const string PrefijoPolitica = "TienePermiso:";

    public TienePermisoAttribute(string permiso)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permiso);
        Policy = $"{PrefijoPolitica}{permiso}";
    }
}
