using HelpDeskWebIA.Negocio.Common;

namespace HelpDeskWebIA.Negocio.Tests.Common;

public sealed class PermisosTests
{
    [Fact]
    public void Catalogo_ExponeLosPermisosMinimosConNombresModulosYDescripciones()
    {
        Assert.Equal("Inicio.Ver", Permisos.Inicio.Ver);
        Assert.Equal("Sesion.Cerrar", Permisos.Sesion.Cerrar);
        Assert.Equal("Tickets.Acceder", Permisos.Tickets.Acceder);
        Assert.Equal("Agentes.Crear", Permisos.Agentes.Crear);
        Assert.Collection(
            Permisos.Catalogo,
            permiso =>
            {
                Assert.Equal(Permisos.Inicio.Ver, permiso.Nombre);
                Assert.Equal("Inicio", permiso.Modulo);
                Assert.Equal(Permisos.Inicio.DescripcionVer, permiso.Descripcion);
            },
            permiso =>
            {
                Assert.Equal(Permisos.Sesion.Cerrar, permiso.Nombre);
                Assert.Equal("Sesion", permiso.Modulo);
                Assert.Equal(Permisos.Sesion.DescripcionCerrar, permiso.Descripcion);
            },
            permiso =>
            {
                Assert.Equal(Permisos.Tickets.Acceder, permiso.Nombre);
                Assert.Equal("Tickets", permiso.Modulo);
                Assert.Equal(Permisos.Tickets.DescripcionAcceder, permiso.Descripcion);
            },
            permiso =>
            {
                Assert.Equal(Permisos.Agentes.Crear, permiso.Nombre);
                Assert.Equal("Agentes", permiso.Modulo);
                Assert.Equal(Permisos.Agentes.DescripcionCrear, permiso.Descripcion);
            });
    }
}
