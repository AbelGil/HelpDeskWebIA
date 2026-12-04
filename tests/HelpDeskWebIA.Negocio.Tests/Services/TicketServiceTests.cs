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
        ILogger<TicketService> logger = Substitute.For<ILogger<TicketService>>();
        return (new TicketService(repositorio, usuarioActual, logger), repositorio, usuarioActual);
    }
}
