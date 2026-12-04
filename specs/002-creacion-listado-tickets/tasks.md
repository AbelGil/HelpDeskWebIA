# Tareas · Spec 002: Creación, consulta y listado de tickets

Generado: 2026-12-04 · Total: 9 tareas

## T-001 · Definir la entidad y los estados de ticket
- Estado: [x] hecha
- Cubre: RF-4, CA-7, RNF-3, RNF-4
- Depende de: ninguna
- Archivos: `src\HelpDeskWebIA.Entidades\Ticket.cs` (crear), `src\HelpDeskWebIA.Entidades\Enums\EstadoTicket.cs` (crear), `tests\HelpDeskWebIA.Negocio.Tests\Entities\TicketTests.cs` (crear)
- Descripción: Crear `Ticket` heredando de `EntidadAuditable`, con `Id` entero interno, `UrlId`, asunto, descripción, estado, `SolicitanteId` y la navegación necesaria a `Usuario`. Definir los estados `Abierto`, `EnProgreso`, `Resuelto` y `Cerrado`; no agregar reglas de transición en este spec. Cubrir la forma del modelo y el catálogo de estados con pruebas compatibles con las referencias autorizadas.
- Hecho cuando:
  - [x] La entidad contiene los campos definidos en el spec y no incluye datos editables por el cliente para el propietario.
  - [x] Los cuatro estados están definidos y el valor predeterminado de negocio es `Abierto`.
  - [x] Tests del modelo y de CA-7 pasan.

## T-002 · Definir los contratos y modelos de consulta de tickets
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, CA-1, CA-3, CA-4, CA-5, CA-6, RNF-6, RNF-7
- Depende de: T-001
- Archivos: `src\HelpDeskWebIA.Negocio\Interfaces\Repositories\ITicketRepository.cs` (crear), `src\HelpDeskWebIA.Negocio\Interfaces\Services\ITicketService.cs` (crear), `src\HelpDeskWebIA.Negocio\Common\PaginaTickets.cs` (crear), `src\HelpDeskWebIA.Negocio\Common\TicketListadoItem.cs` (crear), `src\HelpDeskWebIA.Negocio\Common\TicketDetalle.cs` (crear), `src\HelpDeskWebIA.Negocio\Common\CodigosError.cs` (crear), `src\HelpDeskWebIA.Negocio\Common\Result.cs` (crear), `src\HelpDeskWebIA.Negocio\Common\ResultOfT.cs` (crear)
- Descripción: Definir contratos asíncronos para crear, listar tickets propios de forma paginada y consultar el detalle por `UrlId` y propietario. Los modelos de salida contienen solo los campos requeridos por el spec y nunca exponen la clave interna. La página recibe número, tamaño, total y registros; el tamaño será 10 y el orden estable será por fecha de creación descendente y, en empate, Id interno descendente. Incorporar el patrón `Result` exigido por `docs/rules.md`, necesario para representar errores esperados en el servicio.
- Hecho cuando:
  - [x] Los contratos reciben `CancellationToken` en operaciones de E/S y mantienen los tipos de EF Core exclusivamente en Datos.
  - [x] El resultado paginado representa una página acotada y los modelos de listado/detalle no exponen `Ticket.Id`.
  - [x] Se puede expresar en los contratos la consulta exclusiva del propietario para listado y detalle.
  - [x] `Result` y `Result<T>` representan éxito/error, código de error y mensaje en español para los servicios.

