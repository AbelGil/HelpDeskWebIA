using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Entidades.Enums;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Repositories;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Negocio.Services;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace HelpDeskWebIA.Negocio.Tests.Services;

public sealed class TicketServiceTests
{
    [Fact]
    public async Task CreateAsync_UsaSolicitanteAutenticadoYGeneraTicketAbierto()
    {
        (TicketService servicio, ITicketRepository repositorio, _) = CrearServicio();
        Ticket? ticketGuardado = null;
        repositorio.AddAsync(Arg.Do<Ticket>(ticket => ticketGuardado = ticket), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        Result<TicketDetalle> resultado = await servicio.CreateAsync(
            "No puedo acceder",
            "La aplicación muestra un error.",
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.NotNull(resultado.Valor);
        Assert.NotNull(ticketGuardado);
        Assert.NotEqual(default, ticketGuardado.UrlId);
        Assert.Equal(24, ticketGuardado.SolicitanteId);
        Assert.Equal("No puedo acceder", ticketGuardado.Asunto);
        Assert.Equal("La aplicación muestra un error.", ticketGuardado.Descripcion);
        Assert.Equal(EstadoTicket.Abierto, ticketGuardado.Estado);
    }

    [Fact]
    public async Task CreateAsync_RechazaDatosInvalidosSinPersistir()
    {
        (TicketService servicio, ITicketRepository repositorio, _) = CrearServicio();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        Result<TicketDetalle> asuntoVacio = await servicio.CreateAsync(" ", "Descripción válida", cancellationToken);
        Result<TicketDetalle> asuntoLargo = await servicio.CreateAsync(
            new string('a', 151),
            "Descripción válida",
            cancellationToken);
        Result<TicketDetalle> descripcionVacia = await servicio.CreateAsync("Asunto válido", " ", cancellationToken);
        Result<TicketDetalle> descripcionLarga = await servicio.CreateAsync(
            "Asunto válido",
            new string('a', 4001),
            cancellationToken);

        Assert.Equal(CodigosError.DatosInvalidos, asuntoVacio.Error);
        Assert.Equal(CodigosError.DatosInvalidos, asuntoLargo.Error);
        Assert.Equal(CodigosError.DatosInvalidos, descripcionVacia.Error);
        Assert.Equal(CodigosError.DatosInvalidos, descripcionLarga.Error);
        await repositorio.DidNotReceiveWithAnyArgs().AddAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task CreateAsync_AceptaLasLongitudesMaximas()
    {
        (TicketService servicio, ITicketRepository repositorio, _) = CrearServicio();
        string asunto = new('a', 150);
        string descripcion = new('b', 4000);
        Ticket? ticketGuardado = null;
        repositorio.AddAsync(Arg.Do<Ticket>(ticket => ticketGuardado = ticket), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        Result<TicketDetalle> resultado = await servicio.CreateAsync(
            asunto,
            descripcion,
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.NotNull(ticketGuardado);
        Assert.Equal(150, ticketGuardado.Asunto.Length);
        Assert.Equal(4000, ticketGuardado.Descripcion.Length);
    }

    [Fact]
    public async Task CreateAsync_SinUsuarioAutenticadoNoPersiste()
    {
        (TicketService servicio, ITicketRepository repositorio, IUsuarioActual usuarioActual) = CrearServicio();
        usuarioActual.EstaAutenticado.Returns(false);

        Result<TicketDetalle> resultado = await servicio.CreateAsync(
            "Asunto",
            "Descripción",
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.NoAutenticado, resultado.Error);
        await repositorio.DidNotReceiveWithAnyArgs().AddAsync(default!, TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData("Agente")]
    [InlineData("Administrador")]
    public async Task GetPaginaAsync_RolesDeSoporteConsultanPaginaGlobal(string rol)
    {
        (TicketService servicio, ITicketRepository repositorio, IUsuarioActual usuarioActual) = CrearServicio();
        usuarioActual.TieneRol("Solicitante").Returns(false);
        usuarioActual.TieneRol(rol).Returns(true);
        PaginaTickets pagina = new(1, 10, 1, []);
        repositorio.GetPaginaGlobalAsync(1, 10, Arg.Any<CancellationToken>()).Returns(Task.FromResult(pagina));

        Result<PaginaTickets> resultado = await servicio.GetPaginaAsync(1, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal(pagina, resultado.Valor);
        await repositorio.Received(1).GetPaginaGlobalAsync(1, 10, Arg.Any<CancellationToken>());
        await repositorio.DidNotReceive()
            .GetPaginaAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPaginaAsync_SinRolPermitidoRechazaLaConsulta()
    {
        (TicketService servicio, ITicketRepository repositorio, IUsuarioActual usuarioActual) = CrearServicio();
        usuarioActual.TieneRol("Solicitante").Returns(false);

        Result<PaginaTickets> resultado = await servicio.GetPaginaAsync(1, TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.NoAutorizado, resultado.Error);
        await repositorio.DidNotReceive().GetPaginaGlobalAsync(
            Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
        await repositorio.DidNotReceive()
            .GetPaginaAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPaginaAsync_NormalizaNumeroMenorAUnoYUsaPaginaFijaDeDiez()
    {
        (TicketService servicio, ITicketRepository repositorio, _) = CrearServicio();
        PaginaTickets pagina = new(1, 10, 1, []);
        repositorio.GetPaginaAsync(24, 1, 10, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(pagina));

        Result<PaginaTickets> resultado = await servicio.GetPaginaAsync(0, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal(1, resultado.Valor!.NumeroPagina);
        Assert.Equal(10, resultado.Valor.TamanoPagina);
        await repositorio.Received(1).GetPaginaAsync(24, 1, 10, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPaginaAsync_PaginaSobreElRangoDevuelveLaUltima()
    {
        (TicketService servicio, ITicketRepository repositorio, _) = CrearServicio();
        PaginaTickets paginaFueraDeRango = new(int.MaxValue, 10, 21, []);
        PaginaTickets ultimaPagina = new(3, 10, 21, []);
        repositorio.GetPaginaAsync(24, int.MaxValue, 10, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(paginaFueraDeRango));
        repositorio.GetPaginaAsync(24, 3, 10, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(ultimaPagina));

        Result<PaginaTickets> resultado = await servicio.GetPaginaAsync(
            int.MaxValue,
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal(3, resultado.Valor!.NumeroPagina);
        await repositorio.Received(1).GetPaginaAsync(24, 3, 10, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPaginaAsync_SinResultadosNormalizaALaPrimeraPagina()
    {
        (TicketService servicio, ITicketRepository repositorio, _) = CrearServicio();
        PaginaTickets paginaFueraDeRango = new(int.MaxValue, 10, 0, []);
        PaginaTickets primeraPagina = new(1, 10, 0, []);
        repositorio.GetPaginaAsync(24, int.MaxValue, 10, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(paginaFueraDeRango));
        repositorio.GetPaginaAsync(24, 1, 10, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(primeraPagina));

        Result<PaginaTickets> resultado = await servicio.GetPaginaAsync(
            int.MaxValue,
            TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal(1, resultado.Valor!.NumeroPagina);
        await repositorio.Received(1).GetPaginaAsync(24, 1, 10, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(EstadoTicket.Abierto)]
    [InlineData(EstadoTicket.EnProgreso)]
    [InlineData(EstadoTicket.Resuelto)]
    [InlineData(EstadoTicket.Cerrado)]
    public async Task ChangeStatusAsync_AgenteActualizaCualquierEstadoValido(EstadoTicket estado)
    {
        (TicketService servicio, ITicketRepository repositorio, IUsuarioActual usuarioActual) = CrearServicio();
        usuarioActual.TieneRol("Solicitante").Returns(false);
        usuarioActual.TieneRol("Agente").Returns(true);
        Ulid urlId = Ulid.NewUlid();
        repositorio.UpdateEstadoAsync(urlId, estado, Arg.Any<CancellationToken>()).Returns(Task.FromResult(true));

        Result resultado = await servicio.ChangeStatusAsync(urlId, estado, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        await repositorio.Received(1).UpdateEstadoAsync(urlId, estado, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatusAsync_SolicitanteNoPuedeModificarEstado()
    {
        (TicketService servicio, ITicketRepository repositorio, IUsuarioActual usuarioActual) = CrearServicio();
        usuarioActual.TieneRol("Agente").Returns(false);

        Result resultado = await servicio.ChangeStatusAsync(
            Ulid.NewUlid(),
            EstadoTicket.Cerrado,
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.NoAutorizado, resultado.Error);
        await repositorio.DidNotReceive().UpdateEstadoAsync(
            Arg.Any<Ulid>(), Arg.Any<EstadoTicket>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatusAsync_EstadoFueraDelEnumNoPersiste()
    {
        (TicketService servicio, ITicketRepository repositorio, IUsuarioActual usuarioActual) = CrearServicio();
        usuarioActual.TieneRol("Agente").Returns(true);

        Result resultado = await servicio.ChangeStatusAsync(
            Ulid.NewUlid(),
            (EstadoTicket)99,
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.DatosInvalidos, resultado.Error);
        await repositorio.DidNotReceive().UpdateEstadoAsync(
            Arg.Any<Ulid>(), Arg.Any<EstadoTicket>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatusAsync_TicketInexistenteDevuelveNoEncontrado()
    {
        (TicketService servicio, ITicketRepository repositorio, IUsuarioActual usuarioActual) = CrearServicio();
        usuarioActual.TieneRol("Agente").Returns(true);
        Ulid urlId = Ulid.NewUlid();
        repositorio.UpdateEstadoAsync(urlId, EstadoTicket.Cerrado, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(false));

        Result resultado = await servicio.ChangeStatusAsync(
            urlId,
            EstadoTicket.Cerrado,
            TestContext.Current.CancellationToken);

        Assert.Equal(CodigosError.NoEncontrado, resultado.Error);
    }

    [Fact]
    public async Task GetDetalleAsync_AgenteConsultaDetalleGlobal()
    {
        (TicketService servicio, ITicketRepository repositorio, IUsuarioActual usuarioActual) = CrearServicio();
        usuarioActual.TieneRol("Solicitante").Returns(false);
        usuarioActual.TieneRol("Agente").Returns(true);
        Ulid urlId = Ulid.NewUlid();
        TicketDetalle detalle = new(urlId, "Asunto", "Descripción", EstadoTicket.Abierto, DateTime.UnixEpoch);
        repositorio.GetDetalleGlobalAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<TicketDetalle?>(detalle));

        Result<TicketDetalle> resultado = await servicio.GetDetalleAsync(urlId, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal(detalle, resultado.Valor);
        await repositorio.Received(1).GetDetalleGlobalAsync(urlId, Arg.Any<CancellationToken>());
        await repositorio.DidNotReceive().GetDetalleAsync(
            Arg.Any<Ulid>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetDetalleAsync_ResultadoNoEncontradoNoRevelaPropiedad()
    {
        (TicketService servicio, ITicketRepository repositorio, _) = CrearServicio();
        Ulid urlId = Ulid.NewUlid();
        repositorio.GetDetalleAsync(urlId, 24, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<TicketDetalle?>(null));

        Result<TicketDetalle> resultado = await servicio.GetDetalleAsync(urlId, TestContext.Current.CancellationToken);

        Assert.False(resultado.EsExito);
        Assert.Equal(CodigosError.NoEncontrado, resultado.Error);
        await repositorio.Received(1).GetDetalleAsync(urlId, 24, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetDetalleAsync_DevuelveDetalleCuandoPerteneceAlSolicitante()
    {
        (TicketService servicio, ITicketRepository repositorio, _) = CrearServicio();
        Ulid urlId = Ulid.NewUlid();
        TicketDetalle detalle = new(
            urlId,
            "Asunto",
            "Descripción",
            EstadoTicket.Abierto,
            new DateTime(2026, 12, 4, 0, 0, 0, DateTimeKind.Utc));
        repositorio.GetDetalleAsync(urlId, 24, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<TicketDetalle?>(detalle));

        Result<TicketDetalle> resultado = await servicio.GetDetalleAsync(urlId, TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.Equal(detalle, resultado.Valor);
    }

    private static (TicketService Servicio, ITicketRepository Repositorio, IUsuarioActual UsuarioActual) CrearServicio(
        int? solicitanteId = 24,
        bool autenticado = true)
    {
        ITicketRepository repositorio = Substitute.For<ITicketRepository>();
        IUsuarioActual usuarioActual = Substitute.For<IUsuarioActual>();
        usuarioActual.EstaAutenticado.Returns(autenticado);
        usuarioActual.UsuarioId.Returns(solicitanteId);
        usuarioActual.TieneRol("Solicitante").Returns(true);
        ILogger<TicketService> logger = Substitute.For<ILogger<TicketService>>();
        return (new TicketService(repositorio, usuarioActual, logger), repositorio, usuarioActual);
    }
}
