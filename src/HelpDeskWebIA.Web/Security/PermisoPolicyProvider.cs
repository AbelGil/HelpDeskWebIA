using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace HelpDeskWebIA.Web.Security;

public sealed class PermisoPolicyProvider : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _defaultProvider;

    public PermisoPolicyProvider(IOptions<AuthorizationOptions> options)
    {
        _defaultProvider = new DefaultAuthorizationPolicyProvider(options);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
    {
        return _defaultProvider.GetDefaultPolicyAsync();
    }

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
    {
        return _defaultProvider.GetFallbackPolicyAsync();
    }

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(TienePermisoAttribute.PrefijoPolitica, StringComparison.Ordinal))
        {
            return _defaultProvider.GetPolicyAsync(policyName);
        }

        string nombrePermiso = policyName[TienePermisoAttribute.PrefijoPolitica.Length..];
        if (string.IsNullOrWhiteSpace(nombrePermiso))
        {
            return Task.FromResult<AuthorizationPolicy?>(null);
        }

        AuthorizationPolicy policy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new PermisoRequirement(nombrePermiso))
            .Build();
        return Task.FromResult<AuthorizationPolicy?>(policy);
    }
}
