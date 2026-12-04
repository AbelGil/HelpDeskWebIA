# Spec 002: Creación, consulta y listado de tickets

- Estado: planificado
- Depende de: 001-base-login-roles

## 1. Objetivo
Permitir que un solicitante autenticado registre un ticket de soporte con asunto y descripción, y consulte sus solicitudes en un listado paginado y en una vista de detalle. Esta entrega establece los datos y permisos básicos de tickets sin incluir todavía su atención por agentes.

## 2. Alcance
### Incluye
- Crear tickets con asunto y descripción, asignados al solicitante autenticado y con estado inicial Abierto.
- Mostrar al solicitante únicamente sus propios tickets, con paginación y orden del más reciente al más antiguo.
- Consultar el detalle de un ticket propio mediante su identificador público.
- Crear la entidad, persistencia, servicios de negocio, vistas MVC y permisos generales necesarios.
- Mostrar los cuatro estados acordados, aunque en este spec solo se asigna Abierto.

### No incluye
- Asignar o tomar tickets, cambiar estados o agregar comentarios; se cubre en el spec 003.
- Crear o administrar cuentas de agentes.
- Editar o eliminar tickets después de crearlos.
- Permisos configurables por usuario, administración de permisos finos, reportes, IA, envío de correos o integraciones externas.

## 3. Usuarios y roles
- **Solicitante**: crea tickets y consulta, en el listado paginado y en detalle, únicamente los tickets que él mismo registró.
- **Agente**: en este spec no cuenta con un flujo de atención; la consulta de tickets para atender se incorpora en el spec 003.
- **Administrador**: conserva las funciones de autenticación del spec 001; no administra tickets en este spec.
- **Visitante**: no puede acceder a la creación, listado ni detalle de tickets.

## 4. Requisitos funcionales
- **RF-1** El sistema debe permitir a un usuario autenticado con rol Solicitante crear un ticket con asunto y descripción. El servidor obtiene al solicitante desde el contexto autenticado; nunca acepta un identificador de propietario enviado por el cliente.
  - **CA-1** Dado un solicitante autenticado con rol Solicitante y datos válidos, cuando envía el formulario de creación, entonces se crea un ticket asociado a ese usuario, con estado Abierto y un UrlId público, y se redirige a su detalle mediante Post/Redirect/Get.
  - **CA-2** Dado un formulario inválido, cuando se envía, entonces no se persiste un ticket y se devuelve el formulario con errores en español y los datos ingresados.
- **RF-2** El sistema debe presentar al solicitante una lista paginada de sus tickets, ordenada por fecha de creación descendente y, en caso de empate, por Id interno descendente, sin cargar la colección completa.
  - **CA-3** Dado un solicitante con más de una página de tickets, cuando consulta el listado, entonces cada página contiene como máximo 10 registros, muestra la navegación entre páginas y no incluye tickets de otros solicitantes.
  - **CA-4** Dado un solicitante sin tickets, cuando abre el listado, entonces ve un estado vacío informativo y puede iniciar la creación de un ticket.
- **RF-3** El sistema debe mostrar el detalle de un ticket existente solo a su solicitante propietario.
  - **CA-5** Dado el propietario autenticado de un ticket, cuando abre su detalle por UrlId, entonces ve asunto, descripción, estado actual y fecha de creación, sin exponer el Id interno.
  - **CA-6** Dado un usuario autenticado distinto del propietario o un UrlId inexistente, cuando solicita el detalle, entonces no obtiene los datos del ticket y recibe una respuesta no encontrada.
- **RF-4** El sistema debe definir los estados Abierto, En progreso, Resuelto y Cerrado. Al crear un ticket, su estado será Abierto; en este spec ningún usuario puede cambiarlo.
  - **CA-7** Dado un ticket recién creado, cuando se guarda, entonces su estado es Abierto y la interfaz muestra el nombre “En progreso” para el valor correspondiente del catálogo de estados.
- **RF-5** El sistema debe proteger explícitamente cada acción MVC de tickets con el permiso general `Tickets.Acceder`. Conforme al comportamiento de la semilla existente, el permiso se concede a los tres roles actuales; la capa de negocio limita en este spec el listado y el detalle a tickets cuyo propietario sea el solicitante autenticado.
  - **CA-8** Dado un visitante, cuando intenta crear, listar o consultar un ticket, entonces se le exige autenticación; dado un usuario autenticado sin rol Solicitante en este spec, cuando intenta esas acciones, entonces el servidor las deniega; dado un solicitante, cuando intenta acceder a un ticket ajeno, entonces no obtiene sus datos.

