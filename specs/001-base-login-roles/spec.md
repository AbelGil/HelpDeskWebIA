# Spec 001: Base de la aplicación, login y roles

- Estado: terminado
- Depende de: ninguno

## 1. Objetivo
Establecer la base por capas de HelpDeskWebIA y permitir que los solicitantes se registren y que los tres tipos de usuario inicien y cierren sesión con autenticación segura. La aplicación contará con roles, una cuenta administradora inicial provisionada mediante configuración y la autorización mínima necesaria para proteger todas las acciones MVC desde el inicio.

## 2. Alcance
### Incluye
- Crear la solución y los proyectos por capas, así como los proyectos de pruebas, de acuerdo con `docs/rules.md`.
- Configurar ASP.NET Core Identity con cookies, vistas MVC propias y persistencia en SQL Server mediante Entity Framework Core.
- Crear los roles Solicitante, Agente y Administrador de forma idempotente y provisionar la cuenta Administrador inicial desde variables de entorno.
- Permitir el registro público de solicitantes con nombre completo, correo electrónico y contraseña; activar la cuenta e iniciar sesión automáticamente al registrarse.
- Proporcionar inicio de sesión con correo y contraseña, cierre de sesión protegido y una página inicial sencilla de bienvenida.
- Implementar la infraestructura de autorización por permisos exigida en `docs/rules.md`, con los permisos mínimos Inicio.Ver y Sesion.Cerrar otorgados a los tres roles.

### No incluye
- Crear, modificar o desactivar cuentas de agentes; el alta mínima se cubre en el spec 003. El restablecimiento de contraseñas queda fuera del alcance vigente.
- Recuperación autónoma de contraseñas.
- Administración de permisos por usuarios o roles ni permisos finos; quedan fuera del alcance vigente.
- Creación, consulta o atención de tickets.
- Envío de correos, IA dentro de la aplicación, reportes o integraciones externas.

## 3. Usuarios y roles
- **Solicitante**: puede registrarse públicamente, iniciar y cerrar sesión, y acceder a la página inicial. Las funciones de tickets se detallan en specs posteriores.
- **Agente**: rol creado por el sistema; las cuentas mínimas de agentes se crearán mediante el flujo administrativo del spec 003. Una cuenta habilitada puede iniciar y cerrar sesión y acceder a la página inicial.
- **Administrador**: cuenta inicial creada desde configuración; puede iniciar y cerrar sesión y acceder a la página inicial. El alta mínima de agentes se cubre en el spec 003.
- **Visitante**: puede acceder únicamente a las pantallas públicas de inicio de sesión, registro y error.

## 4. Requisitos funcionales
- **RF-1** La solución debe contener los proyectos y referencias entre capas definidos en `docs/rules.md`, incluidos `HelpDeskWebIA.Web`, `HelpDeskWebIA.Negocio`, `HelpDeskWebIA.Datos`, `HelpDeskWebIA.Entidades`, `HelpDeskWebIA.Negocio.Tests` y `HelpDeskWebIA.Web.Tests`.
  - **CA-1** Dada una compilación de la solución, cuando se ejecuta el build, entonces todos los proyectos compilan y las referencias respetan la matriz permitida en `docs/rules.md`.
- **RF-2** El sistema debe usar `Usuario : IdentityUser<int>` y `Rol : IdentityRole<int>` en Entidades, con `UrlId` y los campos de auditoría requeridos, y persistir Identity mediante EF Core en SQL Server.
  - **CA-2** Dada la configuración de base de datos válida, cuando se aplican las migraciones, entonces existen las tablas de Identity y las tablas propias necesarias para permisos, con las claves e índices requeridos y sin tipos de EF Core fuera de Datos.
- **RF-3** El sistema debe crear de manera idempotente los roles Solicitante, Agente y Administrador y provisionar una cuenta Administrador inicial con nombre completo, correo y contraseña tomados de variables de entorno. Las variables son obligatorias solo mientras no exista la cuenta inicial; una vez creada, pueden retirarse. La provisión nunca debe asignar privilegios de Administrador a una cuenta existente que no los tenga.
  - **CA-3** Dada una configuración completa y un correo sin cuenta existente, cuando la aplicación inicia por primera vez, entonces crea los tres roles y la cuenta con rol Administrador.
  - **CA-4** Dada la cuenta inicial ya existente con rol Administrador, cuando la aplicación vuelve a iniciar, entonces no duplica la cuenta ni sobrescribe su contraseña y puede iniciar aunque las variables de provisión ya no estén configuradas.
  - **CA-5** Dada la ausencia o invalidez de la configuración obligatoria antes de crear la cuenta, o un correo configurado que ya pertenece a una cuenta sin rol Administrador, cuando la aplicación inicia, entonces detiene el arranque con un error claro y no eleva privilegios ni expone secretos.
