# Tareas · Spec 003: Atención de tickets y alta mínima de agentes

Generado: 2026-12-04 · Total: 6 tareas

## T-001 · Implementar el servicio seguro de alta de agentes
- Estado: [x] hecha
- Cubre: RF-1, RF-4, CA-1, CA-2, CA-3, CA-10, RNF-1, RNF-2, RNF-7, RNF-9
- Depende de: ninguna
- Archivos: `src\HelpDeskWebIA.Negocio\Interfaces\Services\IAccountService.cs` (actualizar), `src\HelpDeskWebIA.Negocio\Interfaces\Services\IUsuarioActual.cs` (actualizar), `src\HelpDeskWebIA.Negocio\Common\Permisos.cs` (actualizar), `src\HelpDeskWebIA.Web\Security\AccountService.cs` (actualizar), `src\HelpDeskWebIA.Web\Security\UsuarioActual.cs` (actualizar), `tests\HelpDeskWebIA.Negocio.Tests\Common\PermisosTests.cs` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\AccountServiceTests.cs` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\UsuarioActualTests.cs` (actualizar)
- Descripción: Añadir al contexto de usuario una consulta de rol y al servicio de cuentas la operación de alta de agente. La operación debe requerir un Administrador, crear una cuenta habilitada con correo confirmado y asignarle exclusivamente el rol Agente en el servidor; debe validar duplicados y la política predeterminada de Identity, limpiar cuentas incompletas y no iniciar sesión como el agente. Esta escritura se realiza bajo la auditoría autenticada normal, sin reutilizar el alcance de exención del registro público.
- Hecho cuando:
  - [x] Un Administrador puede crear un Agente y ningún solicitante, agente o visitante puede invocar la operación desde el servicio.
  - [x] La cuenta usa nombre, correo y contraseña proporcionados, con correo confirmado y rol fijo; los errores no dejan cuentas parciales ni exponen la contraseña.
  - [x] `Agentes.Crear` existe una sola vez en el catálogo, con módulo y descripción en español.
  - [x] Tests de CA-1 a CA-3 y la consulta de roles pasan.

## T-002 · Integrar el alta de agentes en MVC
- Estado: [x] hecha
- Cubre: RF-1, RF-4, CA-1, CA-2, CA-3, CA-10, RNF-2, RNF-4, RNF-7
- Depende de: T-001
- Archivos: `src\HelpDeskWebIA.Web\Controllers\AgentesController.cs` (crear), `src\HelpDeskWebIA.Web\ViewModels\Agentes\CrearAgenteViewModel.cs` (crear), `tests\HelpDeskWebIA.Web.Tests\Security\AgentesControllerTests.cs` (crear)
- Descripción: Crear las acciones GET/POST para que el Administrador capture nombre completo, correo y contraseña inicial. Proteger ambas acciones con `Agentes.Crear` y el rol Administrador, aplicar antifalsificación, validación de servidor y Post/Redirect/Get. El formulario no debe aceptar roles ni devolver la contraseña después de la operación.
- Hecho cuando:
  - [x] Solo Administrador autenticado alcanza las acciones y los POST inválidos no llaman al servicio.
  - [x] Los POST válidos delegan el alta al servicio y muestran errores de Identity en español sin conservar secretos tras el éxito.
  - [x] Tests de autorización, validación y resultados MVC pasan.

