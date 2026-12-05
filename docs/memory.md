# Memoria del proyecto

> Claude lee este archivo al inicio de cada sesión y lo actualiza al terminar cada tarea
> o cuando el usuario toma una decisión. Las entradas nuevas van arriba en cada sección.
> Formato de fecha: AAAA-MM-DD.

## Estado actual
- Último spec completado: 003-atencion-tickets.
- Specs redactados: 002-creacion-listado-tickets y 003-atencion-tickets.
- Spec activo: ninguno; spec 003-atencion-tickets terminado.
- Última tarea completada: T-006 · Verificar los criterios y cerrar el spec. T-001 a T-009 del spec 002 y T-001 a T-006 del spec 003 completadas.

## Specs
| ID | Nombre | Estado | Tareas |
|----|--------|--------|--------|
| 001 | Base, login y roles | terminado | 12 (12 hechas, 0 pendientes) |
| 002 | Creación, listado y detalle de tickets | terminado | 9 (9 hechas, 0 pendientes) |
| 003 | Atención de tickets y alta mínima de agentes | terminado | 6 (6 hechas, 0 pendientes) |
| 004 | Atención de tickets (alcance anterior) | descartado; ID reservado | — |
| 005 | Permisos finos y detalles | descartado; ID reservado | — |

## Decisiones
<!-- Respuestas del usuario a preguntas y elecciones de diseño. Una por entrada. -->
- 2026-12-04 · [T-005] Interfaz por rol → Solicitante conserva “Mis tickets” y creación; Administrador/Agente usan el listado global, y solo Agente ve el formulario de cambio de estado; los enlaces administrativos se muestran solo a Administrador.
- 2026-12-04 · [T-004] Cambio de estado → `ITicketRepository.UpdateEstadoAsync` busca el ticket por UrlId y guarda solo si existe; negocio exige rol Agente y estado del enum, sin asignación ni reglas de transición.
- 2026-12-04 · [T-003] Consulta global → los métodos de repositorio globales comparten proyección/paginación con los filtrados por propietario; servicio permite Administrador/Agente para global y mantiene Solicitante por propiedad. `NoAutorizado` distingue al autenticado sin rol permitido.
- 2026-12-04 · [T-002] Alta MVC de agentes → ambas acciones Create exigen `Agentes.Crear` y rol Administrador; éxito y validaciones usan PRG/errores en español y no devuelven la contraseña temporal al formulario.
- 2026-12-04 · [T-001] Alta de agente → se reutiliza `AccountRegistrationResult`; el servicio comprueba el rol Administrador mediante `IUsuarioActual`, asigna únicamente Agente, no inicia sesión y no usa la exención de auditoría del registro público.
- 2026-12-04 · [spec 003] Alcance actualizado → este alcance reemplaza la definición anterior de toma/asignación y comentarios: solo listado global/detalle para Administrador y Agente, cambio de estado por Agente y alta mínima de Agente por Administrador.
- 2026-12-04 · [spec 003] Acceso a tickets → Administradores y Agentes pueden ver cualquier ticket; Solicitantes conservan la restricción de propiedad. Como no hay asignación, cualquier Agente puede cambiar el estado de cualquier ticket; Administrador y Solicitante no pueden hacerlo.
- 2026-12-04 · [spec 003] Paginación y estados → reutilizar páginas de 10, orden fecha descendente con Id interno como desempate y normalización del spec 002; reutilizar `EstadoTicket.EnProgreso` con etiqueta “En progreso”. No se agrega esquema ni migración.
- 2026-12-04 · [spec 003] Plan → seis tareas desde servicio seguro de alta y autorización hasta vistas y verificación; sin asignación, comentarios, cambio/restablecimiento de contraseña ni permisos finos.
- 2026-12-04 · [UI Bootstrap] Bootstrap 5.3 → cargar CSS y JS bundle 5.3.3 desde jsDelivr con SRI; mejorar navbar, formularios y tickets con clases Bootstrap sin modificar lógica ni autorización. Mostrar badge de estado; prioridad se omite porque el modelo de ticket no tiene ese dato. Build Web correcto, 66 pruebas pasan y `dotnet format --verify-no-changes` pasa.
- 2026-12-04 · [auditoría de arranque] Excepción sin usuario → limitarla al alcance explícito `BeginEscriturasDeArranque`; permitir `Usuario` Added/Modified porque Identity actualiza al usuario al asignar roles, mantener `Rol` solo Added y los estados de catálogo/asignaciones ya previstos. Fuera del alcance el interceptor sigue rechazando escrituras anónimas. No se modificó rules.md.
- 2026-12-04 · [T-009] Verificación final → build completo correcto; 14 pruebas de Negocio.Tests y 51 de Web.Tests pasan; `dotnet format --verify-no-changes` y script idempotente de migración pasan. No se añadieron secretos. CA-2/CA-3 no tienen prueba integrada de persistencia porque `rules.md` prohíbe referenciar Datos desde pruebas; CA-7 se cubre con enum/modelo y revisión de texto en vistas, que compilan Razor.
- 2026-12-04 · [T-008] Vistas de tickets → formularios y vistas Bootstrap en español para crear, listar y consultar; mensaje vacío, paginación, cuatro estados incluidos “En progreso” y navegación solo para solicitantes. Compilación Razor y formato pasan.
- 2026-12-04 · [T-007] MVC de tickets → acciones Create/Index/Details y ViewModels implementados con permiso + rol Solicitante, antifalsificación, PRG, validación y detalle no encontrado para UrlId malformado/ajeno/inexistente. Nueve pruebas del controlador y las dos pruebas de autorización pasan; build de Web.Tests y formato correctos.
- 2026-12-04 · [T-006] Permiso → añadido `Tickets.Acceder` al catálogo con módulo y descripción en español; la prueba confirma su única entrada y datos. La semilla compartida continúa concediendo automáticamente el catálogo según el comportamiento existente. Build, prueba enfocada y formato pasan.
- 2026-12-04 · [T-005] Servicio de tickets → validación de asunto/descripción, propiedad desde IUsuarioActual, asignación de UrlId/estado inicial, paginación de 10 con normalización de límites y resultados opacos para detalles no disponibles; DI y registro de creación completados. Nueve pruebas enfocadas, compilación y formato pasan. Se acotó también el OFFSET para valores extremos.
- 2026-12-04 · [T-004] Repositorio de tickets → se implementaron inserción, detalle y paginación con filtros del solicitante, proyección sin Id interno, orden por fecha/Id y cancelación; DI registra el contrato. La solución compila y `dotnet format --verify-no-changes` pasa. Las pruebas directas de consulta EF no se agregaron por la matriz de referencias de rules.md.
- 2026-12-04 · [T-003] Persistencia de tickets → mapeo y migración AddTickets creados con Id IDENTITY, UrlId char(26) único, límites de asunto/descripción y FK requerida con usuario; el script `dotnet ef migrations script --idempotent` incluye Tickets y sus índices. La solución compila y `dotnet format --verify-no-changes` pasa; se conservó el helper del snapshot requerido por los diseñadores de migraciones existentes.
- 2026-12-04 · [T-002] Contratos de tickets → se definieron contratos asíncronos con cancelación y propietario explícito en el repositorio, DTOs sin Id interno, página tipada y patrón `Result`/`Result<T>` exigido por rules.md. La compilación de Negocio.Tests, sus 5 pruebas y `dotnet format --verify-no-changes` pasan.
- 2026-12-04 · [T-001] Modelo de ticket → se agregó la entidad `Ticket` con `Id` interno, `UrlId`, asunto, descripción, estado predeterminado `Abierto`, `SolicitanteId` y navegación al solicitante; `EstadoTicket` enum contiene los cuatro estados acordados. Build de Negocio.Tests y 2 pruebas enfocadas pasan.
<!-- - AAAA-MM-DD · [spec 001] Pregunta → Decisión. Motivo. -->
- 2026-12-04 · [spec 002] Paginación → páginas fijas de 10, ordenar por FechaCreacion descendente y usar Id interno descendente solo como desempate estable; páginas inválidas se normalizan a la primera o última según el rango.
- 2026-12-04 · [spec 002] Permiso de tickets → conservar la semántica actual de la semilla, que concede cada permiso del catálogo a los tres roles, y combinar `Tickets.Acceder` con `[Authorize(Roles = "Solicitante")]` en las acciones de este spec; Negocio también filtra por propietario. No introducir grants por rol ni administración fina.
- 2026-12-04 · [spec 002] Pruebas de persistencia → respetar la matriz de referencias de `docs/rules.md`; generar/verificar el script idempotente y no añadir referencias de Datos a proyectos de pruebas.
- 2026-12-04 · [spec 002] Plan → nueve tareas verticales, desde entidad y migración hasta capa MVC y revisión final, para cubrir RF-1 a RF-5 y CA-1 a CA-8 sin ampliar el stack.
- 2026-12-03 · [roadmap reducido] Se conserva 001; 002 cubre creación/listado/detalle y 003 cubre atención más alta mínima de agentes. Los IDs 004 y 005 se marcan descartados y reservados para no reutilizarlos.
- 2026-12-03 · [specs 002-003] Alta mínima de agente → Administrador proporciona nombre (máximo 200), correo único confirmado sin correo de verificación y contraseña inicial suya bajo la política predeterminada de Identity; se descartan cambio obligatorio, restablecimiento y recuperación.
- 2026-12-03 · [specs 002-003] Permisos → usar permisos generales `Tickets.Acceder` y `Agentes.Crear`, aplicando propiedad/asignación y rol en negocio, sin administración de permisos finos.
- 2026-12-03 · [spec 003] Atención → tomar tickets solo si están sin asignar con asignación atómica; solo el agente asignado cambia estado y escribe comentarios; todos los comentarios son compartidos con el solicitante propietario y los agentes autorizados.
- 2026-12-03 · [spec 003] Estados → permitir al agente asignado cambiar a cualquiera de los cuatro estados acordados, sin reglas de transición ni historial separado.
- 2026-12-03 · [spec 002] Límites recomendados → asunto 150 caracteres, descripción 4000, comentarios 2000; listados de 10 por página ordenados del más nuevo al más antiguo.
- 2026-12-03 · [specs 002-003] Decisiones de alcance → solicitante ve solo sus tickets; no hay edición/borrado posterior, comentarios de solicitante, comentarios privados, archivos adjuntos, correos, IA, reportes ni integraciones.
- 2026-12-03 · [T-012] Pruebas de persistencia → mantener `docs/rules.md` sin cambios, completar las pruebas permitidas y documentar CA-2/CA-17/CA-20 como limitación pendiente por la matriz que impide referenciar Datos desde los proyectos de pruebas.
- 2026-12-03 · [T-010] ViewModels y pruebas de acceso → agregar LoginViewModel, HomeViewModel y pruebas MVC de login/logout/Home, ya que el alcance exige validar esos flujos sin exponer entidades ni Identity a los controladores.
- 2026-12-03 · [T-009] Ampliación del registro → agregar `RegisterAsync` a `IAccountService` y `AccountService`, con pruebas del adaptador, porque el controlador no debe acceder directamente a `UserManager`/`SignInManager`.
- 2026-12-03 · [T-009] Auditoría del registro → permitir también modificaciones de `Usuario` dentro del alcance explícito de registro público, porque Identity actualiza la cuenta al asignar el rol; no se habilitan guardados anónimos fuera de ese alcance.
- 2026-12-03 · [T-009] Rollback de registro → permitir borrado lógico de `Usuario` solo dentro de `BeginRegistroPublico`, para limpiar una cuenta incompleta ante fallo o cancelación.
- 2026-12-03 · [T-008] Cancelación de operaciones Identity → aceptar el límite de sus APIs; el adaptador comprobará CancellationToken antes y después de cada llamada porque Identity no permite cancelarlas durante su ejecución.
- 2026-12-03 · [T-008] Límites con T-009/T-010 → mantener este trabajo en contrato, adaptador y configuración Identity; dejar controladores, redirecciones de formulario y antifalsificación para las tareas que los nombran.
- 2026-12-03 · [T-008] Pruebas del adaptador → agregar `tests/HelpDeskWebIA.Web.Tests/Security/AccountServiceTests.cs` y registrarlo en `tasks.md`, ya que el alcance exige pruebas y no listaba archivo de pruebas.
- 2026-12-03 · [T-007] Consulta de permisos efectivos para claims → se autorizó ampliar el alcance con un contrato en Negocio, su implementación de consulta en Datos y los registros DI necesarios, ya que Web no debe acceder al DbContext.
- 2026-12-03 · [T-006] Exención de auditoría de la semilla → ampliar solo el alcance de arranque para altas/cambios de Permiso, RolPermiso y UsuarioPermiso, nunca borrados, porque la semilla corre sin actor autenticado.
- 2026-12-03 · [T-006] Cableado y pruebas de la semilla → permitir `Datos/Seeders/PermisoInitializer.cs`, cablear la ejecución en `Program.cs` mediante un contrato de Negocio y aplazar pruebas que requieren EF/SQL a T-012 por la matriz permitida.
- 2026-12-04 · [T-005] Variables del administrador inicial → `HelpDeskWebIA__AdministradorInicial__NombreCompleto`, `HelpDeskWebIA__AdministradorInicial__Correo` y `HelpDeskWebIA__AdministradorInicial__Contrasena`, para distinguir la configuración de otras aplicaciones.
- 2026-12-04 · [T-005] Detección de provisión completada → considerar concluida la provisión si ya existe cualquier usuario con rol Administrador; con variables presentes, validar el correo configurado y fallar si pertenece a una cuenta sin ese rol.
- 2026-12-03 · [T-004] Alcances de auditoría desde Web → exponer un contrato en Negocio e implementarlo en Datos, evitando que Web use tipos de Datos fuera del registro en Program.cs.
- 2026-12-03 · [T-004] Verificación de CA-2 → validar la migración generada y aplazar el test automatizado de esquema a T-012, para respetar la matriz de referencias de pruebas de rules.md.
- 2026-12-03 · [T-003] Auditoría del registro público → permitir campos de actor nulos mediante una exención explícita y limitada al registro propio, además de la exención de arranque; no habilitar guardados anónimos genéricos.
- 2026-12-03 · [T-003] Registro de dependencias Web → añadir ahora una extensión DI en Web para registrar `IHttpContextAccessor` e `IUsuarioActual`.
- 2026-12-03 · [T-003] Pruebas del interceptor → aplazar las pruebas que requieran EF Core/SQL hasta T-004 y limitar las pruebas de esta tarea a proyectos permitidos por rules.md.
- 2026-12-03 · [T-003] Escrituras de arranque sin usuario autenticado → usar una exención explícita y limitada al arranque para permitir CreadoPorId/ModificadoPorId nulos; no permitirlo en cualquier guardado anónimo.
- 2026-12-02 · [T-002] Prueba de entidades → agregar una prueba puntual en Negocio.Tests para verificar herencia de Identity y propiedades requeridas.
- 2026-12-02 · [T-002] Pruebas de CA-2 → comprobar compilación y modelo de entidades en esta tarea; posponer pruebas de esquema/migración hasta T-004, cuando se configura EF Core/SQL Server.
- 2026-12-02 · [T-001] Prueba de CA-1 → añadir una prueba de arquitectura que compruebe los proyectos de la solución y sus referencias permitidas.
- 2026-12-02 · [T-001] Proyecto MVC existente → migrarlo al nuevo proyecto `src/HelpDeskWebIA.Web` conservando su código y retirar la ruta antigua de la solución.
- 2026-12-02 · [spec 001] Página de inicio → mostrar una bienvenida sencilla con el nombre del usuario autenticado.
- 2026-12-02 · [spec 001] Redirección tras login → volver al destino local solicitado; sin destino, ir a la página de inicio.
- 2026-12-02 · [spec 001] Registro exitoso → iniciar sesión automáticamente al solicitante.
- 2026-12-02 · [spec 001] Auditoría de inicialización → CreadoPorId y ModificadoPorId pueden ser nulos únicamente en escrituras automáticas de arranque sin usuario autenticado.
- 2026-12-02 · [spec 001] Identity en capas → contrato de autenticación en Negocio e implementación adaptadora en Web/Security; Identity y cookies permanecen en Web sin acceso directo desde controladores.
- 2026-12-02 · [spec 001] Intentos fallidos de inicio → aplicar la configuración predeterminada de bloqueo de ASP.NET Core Identity.
- 2026-12-02 · [spec 001] Error de inicio de sesión → mostrar un mensaje genérico que no indique si falló el correo o la contraseña.
- 2026-12-02 · [spec 001] Perfil de administrador inicial → nombre completo, correo electrónico y contraseña.
- 2026-12-02 · [spec 001] Configuración de administrador inicial → credenciales suministradas mediante variables de entorno y no guardadas en el repositorio.
- 2026-12-02 · [spec 001] Correo de administrador inicial en cuenta existente → detener la provisión si la cuenta no tiene rol Administrador; no elevar automáticamente su privilegio.
- 2026-12-02 · [spec 001] Credenciales de administrador inicial ausentes → se requieren solo mientras no exista la cuenta administradora inicial; después pueden retirarse sin impedir el arranque.
- 2026-12-02 · [spec 001] Permisos iniciales → los tres roles reciben Inicio.Ver y Sesion.Cerrar; las demás operaciones se incorporan en specs posteriores.
- 2026-12-02 · [spec 001] Autorización mínima → 001 incluye la infraestructura de permisos necesaria para proteger logout y acciones autenticadas; 002 cubre la gestión de cuentas de agentes y la administración de permisos.
- 2026-12-02 · [spec 001] División por tamaño → separar la base con autenticación y roles (001) de la gestión de cuentas de agentes y permisos (002); las funcionalidades de tickets pasan a 003 y 004, y permisos finos a 005.
- 2026-12-02 · [spec 001] Activación de solicitantes → quedan activos inmediatamente al completar el registro y pueden iniciar sesión sin aprobación.
- 2026-12-02 · [spec 001] Política de contraseñas → usar los requisitos predeterminados de ASP.NET Core Identity.
- 2026-12-02 · [spec 001] Registro de solicitantes → solicita nombre completo, correo electrónico y contraseña.
- 2026-12-02 · [spec 001] Contraseña de agentes → el administrador define una contraseña temporal al crear o restablecer la cuenta, y se exige cambiarla en el primer ingreso posterior.
- 2026-12-02 · [spec 001] Identificador de acceso → correo electrónico y contraseña para iniciar sesión.
- 2026-12-02 · [spec 001] Recuperación de contraseña → no hay recuperación autónoma; el administrador restablece las contraseñas.
- 2026-12-02 · [HelpDeskWebIA] Restricciones adicionales → ninguna fuera de las ya definidas en docs/rules.md.
- 2026-12-02 · [HelpDeskWebIA] Integraciones externas → ninguna en la primera versión, aparte de los servicios propios de la aplicación.
- 2026-12-02 · [HelpDeskWebIA] Administrador inicial → crear una cuenta administradora inicial mediante configuración.
- 2026-12-02 · [HelpDeskWebIA] Alta de cuentas → registro público para solicitantes; un administrador crea las cuentas de agentes.
- 2026-12-02 · [HelpDeskWebIA] Exclusiones de la primera versión → sin IA dentro de la aplicación y sin reportes.
- 2026-12-02 · [HelpDeskWebIA] Asignación inicial → los agentes toman tickets que todavía no tienen asignación.
- 2026-12-02 · [HelpDeskWebIA] Orden preferido de specs → 1) estructura de capas con login y roles; 2) creación y listado paginado de tickets; 3) atención del ticket (asignación, estado y comentarios); 4) permisos finos y detalles.
- 2026-11-25 · [HelpDeskWebIA] Estados del ticket → Abierto, En progreso, Resuelto y Cerrado.
- 2026-11-25 · [HelpDeskWebIA] Campos de creación → el solicitante registra asunto y descripción.
- 2026-11-25 · [HelpDeskWebIA] Notificaciones → no enviar correos en el alcance inicial; los cambios del ticket solo se consultan dentro de la plataforma. El correo podrá definirse en un spec separado al final del roadmap. Esta decisión reemplaza las entradas anteriores sobre correo inicial.
- 2026-11-24 · [HelpDeskWebIA] Reglas del proyecto → el usuario aprobó adaptar `docs/rules.md` a la solución HelpDeskWebIA, renombrando la solución, proyectos, namespaces, rutas de ejemplo y configuración de Data Protection, y conservando stack, arquitectura por capas y dependencias permitidas.
- 2026-11-24 · [HelpDeskWebIA] Flujo básico → solicitante crea y consulta tickets; agente revisa, responde y actualiza estado; administrador gestiona usuarios y configuración.
- 2026-11-24 · [HelpDeskWebIA] Alcance inicial → funcionalidad de tickets básica.
- 2026-11-24 · [HelpDeskWebIA] Usuarios → solicitantes, agentes y administrador.
- 2026-10-31 · [rules] Stack base → C# 14, .NET 10, aplicación web con ASP.NET Core, Bootstrap 5 en el frontend.
- 2026-10-31 · [rules] Arquitectura → patrón N capas.
- 2026-10-31 · [rules] Modelo de interfaz → ASP.NET Core MVC con vistas Razor.
- 2026-10-31 · [rules] Principios obligatorios → todo el código debe ser mantenible, idempotente y escalable (criterios concretos en rules.md §4).
- 2026-10-31 · [rules] Idioma de los nombres → mixto: el negocio en español y la mecánica técnica en inglés (tabla en rules.md §2.1). Se aplican las convenciones de mayúsculas estándar de C#.
- 2026-10-31 · [rules] Comentarios y mensajes de commit → en español.
- 2026-10-31 · [rules] Base de datos → SQL Server.
- 2026-10-31 · [rules] Acceso a datos → Entity Framework Core 10 con migraciones. El `DbContext` solo vive en la capa de datos, detrás de repositorios.
- 2026-10-31 · [rules] Nombre del proyecto → ComercioWeb.
- 2026-10-31 · [rules] Estructura de capas → Web, Negocio, Datos y Entidades. Las interfaces de repositorio viven en Negocio y las implementa Datos (rules.md §3).
- 2026-10-31 · [rules] Carpetas dentro de cada proyecto → organizadas por tipo (rules.md §3.4).
- 2026-10-31 · [rules] Framework de pruebas → xUnit.
- 2026-10-31 · [rules] Simulación en pruebas → NSubstitute.
- 2026-10-31 · [rules] Nombres en la base de datos → convención por defecto de EF Core: tablas en PascalCase plural y columnas iguales a las propiedades.
- 2026-10-31 · [rules] Claves primarias → `int` IDENTITY. Las URLs visibles usan un campo `UrlId` con un ULID; el `Id` interno no se expone. ULID con la librería `Ulid` de Cysharp, guardado como `CHAR(26)` con índice único y generado en la capa de negocio (rules.md §3.3).
- 2026-10-31 · [rules] Errores esperados → patrón Result propio en la capa de negocio. Las excepciones solo se usan para fallos inesperados, con un manejador global (rules.md §5.1).
- 2026-10-31 · [rules] Validación → Data Annotations en los ViewModels con validación en el cliente (jQuery Validation de la plantilla MVC) y reglas de negocio en los servicios mediante Result (rules.md §5.2).
- 2026-10-31 · [rules] Autenticación → ASP.NET Core Identity con cookies y vistas MVC propias.
- 2026-10-31 · [rules] Autorización → roles con permisos más permisos directos por usuario (se suman, sin denegar). Tablas propias `Permisos`, `RolPermisos` y `UsuarioPermisos`. Cada endpoint exige `[TienePermiso]` o `[AllowAnonymous]` explícito, todo está cerrado por defecto (rules.md §3.5).
- 2026-10-31 · [rules] Verificación de permisos en endpoints → doble: una prueba en el nuevo proyecto `ComercioWeb.Web.Tests` y una comprobación al arrancar en `Program.cs`, ambas con la misma clase verificadora.
- 2026-10-31 · [rules] Aplicación de cambios de permisos → se actualiza el `SecurityStamp` de los usuarios afectados y la cookie se revalida cada 5 minutos (configurable).
- 2026-10-31 · [rules] `Usuario` y `Rol` → viven en Entidades y heredan de `IdentityUser<int>` e `IdentityRole<int>` (paquete `Microsoft.Extensions.Identity.Stores`).
- 2026-10-31 · [rules] Claves de Data Protection → en SQL Server mediante EF Core, para poder escalar a varias instancias.
- 2026-10-31 · [rules] Campos comunes → auditoría y borrado lógico mediante la clase base `EntidadAuditable`, un interceptor de EF Core y un filtro global. Fechas en UTC (rules.md §3.3).
- 2026-10-31 · [rules] Logs → solo `ILogger` nativo con mensajes estructurados (rules.md §5.3).
- 2026-10-31 · [rules] Versiones → la versión de SQL Server en producción aún no está definida; se usa el nivel de compatibilidad 160 (2022). xUnit v3 (paquete `xunit.v3`), Bootstrap 5.3.x y paquetes de Microsoft en 10.x.
- 2026-10-31 · [rules] Estilo de C# → nullable activado, advertencias como errores, namespaces de archivo, constructores primarios, clases sealed, métodos de máximo 30 líneas y 4 parámetros, llaves siempre (rules.md §5.4).