- **RF-4** El sistema debe permitir que un visitante se registre como Solicitante usando nombre completo, correo electrónico y contraseña, sin confirmación por correo.
  - **CA-6** Dada una entrada válida con un correo no registrado, cuando el visitante completa el registro, entonces se crea una cuenta activa con rol Solicitante, se inicia su sesión y se aplica Post/Redirect/Get.
  - **CA-7** Dada una entrada inválida o un correo ya registrado, cuando se envía el formulario, entonces se muestran errores en español, no se crea una cuenta duplicada y se conserva la entrada válida para corregirla.
  - **CA-8** Dado un usuario no autenticado, cuando intenta registrarse con un rol distinto de Solicitante, entonces el servidor no permite asignar ese rol mediante datos enviados por el cliente.
- **RF-5** El sistema debe permitir iniciar sesión con correo electrónico y contraseña, y cerrar la sesión mediante una operación POST protegida contra falsificación.
  - **CA-9** Dadas credenciales válidas de una cuenta habilitada, cuando el usuario inicia sesión, entonces queda autenticado con sus permisos efectivos y se redirige al destino local solicitado; si no existe un destino local, se redirige al inicio.
  - **CA-10** Dadas credenciales inválidas o una cuenta bloqueada, cuando se intenta iniciar sesión, entonces se muestra un mensaje genérico que no revela si el correo existe ni cuál dato falló.
  - **CA-11** Dada una petición de cierre de sesión sin token antifalsificación válido, cuando llega al servidor, entonces se rechaza; con un token válido, se cierra la sesión y se redirige a la pantalla de inicio de sesión.
- **RF-6** El sistema debe aplicar la política predeterminada de contraseñas y bloqueo de acceso de ASP.NET Core Identity, sin ofrecer recuperación autónoma de contraseñas.
  - **CA-12** Dada una contraseña que no satisface la política configurada por defecto, cuando se registra la cuenta, entonces Identity rechaza la operación y la vista presenta el error correspondiente.
  - **CA-13** Dados intentos fallidos repetidos, cuando se alcanza el umbral predeterminado de Identity, entonces la cuenta se bloquea según su configuración por defecto.
- **RF-7** El sistema debe mostrar a cada usuario autenticado una página inicial sencilla de bienvenida con su nombre completo.
  - **CA-14** Dado un usuario autenticado con permiso Inicio.Ver, cuando accede a la página inicial, entonces ve su nombre completo y no se cargan ni muestran datos de tickets.
- **RF-8** El sistema debe implementar autorización dinámica por permisos según `docs/rules.md`, incluyendo el catálogo y las asignaciones mínimas Inicio.Ver y Sesion.Cerrar para los tres roles.
  - **CA-15** Dado un usuario de cualquiera de los tres roles, cuando inicia sesión, entonces sus claims de tipo `permiso` incluyen Inicio.Ver y Sesion.Cerrar.
  - **CA-16** Dada una acción de controlador protegida con `[TienePermiso]`, cuando el usuario autenticado no tiene el permiso requerido, entonces el acceso se deniega; la autorización usa el proveedor dinámico y no consulta permisos en cada petición.
  - **CA-17** Dado un cambio de catálogo o asignación ejecutado por el mecanismo de semilla, cuando se vuelve a iniciar la aplicación, entonces la sincronización no duplica permisos ni elimina asignaciones existentes.
- **RF-9** El sistema debe exigir autorización explícita en cada acción MVC: `[TienePermiso]` o `[AllowAnonymous]` únicamente para login, registro y página de error. Una verificación compartida debe ejecutarse al iniciar la aplicación y en las pruebas web.
  - **CA-18** Dada una acción MVC sin uno de los atributos permitidos, cuando se ejecuta la verificación de inicio o la prueba de reflexión, entonces la aplicación falla al iniciar o la prueba falla, identificando las acciones no protegidas.
  - **CA-19** Dada una acción con `[AllowAnonymous]` fuera de las excepciones expresamente permitidas, cuando se ejecuta la verificación, entonces se informa como acción inválida.
- **RF-10** El sistema debe registrar una semilla mínima de permisos para Inicio.Ver y Sesion.Cerrar, otorgados a los roles Solicitante, Agente y Administrador.
  - **CA-20** Dada la ejecución repetida de la semilla, cuando se sincroniza el catálogo y las asignaciones, entonces cada permiso y relación existe una sola vez y ninguna asignación existente se elimina.