## T-003 · Configurar el mapeo de Ticket y generar la migración
- Estado: [x] hecha
- Cubre: RF-1, RF-4, CA-1, CA-7, RNF-1, RNF-2, RNF-3, RNF-4
- Depende de: T-001
- Archivos: `src\HelpDeskWebIA.Datos\Context\HelpDeskWebIADbContext.cs` (actualizar), `src\HelpDeskWebIA.Datos\Configurations\TicketConfiguration.cs` (crear), `src\HelpDeskWebIA.Datos\Migrations\` (crear migración y actualizar snapshot)
- Descripción: Agregar el conjunto y la configuración EF Core de `Ticket`, incluidos la clave primaria `Id` int IDENTITY, el tipo y el índice único de UrlId, la longitud de asunto/descripción y la relación con el solicitante. Mantener el filtro de borrado lógico y el nivel de compatibilidad SQL Server ya configurado. Generar la migración con las herramientas EF Core permitidas; no agregar paquetes ni referencias a proyectos de pruebas.
- Hecho cuando:
  - [x] El mapeo conserva `UrlId` como `CHAR(26)` obligatorio y único, la relación con Usuario y los límites de longitud.
  - [x] La migración y el snapshot incluyen la tabla y claves esperadas sin cambiar migraciones previas.
  - [x] El script idempotente de migración se genera correctamente; no se agrega prueba EF/SQL fuera de la matriz de `docs/rules.md`.

## T-004 · Implementar el repositorio paginado de tickets
- Estado: [x] hecha
- Cubre: RF-2, RF-3, CA-3, CA-4, CA-5, CA-6, RNF-6, RNF-7
- Depende de: T-002, T-003
- Archivos: `src\HelpDeskWebIA.Datos\Repositories\TicketRepository.cs` (crear), `src\HelpDeskWebIA.Datos\DependencyInjection.cs` (actualizar)
- Descripción: Implementar los contratos de persistencia con consultas asíncronas que filtren por propietario y excluyan registros eliminados mediante el filtro global. Obtener el total y únicamente los registros de la página solicitada, proyectando los campos necesarios y ordenando por `FechaCreacion` descendente con Id descendente como desempate estable. El detalle se busca por UrlId y propietario para que un ticket ajeno y uno inexistente produzcan el mismo resultado de dominio.
- Hecho cuando:
  - [x] El listado no carga todos los tickets y cada resultado contiene como máximo el tamaño de página definido.
  - [x] Listado y detalle siempre limitan resultados al `SolicitanteId` solicitado.
  - [x] El repositorio se registra por la extensión DI existente y sus operaciones reciben `CancellationToken`.

## T-005 · Implementar las reglas de negocio para crear y consultar tickets
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, RNF-3, RNF-4, RNF-7
- Depende de: T-002, T-004
- Archivos: `src\HelpDeskWebIA.Negocio\Services\TicketService.cs` (crear), `src\HelpDeskWebIA.Negocio\DependencyInjection.cs` (actualizar), `src\HelpDeskWebIA.Datos\Repositories\TicketRepository.cs` (actualizar para acotar el desplazamiento), `tests\HelpDeskWebIA.Negocio.Tests\Services\TicketServiceTests.cs` (crear)
- Descripción: Implementar `ITicketService` con `ITicketRepository` e `IUsuarioActual`. Crear tickets solo para el usuario autenticado, asignando UrlId en Negocio y estado Abierto; aplicar límites y validaciones de negocio. Normalizar páginas menores a uno a la primera y páginas posteriores al total a la última (primera si el resultado está vacío), y convertir modelos de consulta a resultados de aplicación sin exponer entidades. Acotar el desplazamiento del repositorio para evitar desbordamientos ante números de página extremos.
- Hecho cuando:
  - [x] El propietario proviene exclusivamente de `IUsuarioActual`; falta de identidad no crea ticket.
  - [x] Creación asigna UrlId y estado Abierto, y los datos inválidos no llegan al repositorio.
  - [x] La paginación normaliza límites y conserva el orden/tamaño especificados; un detalle ajeno o inexistente retorna el mismo resultado no encontrado.
  - [x] Tests de CA-1 a CA-7 correspondientes a servicio pasan.

## T-006 · Agregar el permiso general para acceder a tickets
- Estado: [x] hecha
- Cubre: RF-5, CA-8, RNF-1, RNF-8
- Depende de: T-001
- Archivos: `src\HelpDeskWebIA.Negocio\Common\Permisos.cs` (actualizar), `tests\HelpDeskWebIA.Negocio.Tests\Common\PermisosTests.cs` (actualizar)
- Descripción: Agregar `Tickets.Acceder` al catálogo de permisos, con módulo y descripción en español. La semilla existente concede de forma idempotente cada permiso del catálogo a los tres roles; mantener ese comportamiento común, y dejar la propiedad y visibilidad de tickets bajo validación de Negocio. No crear permisos por operación ni una interfaz de administración.
- Hecho cuando:
  - [x] `Tickets.Acceder` aparece una sola vez en el catálogo con módulo y descripción correctos.
  - [x] El permiso puede utilizarse desde los atributos MVC y se conserva la semilla existente para los roles.
  - [x] Tests de catálogo pasan y no se agregan paquetes ni referencias.

## T-007 · Integrar creación, listado y detalle en MVC
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-5, CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-8, RNF-4, RNF-5, RNF-7
- Depende de: T-005, T-006
- Archivos: `src\HelpDeskWebIA.Web\Controllers\TicketsController.cs` (crear), `src\HelpDeskWebIA.Web\ViewModels\Tickets\CrearTicketViewModel.cs` (crear), `src\HelpDeskWebIA.Web\ViewModels\Tickets\TicketListadoViewModel.cs` (crear), `src\HelpDeskWebIA.Web\ViewModels\Tickets\TicketDetalleViewModel.cs` (crear), `tests\HelpDeskWebIA.Web.Tests\Security\TicketsControllerTests.cs` (crear)
- Descripción: Crear las acciones MVC `Create`, `Index` y `Details`, usando `ITicketService` y ViewModels. Protegerlas con `[TienePermiso(Permisos.Tickets.Acceder)]` y `[Authorize(Roles = "Solicitante")]` para limitar este primer flujo al rol solicitante; validar POST con antifalsificación y ModelState, y aplicar Post/Redirect/Get. En Details, tratar UrlId malformado, ajeno o inexistente como no encontrado sin exponer Id interno.
- Hecho cuando:
  - [x] POST de creación no confía en un propietario enviado por el cliente y redirige al detalle tras éxito.
  - [x] Index entrega páginas vacías o con resultados y la paginación conserva el número de página.
  - [x] Details devuelve el mismo resultado para UrlId inválido, inexistente o ajeno.
  - [x] Tests de controlador para CA-1, CA-2, CA-4, CA-5, CA-6 y CA-8 pasan.

## T-008 · Crear las vistas de tickets y la navegación del solicitante
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, CA-2, CA-3, CA-4, CA-5, CA-7, RNF-5
- Depende de: T-007
- Archivos: `src\HelpDeskWebIA.Web\Views\Tickets\Create.cshtml` (crear), `src\HelpDeskWebIA.Web\Views\Tickets\Index.cshtml` (crear), `src\HelpDeskWebIA.Web\Views\Tickets\Details.cshtml` (crear), `src\HelpDeskWebIA.Web\Views\Shared\_Layout.cshtml` (actualizar)
- Descripción: Crear formularios y vistas Razor en español con Bootstrap y los ViewModels definidos. La vista de listado muestra asunto, estado y fecha, controles de paginación y un mensaje cuando no hay tickets; el detalle muestra asunto, descripción, estado y fecha. Agregar navegación de tickets y mostrar el formulario de creación con errores de servidor y validación de cliente según la plantilla existente.
- Hecho cuando:
  - [x] Las vistas presentan los cuatro nombres de estado, incluyendo “En progreso”, sin exponer entidades ni claves internas.
  - [x] El listado permite navegar entre páginas y ofrece estado vacío y acceso a crear.
  - [x] Los formularios muestran errores y contienen antifalsificación mediante los helpers MVC.

## T-009 · Verificar la cobertura y definición de hecho del spec
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-5, CA-1 a CA-8, RNF-1 a RNF-8
- Depende de: T-001, T-002, T-003, T-004, T-005, T-006, T-007, T-008
- Archivos: `tests\HelpDeskWebIA.Negocio.Tests\` (actualizar si falta cobertura), `tests\HelpDeskWebIA.Web.Tests\` (actualizar si falta cobertura), `specs\002-creacion-listado-tickets\tasks.md` (actualizar estados al terminar)
- Descripción: Revisar que cada requisito y criterio tenga cobertura automatizada apropiada en Negocio.Tests o Web.Tests, cerrar huecos de pruebas dentro de las referencias permitidas y verificar el script de migración generado. Ejecutar build, suite completa y `dotnet format --verify-no-changes`; dejar documentada en `docs/memory.md` cualquier verificación de persistencia que no pueda automatizarse sin contradecir `docs/rules.md`.
- Hecho cuando:
  - [x] Cada RF y CA tiene pruebas apropiadas o su limitación por la matriz de referencias queda documentada.
  - [x] `dotnet build` y `dotnet test` terminan correctamente.
  - [x] `dotnet format --verify-no-changes` termina correctamente.
  - [x] La migración produce un script idempotente correcto, no hay secretos en archivos versionados y las acciones MVC mantienen autorización explícita.