## T-003 · Habilitar listado global y detalle según rol
- Estado: [x] hecha
- Cubre: RF-2, RF-4, CA-4, CA-5, CA-6, CA-10, RNF-2, RNF-4, RNF-6, RNF-7
- Depende de: T-001
- Archivos: `src\HelpDeskWebIA.Negocio\Interfaces\Repositories\ITicketRepository.cs` (actualizar), `src\HelpDeskWebIA.Negocio\Interfaces\Services\ITicketService.cs` (actualizar), `src\HelpDeskWebIA.Datos\Repositories\TicketRepository.cs` (actualizar), `src\HelpDeskWebIA.Negocio\Services\TicketService.cs` (actualizar), `src\HelpDeskWebIA.Negocio\Common\CodigosError.cs` (actualizar), `src\HelpDeskWebIA.Web\Controllers\TicketsController.cs` (actualizar), `tests\HelpDeskWebIA.Negocio.Tests\Services\TicketServiceTests.cs` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\TicketsControllerTests.cs` (actualizar)
- Descripción: Extender repositorio y servicio para que Administrador y Agente consulten todos los tickets con la paginación existente, y puedan abrir cualquier detalle por `UrlId`; conservar para Solicitante el filtro estricto por propietario. Aplicar autorización de rol en servicio y endpoint, usando el permiso general `Tickets.Acceder`; no añadir campos ni esquema de asignación. Mantener el orden y la normalización de páginas ya establecidos en el spec 002.
- Hecho cuando:
  - [x] Administrador y Agente reciben todas las páginas y detalles disponibles; las consultas siguen proyectando solo datos necesarios y nunca exponen el Id interno.
  - [x] Solicitante sigue viendo únicamente sus tickets y un detalle ajeno produce el mismo resultado que uno inexistente.
  - [x] Visitantes y roles no contemplados no pueden consultar tickets.
  - [x] Tests de servicio y controlador para CA-4 a CA-6 y CA-10 pasan.

## T-004 · Permitir que los agentes cambien el estado
- Estado: [x] hecha
- Cubre: RF-3, RF-4, CA-7, CA-8, CA-9, CA-10, RNF-2, RNF-4, RNF-7
- Depende de: T-001, T-003
- Archivos: `src\HelpDeskWebIA.Negocio\Interfaces\Repositories\ITicketRepository.cs` (actualizar), `src\HelpDeskWebIA.Negocio\Interfaces\Services\ITicketService.cs` (actualizar), `src\HelpDeskWebIA.Datos\Repositories\TicketRepository.cs` (actualizar), `src\HelpDeskWebIA.Negocio\Services\TicketService.cs` (actualizar), `src\HelpDeskWebIA.Web\Controllers\TicketsController.cs` (actualizar), `src\HelpDeskWebIA.Web\ViewModels\Tickets\CambiarEstadoTicketViewModel.cs` (crear), `tests\HelpDeskWebIA.Negocio.Tests\Services\TicketServiceTests.cs` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\TicketsControllerTests.cs` (actualizar)
- Descripción: Añadir la operación de cambio de estado, validando en Negocio que el actor sea Agente, que el ticket exista y que el valor pertenezca a `EstadoTicket`. El Agente puede cambiar el estado de cualquier ticket porque el alcance no incluye asignaciones; no se imponen transiciones ni se modifica el estado desde acciones de Administrador o Solicitante. El POST se protege con `Tickets.Acceder`, rol Agente y antifalsificación.
- Hecho cuando:
  - [x] Un Agente puede establecer cualquiera de los cuatro estados en cualquier ticket existente; se actualiza la auditoría normal.
  - [x] Valores enum inválidos, tickets inexistentes y actores que no sean Agente se rechazan sin escritura.
  - [x] El POST aplica autorización, antifalsificación, validación y Post/Redirect/Get.
  - [x] Tests de servicio y controlador para CA-7 a CA-10 pasan.

## T-005 · Crear las vistas y navegación para agentes y administración
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, CA-1, CA-4, CA-5, CA-7, CA-8, CA-9, RNF-4, RNF-9
- Depende de: T-002, T-003, T-004
- Archivos: `src\HelpDeskWebIA.Web\Views\Agentes\Create.cshtml` (crear), `src\HelpDeskWebIA.Web\Views\Tickets\Index.cshtml` (actualizar), `src\HelpDeskWebIA.Web\Views\Tickets\Details.cshtml` (actualizar), `src\HelpDeskWebIA.Web\Views\Shared\_Layout.cshtml` (actualizar)
- Descripción: Añadir el formulario Bootstrap de alta de agente y adaptar el listado/detalle existentes para los roles nuevos. Agentes y Administradores verán un título y acceso al listado global; solo Agentes verán el formulario de cambio de estado en el detalle, y solo Administradores verán el enlace de alta. Mantener para Solicitantes sus textos, formulario de creación y listado propio; mostrar los nombres de estado existentes, incluido “En progreso”.
- Hecho cuando:
  - [x] Las vistas permiten completar los flujos previstos sin exponer claves internas, roles manipulables ni contraseñas.
  - [x] La navegación y los controles visibles corresponden al rol y el backend mantiene las mismas restricciones.
  - [x] Las vistas Razor compilan y conservan la presentación Bootstrap existente.

## T-006 · Verificar los criterios y cerrar el spec
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, CA-1 a CA-10, RNF-1 a RNF-9
- Depende de: T-001, T-002, T-003, T-004, T-005
- Archivos: `tests\HelpDeskWebIA.Negocio.Tests\` (actualizar si falta cobertura), `tests\HelpDeskWebIA.Web.Tests\` (actualizar si falta cobertura), `specs\003-atencion-tickets\tasks.md` (actualizar estados al terminar)
- Descripción: Revisar la trazabilidad de cada requisito y criterio, cerrar huecos de pruebas dentro de la matriz de referencias autorizada y ejecutar los comandos de build, tests y formato definidos por `docs/rules.md`. No se espera migración de base de datos porque el alcance no añade ni cambia campos de persistencia.
- Hecho cuando:
  - [x] Cada RF y CA tiene pruebas apropiadas o una limitación compatible con `docs/rules.md` queda documentada.
  - [x] Build, suite de pruebas y `dotnet format --verify-no-changes` terminan correctamente.
  - [x] La verificación de endpoints confirma autorización explícita y no hay secretos en archivos versionados.
  - [x] Se actualizan `tasks.md`, `spec.md`, `docs/roadmap.md` y `docs/memory.md` para cerrar la última tarea.