## 5. Requisitos no funcionales
- **RNF-1** Usar únicamente tecnologías, versiones, paquetes y dependencias de proyecto permitidos por `docs/rules.md`.
- **RNF-2** Configurar SQL Server con `UseCompatibilityLevel(160)` y guardar las claves de Data Protection en SQL Server, con `SetApplicationName("HelpDeskWebIA")`.
- **RNF-3** Mantener `DbContext` y tipos de EF Core exclusivamente en Datos; los controladores usan interfaces de servicio de Negocio y las vistas reciben ViewModels, nunca entidades.
- **RNF-4** Mantener la auditoría definida en `docs/rules.md`; los campos de auditoría de Usuario y Rol se actualizan en UTC y no se asignan manualmente desde la lógica de negocio. En escrituras automáticas de arranque que no tienen usuario autenticado, `CreadoPorId` y `ModificadoPorId` pueden quedar nulos únicamente para esas operaciones.
- **RNF-5** Usar validación de servidor con Data Annotations en ViewModels, validación de cliente de la plantilla MVC, `[ValidateAntiForgeryToken]` en POST y Post/Redirect/Get en formularios.
- **RNF-6** Mantener credenciales y secretos fuera del repositorio y no registrarlos en logs. Los errores inesperados se procesan con el manejador global, sin mostrar detalles técnicos.
- **RNF-7** Las operaciones de E/S deben ser asíncronas y aceptar `CancellationToken`, de acuerdo con las reglas del proyecto.
- **RNF-8** Las pruebas automatizadas usan xUnit v3 y NSubstitute conforme a la ubicación aprobada para cada paquete.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| Usuario | Id | int IDENTITY | Clave interna de Identity; no se expone en vistas ni URL. |
| Usuario | UrlId | Ulid / `CHAR(26)` | Obligatorio, único, creado según `docs/rules.md`. |
| Usuario | NombreCompleto | texto | Obligatorio para solicitantes y administrador inicial. |
| Usuario | Email | Identity | Obligatorio y único; se usa como identificador de acceso. |
| Usuario | campos de auditoría | según reglas | Incluye los campos de auditoría definidos para Usuario. |
| Rol | Id | int IDENTITY | Clave interna de Identity. |
| Rol | UrlId | Ulid / `CHAR(26)` | Obligatorio y único. |
| Rol | Nombre | Identity | Roles iniciales: Solicitante, Agente y Administrador. |
| Rol | campos de auditoría | según reglas | Incluye los campos de auditoría definidos para Rol. |
| Permiso | Nombre, Descripcion, Modulo | según reglas | Catálogo en código; incluye Inicio.Ver y Sesion.Cerrar. Nombre único. |
| RolPermiso | RolId, PermisoId | relación | Asignación de permisos a roles; se conceden Inicio.Ver y Sesion.Cerrar a los tres roles. |
| UsuarioPermiso | UsuarioId, PermisoId | relación | Estructura del modelo de permisos definida por las reglas; este spec no añade permisos directos a usuarios. |
| DataProtectionKey | según EF Core Data Protection | entidad técnica | Se almacena en SQL Server para compartir claves entre instancias. |

## 7. Interfaces
- `AccountController.Login` GET/POST → formulario de acceso por correo y contraseña; credenciales fallidas muestran un mensaje genérico. GET y POST son anónimos.
- `AccountController.Register` GET/POST → registro público de solicitantes; POST valida el modelo, asigna el rol en servidor e inicia sesión automáticamente. GET y POST son anónimos.
- `AccountController.Logout` POST → cierra la sesión; protegido con `[TienePermiso(Permisos.Sesion.Cerrar)]` y antifalsificación.
- `HomeController.Index` GET → página autenticada de bienvenida; protegido con `[TienePermiso(Permisos.Inicio.Ver)]`.
- `Program.cs` → configura Identity, cookies, autorización, verificación de acciones MVC, inicialización idempotente, persistencia de claves de Data Protection y registro de capas.
- `IAccountService` en `HelpDeskWebIA.Negocio/Interfaces/Services/` → contrato para las operaciones de registro, inicio/cierre de sesión y consulta del nombre del usuario actual; su adaptador se implementa en `HelpDeskWebIA.Web/Security/` y usa ASP.NET Core Identity. Los controladores solo dependen de esta interfaz.
- Interfaces de repositorios y servicios → el resto de las operaciones se implementa en las capas correspondientes; ningún controlador accede directamente al DbContext ni a `UserManager`/`SignInManager`.

## 8. Criterios de aceptación
Los criterios verificables están definidos junto a los requisitos funcionales de la sección 4 y usan los identificadores únicos CA-1 a CA-20. Cada criterio debe convertirse en una prueba automatizada adecuada a la capa responsable.

## 9. Casos límite y errores
- Correo ya registrado: no crear duplicados y mostrar un error de validación en español.
- Modelo inválido o contraseña rechazada por la política predeterminada: no crear la cuenta y devolver el formulario con errores.
- Credenciales incorrectas o cuenta bloqueada: usar el mismo mensaje genérico de inicio de sesión.
- Configuración inicial de Administrador ausente o inválida antes de crear la cuenta: detener el arranque con un error claro, sin revelar el valor de secretos.
- El correo configurado ya pertenece a una cuenta sin rol Administrador: detener la provisión, sin asignar privilegios a esa cuenta.
- Cuenta Administrador inicial ya existente: preservar la cuenta y la contraseña existente, no duplicarla ni sobrescribirla y no exigir de nuevo las variables de provisión.
- Destino de redirección externo o no local: no redirigir fuera de la aplicación; utilizar la página de inicio.
- Error inesperado de base de datos u otro fallo técnico: propagar al manejador global y no mostrar detalles técnicos al usuario.

## 10. Preguntas abiertas
- Ninguna pendiente para redactar este spec. La versión de SQL Server de producción permanece por definir según `docs/rules.md`; se conserva el nivel de compatibilidad 160.
