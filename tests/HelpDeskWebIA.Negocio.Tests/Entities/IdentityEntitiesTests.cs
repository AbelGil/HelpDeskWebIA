using HelpDeskWebIA.Entidades;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskWebIA.Negocio.Tests.Entities;

public sealed class IdentityEntitiesTests
{
    [Fact]
    public void Usuario_DerivaDeIdentityUserInt_YContieneCamposRequeridos()
    {
        Assert.IsAssignableFrom<IdentityUser<int>>(new Usuario());
        Assert.Equal(typeof(Ulid), typeof(Usuario).GetProperty(nameof(Usuario.UrlId))!.PropertyType);
        Assert.Equal(typeof(string), typeof(Usuario).GetProperty(nameof(Usuario.NombreCompleto))!.PropertyType);
        Assert.Equal(typeof(DateTime), typeof(Usuario).GetProperty(nameof(Usuario.FechaCreacion))!.PropertyType);
        Assert.Equal(typeof(int?), typeof(Usuario).GetProperty(nameof(Usuario.CreadoPorId))!.PropertyType);
        Assert.Equal(typeof(DateTime?), typeof(Usuario).GetProperty(nameof(Usuario.FechaModificacion))!.PropertyType);
        Assert.Equal(typeof(int?), typeof(Usuario).GetProperty(nameof(Usuario.ModificadoPorId))!.PropertyType);
        Assert.Equal(typeof(bool), typeof(Usuario).GetProperty(nameof(Usuario.EstaEliminado))!.PropertyType);
        Assert.Equal(typeof(DateTime?), typeof(Usuario).GetProperty(nameof(Usuario.FechaEliminacion))!.PropertyType);
    }

    [Fact]
    public void Rol_DerivaDeIdentityRoleInt_YContieneCamposRequeridos()
    {
        Assert.IsAssignableFrom<IdentityRole<int>>(new Rol());
        Assert.Equal(typeof(Ulid), typeof(Rol).GetProperty(nameof(Rol.UrlId))!.PropertyType);
        Assert.Equal(typeof(DateTime), typeof(Rol).GetProperty(nameof(Rol.FechaCreacion))!.PropertyType);
        Assert.Equal(typeof(int?), typeof(Rol).GetProperty(nameof(Rol.CreadoPorId))!.PropertyType);
        Assert.Equal(typeof(DateTime?), typeof(Rol).GetProperty(nameof(Rol.FechaModificacion))!.PropertyType);
        Assert.Equal(typeof(int?), typeof(Rol).GetProperty(nameof(Rol.ModificadoPorId))!.PropertyType);
        Assert.Equal(typeof(bool), typeof(Rol).GetProperty(nameof(Rol.EstaEliminado))!.PropertyType);
        Assert.Equal(typeof(DateTime?), typeof(Rol).GetProperty(nameof(Rol.FechaEliminacion))!.PropertyType);
    }
}