## 5. Requisitos no funcionales
- **RNF-1** Usar únicamente tecnologías, versiones, paquetes y referencias entre proyectos permitidos por `docs/rules.md`.
- **RNF-2** Mantener arquitectura por capas: entidades en Entidades, reglas de negocio y contratos en Negocio, persistencia EF Core en Datos y controladores/vistas/ViewModels en Web. Los controladores no acceden al DbContext ni a entidades desde las vistas.
- **RNF-3** Aplicar `EntidadAuditable`, auditoría UTC, borrado lógico y filtros globales conforme a `docs/rules.md`; la creación obtiene el actor desde `IUsuarioActual`.
- **RNF-4** Usar `UrlId` ULID en rutas, formularios y ViewModels. El Id entero interno no se expone.
- **RNF-5** Validar formato y longitud en ViewModels y reglas de negocio; los POST usan antifalsificación, validación de servidor y Post/Redirect/Get.
- **RNF-6** Toda consulta que pueda crecer usa paginación. El tamaño de página inicial es fijo en 10 y el orden estable es por fecha de creación descendente y, en empate, Id interno descendente.
- **RNF-7** Operaciones de persistencia asíncronas con `CancellationToken`; errores esperados siguen el patrón Result y se presentan en español.
- **RNF-8** Las pruebas usan xUnit v3 y NSubstitute y respetan la matriz de referencias de `docs/rules.md`.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| Ticket | Id | int IDENTITY | Clave primaria interna; nunca se expone en URL o interfaz. |
| Ticket | UrlId | Ulid / `CHAR(26)` | Obligatorio, único, creado por la capa de negocio. |
| Ticket | Asunto | texto | Obligatorio; longitud máxima 150 caracteres. |
| Ticket | Descripcion | texto | Obligatoria; longitud máxima 4000 caracteres. |
| Ticket | Estado | EstadoTicket | Abierto, EnProgreso, Resuelto o Cerrado; valor inicial Abierto. |
| Ticket | SolicitanteId | int | FK a Usuario; actor autenticado que creó el ticket. |
| Ticket | auditoría y borrado lógico | según reglas | Hereda `EntidadAuditable`; fechas UTC. |
| EstadoTicket | valores | enum | `Abierto`, `EnProgreso`, `Resuelto`, `Cerrado`; la interfaz presenta “En progreso”. |

## 7. Interfaces
- `TicketsController.Create` GET/POST → formulario de creación y resultado redirigido al detalle; ambas acciones requieren rol Solicitante y permiso general `Tickets.Acceder`; POST valida antifalsificación.
- `TicketsController.Index` GET → listado paginado de tickets del solicitante autenticado con rol Solicitante; número de página inválido se normaliza al rango de páginas disponible.
- `TicketsController.Details` GET → detalle por `UrlId`, limitado al rol Solicitante en este spec; propietario distinto e identificador inexistente reciben el mismo resultado no encontrado.
- `TicketService` / `ITicketService` → creación y consultas de listado paginado y detalle usando DTO/ViewModels de aplicación, sin exponer entidades a Web.
- `ITicketRepository` y su implementación en Datos → persistencia y consultas filtradas por propietario, estado de borrado y paginación.
- Vistas Razor `Views/Tickets/Create.cshtml`, `Index.cshtml` y `Details.cshtml` → interfaz en español con ViewModels específicos.
- Permiso general `Tickets.Acceder` → se incluye en el catálogo y la semilla existente lo concede a los tres roles actuales. La autorización de propiedad se aplica en Negocio; no se ofrecen permisos separados por operación ni interfaz de administración de permisos.

## 8. Criterios de aceptación
Los criterios CA-1 a CA-8 de la sección 4 son verificables mediante pruebas adecuadas en Negocio.Tests y Web.Tests, y validación de persistencia conforme a la matriz autorizada.

## 9. Casos límite y errores
- Asunto o descripción ausentes o sobre el máximo permitido: rechazar sin guardar y mostrar errores en español.
- Listado sin resultados: mostrar el estado vacío sin error.
- Número de página menor que uno: tratarlo como la primera página; número mayor que el total: mostrar la última página disponible, o la primera si no hay resultados. Orden estable por `FechaCreacion` descendente y `Id` descendente como desempate; el Id no se expone.
- UrlId malformado, inexistente, eliminado lógicamente o ajeno al solicitante: responder no encontrado sin revelar si el ticket de otra persona existe.
- Solicitud sin usuario autenticado: desafiar o redirigir al login según la configuración existente.
- Error inesperado de persistencia: procesarlo mediante el manejador global, sin mostrar detalles técnicos.

## 10. Preguntas abiertas
- Ninguna para planificar este spec. Límites recomendados: asunto 150 caracteres, descripción 4000 caracteres y página fija de 10 tickets. La matriz de `docs/rules.md` no permite que pruebas referencien Datos; validar el script de migración, sin agregar proyectos o referencias de prueba.