## Aprendizajes
- 2026-12-04 · [T-006] Verificación de spec 003 → `dotnet build` y `dotnet format --verify-no-changes` pasan; la suite completa termina con 25 pruebas de Negocio.Tests y 63 de Web.Tests aprobadas. Las pruebas de servicio/controlador cubren acceso y cambio de estado; no se añadieron pruebas integradas de consultas EF por la matriz de referencias de `rules.md`. No se generó migración porque el spec no alteró el esquema.
- 2026-12-04 · [T-005] Las alertas TempData se muestran desde el layout compartido para cubrir mensajes de alta y cambio de estado después de Post/Redirect/Get.
- 2026-12-04 · [T-004] El formulario convierte valores desconocidos del enum en error de ModelState; el servicio también valida `Enum.IsDefined` para evitar que llamadas fuera de MVC acepten estados inválidos.
- 2026-12-04 · [T-003] Las consultas EF de listado global y detalle deben conservar `AsNoTracking`, el filtro global de borrado lógico y proyección DTO sin Id interno; el alcance no requiere cambios de esquema.
- 2026-12-04 · [T-001] El alta de Agente comparte el flujo Identity de creación/asignación con el registro, pero solo el registro público requiere la exención de auditoría y autenticación automática; el alta administrativa se registra con el actor autenticado.
- 2026-12-04 · [auditoría de arranque] Identity `AddToRoleAsync` puede modificar el registro de `Usuario` después de crearlo; el scope de arranque debe permitir ese estado Modified para completar la provisión. La matriz de rules.md impide pruebas que referencien Datos: se prueba que IdentityInitializer mantiene el scope mientras ejecuta las escrituras y lo libera al terminar; la política concreta del interceptor no puede probarse directamente sin cambiar esa matriz.
<!-- Cosas descubiertas al implementar que conviene recordar: errores, trucos, limitaciones. -->
<!-- - AAAA-MM-DD · [T-003] Descripción breve. -->
- 2026-12-03 · [T-012] La suite termina con 44 pruebas aprobadas, build sin errores y `dotnet format --verify-no-changes` correcto. Se añadió cobertura de provisión idempotente del administrador; CA-2/CA-17/CA-20 quedan como verificaciones automatizadas de persistencia pendientes por la matriz permitida.
- 2026-12-03 · [T-011] La comprobación de autorización ya se ejecutaba antes de la inicialización de la aplicación en `Program.cs`; las referencias existentes del proyecto de pruebas bastaron para descubrir las acciones MVC reales sin agregar paquetes. La suite completa pasa (43), el build y `dotnet format --verify-no-changes` pasan.
- 2026-12-03 · [T-010] Los destinos de login deben validarse como locales tanto al mostrar como al procesar el formulario; las pruebas cubren rutas locales y externas, error genérico, antifalsificación, logout y permiso de Home. Build sin advertencias, suite completa pasa (41) y `dotnet format --verify-no-changes` pasa.
- 2026-12-03 · [T-009] La asignación de rol Identity actualiza el usuario y el borrado compensatorio se procesa como borrado lógico; ambos requieren el alcance público explícito. Las pruebas verifican registro, rol, activación, errores y rollback dentro de ese alcance; la prueba integrada de persistencia del interceptor queda para T-012 por la matriz de referencias.
- 2026-12-03 · [T-009] Tests focalizados pasan (16), build sin advertencias, suite completa pasa (33) y `dotnet format --verify-no-changes` pasa.
- 2026-12-04 · [T-008] Las APIs de Identity usadas para buscar usuario, iniciar y cerrar sesión no aceptan CancellationToken; el adaptador comprueba cancelación antes y después. Los tests focalizados pasan (8/8), la solución compila sin advertencias, la suite completa pasa (25/25) y `dotnet format --verify-no-changes` pasa.
- 2026-12-03 · [T-007] Las pruebas de autorización y fábrica de claims pasan; `dotnet test HelpDeskWebIA.slnx` pasó (17 pruebas), build sin advertencias y formato. La consulta EF de permisos efectivos queda pendiente de prueba integrada junto con las validaciones de persistencia aplazadas a T-012 por la matriz de referencias permitidas.
- 2026-12-03 · [T-006] Tras resolverse el bloqueo de Application Control, la prueba enfocada pasó (1/1) y `dotnet ef migrations script --idempotent` generó correctamente el esquema de Identity y permisos; también pasan build sin advertencias y formato.
- 2026-12-03 · [T-006] La validación inicial de `dotnet ef` y `dotnet test` estuvo bloqueada por Application Control (0x800711C7) al cargar ensamblados locales; reintentadas después del cambio de configuración, ambas operaciones pasaron.
- 2026-12-03 · [T-004] `dotnet-ef` requiere `Microsoft.EntityFrameworkCore.Design` tanto en Datos como en el proyecto de inicio Web; el script idempotente verifica el esquema sin conexión real a SQL Server.
- 2026-12-03 · [T-003] Un contrato `IAuditable` permite que el mismo interceptor cubra entidades de negocio, Usuario y Rol sin alterar su herencia; las pruebas que requieren proveedor EF/SQL se aplazan a T-012 para respetar las referencias permitidas.
- 2026-12-02 · [T-002] El paquete aprobado `Ulid` expone `System.Ulid`; EF Core SQL Server 10.0.0 resolvía SqlClient 6.1.1 y Pkcs vulnerable, por lo que los paquetes Microsoft aprobados quedaron en el parche 10.0.15.
- 2026-12-02 · [T-001] La plantilla xUnit del SDK instalado genera xUnit v2 y Coverlet; se fijó explícitamente `xunit.v3` 3.2.2 y se mantuvieron solo los paquetes aprobados.

## Pendientes y dudas abiertas
<!-- Preguntas que quedaron sin resolver o deuda técnica detectada. -->
- [T-012] CA-2 (validación automatizada del esquema/migración) y CA-17/CA-20 (idempotencia de la semilla y preservación de asignaciones) quedan pendientes de pruebas de persistencia: la matriz de `docs/rules.md` prohíbe que los proyectos de pruebas referencien Datos y no se autorizaron cambios a esa regla.
- Definir la versión de SQL Server en producción y, si es posterior a 2022, subir el nivel de compatibilidad en rules.md.
