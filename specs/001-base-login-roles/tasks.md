# Tareas · Spec 001: Base de la aplicación, login y roles

Generado: 2026-12-02 · Total: 12 tareas

## T-001 · Crear la solución y los proyectos por capas
- Estado: [x] hecha
- Cubre: RF-1, CA-1, RNF-1, RNF-8
- Depende de: ninguna
- Archivos: `HelpDeskWebIA.slnx` (actualizar), `src\HelpDeskWebIA.Web\HelpDeskWebIA.Web.csproj` (migrar y actualizar), `src\HelpDeskWebIA.Negocio\HelpDeskWebIA.Negocio.csproj` (crear), `src\HelpDeskWebIA.Datos\HelpDeskWebIA.Datos.csproj` (crear), `src\HelpDeskWebIA.Entidades\HelpDeskWebIA.Entidades.csproj` (crear), `tests\HelpDeskWebIA.Negocio.Tests\HelpDeskWebIA.Negocio.Tests.csproj` (crear), `tests\HelpDeskWebIA.Web.Tests\HelpDeskWebIA.Web.Tests.csproj` (crear), `tests\HelpDeskWebIA.Web.Tests\Architecture\SolutionArchitectureTests.cs` (crear), `Directory.Build.props` (crear), fuentes y contenido existentes del proyecto MVC (migrar sin cambios funcionales)
- Descripción: Crear los seis proyectos indicados por `docs/rules.md`, migrando el proyecto MVC existente a Web y conservando sus fuentes. Configurar referencias exclusivamente según la matriz aprobada, nullable y advertencias como errores, agregar solo paquetes permitidos y comprobar la estructura con una prueba de arquitectura.
- Hecho cuando:
  - [x] ~~Los seis proyectos aparecen en `HelpDeskWebIA.slnx` y las referencias respetan `docs/rules.md`.~~
  - [x] ~~No se agregan paquetes fuera de la lista permitida ni en proyectos no autorizados.~~
  - [x] ~~El build de la solución pasa sin errores ni advertencias nuevas.~~
  - [x] ~~Tests de CA-1 pasan.~~

## T-002 · Definir las entidades de Identity y el contexto de datos
- Estado: [x] hecha
- Cubre: RF-2, CA-2, RNF-1, RNF-3, RNF-4
- Depende de: T-001
- Archivos: `src\HelpDeskWebIA.Entidades\Usuario.cs` (crear), `src\HelpDeskWebIA.Entidades\Rol.cs` (crear), `src\HelpDeskWebIA.Entidades\Common\EntidadAuditable.cs` (crear), `src\HelpDeskWebIA.Datos\Context\HelpDeskWebIADbContext.cs` (crear), `src\HelpDeskWebIA.Datos\Configurations\UsuarioConfiguration.cs` (crear), `src\HelpDeskWebIA.Datos\Configurations\RolConfiguration.cs` (crear), `tests\HelpDeskWebIA.Negocio.Tests\Entities\IdentityEntitiesTests.cs` (crear), `src\HelpDeskWebIA.Entidades\HelpDeskWebIA.Entidades.csproj` y `src\HelpDeskWebIA.Datos\HelpDeskWebIA.Datos.csproj` (agregar paquetes aprobados)
- Descripción: Modelar `Usuario : IdentityUser<int>` y `Rol : IdentityRole<int>` con UrlId y los campos de auditoría establecidos en las reglas. Configurar el contexto Identity y las conversiones/índices necesarios para UrlId en Datos, sin exponer tipos de EF Core en Entidades o Negocio. Verificar por prueba la herencia y las propiedades de las entidades; generar el esquema/migración en T-004 y aplazar el test automatizado de esquema a T-012 para respetar las referencias permitidas.
- Hecho cuando:
  - [x] ~~Usuario y Rol tienen los campos requeridos, UrlId ULID y auditoría según `docs/rules.md`.~~
  - [x] ~~Las configuraciones mapean UrlId a `CHAR(26)` obligatorio y único.~~
  - [x] ~~El modelo compila y DbContext y configuraciones de EF Core existen solo en Datos.~~
  - [x] ~~Las pruebas de modelo verifican herencia de Identity y campos; el esquema se genera en T-004 y el test automatizado de CA-2 queda para T-012.~~

## T-003 · Implementar la auditoría y el usuario actual
- Estado: [x] hecha
- Cubre: RF-2, CA-2, RNF-3, RNF-4, RNF-7
- Depende de: T-002
- Archivos: `src\HelpDeskWebIA.Entidades\Common\IAuditable.cs` (crear), `src\HelpDeskWebIA.Entidades\Common\EntidadAuditable.cs` (actualizar), `src\HelpDeskWebIA.Entidades\Usuario.cs` y `src\HelpDeskWebIA.Entidades\Rol.cs` (actualizar), `src\HelpDeskWebIA.Negocio\Interfaces\Services\IUsuarioActual.cs` (crear), `src\HelpDeskWebIA.Web\Security\UsuarioActual.cs` (crear), `src\HelpDeskWebIA.Web\DependencyInjection.cs` (crear), `src\HelpDeskWebIA.Web\Program.cs` (actualizar), `src\HelpDeskWebIA.Datos\Interceptors\AuditoriaInterceptor.cs` y `src\HelpDeskWebIA.Datos\Interceptors\ContextoAuditoria.cs` (crear), `src\HelpDeskWebIA.Datos\Context\HelpDeskWebIADbContext.cs` (actualizar), `src\HelpDeskWebIA.Negocio\DependencyInjection.cs` y `src\HelpDeskWebIA.Datos\DependencyInjection.cs` (crear o actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\UsuarioActualTests.cs` (crear)
- Descripción: Definir `IUsuarioActual` en Negocio e implementarlo en Web a partir del contexto autenticado. Configurar el interceptor para rellenar campos de auditoría en UTC al guardar y convertir eliminaciones en borrado lógico. Las escrituras sin actor solo pueden omitir `CreadoPorId`/`ModificadoPorId` mediante alcances explícitos y limitados al arranque o al registro público, sin asignar auditoría manualmente desde servicios de negocio. Las pruebas que requieren EF Core o SQL se completan en T-012 para respetar la matriz de referencias de pruebas.
- Hecho cuando:
  - [x] ~~Las escrituras auditables actualizan los campos aplicables en UTC usando el usuario actual disponible.~~
  - [x] ~~Solo los alcances explícitos de arranque y registro público permiten actor nulo; otros guardados anónimos fallan.~~
  - [x] ~~Las eliminaciones auditables se convierten en borrado lógico.~~
  - [x] ~~Los servicios se registran mediante extensiones de DI por capa y las operaciones de E/S usan `CancellationToken`.~~
  - [x] ~~Las pruebas compatibles con las referencias permitidas pasan; las pruebas del interceptor que requieren EF/SQL se completan en T-012.~~

## T-004 · Configurar SQL Server, migraciones y Data Protection
- Estado: [x] hecha
- Cubre: RF-2, CA-2, RNF-1, RNF-2, RNF-7
- Depende de: T-002, T-003
- Archivos: `src\HelpDeskWebIA.Datos\DependencyInjection.cs` (actualizar), `src\HelpDeskWebIA.Datos\HelpDeskWebIA.Datos.csproj` y `src\HelpDeskWebIA.Web\HelpDeskWebIA.Web.csproj` (agregar paquete aprobado de herramientas de diseño), `src\HelpDeskWebIA.Negocio\Interfaces\Services\IContextoAuditoria.cs` (crear), `src\HelpDeskWebIA.Datos\Interceptors\ContextoAuditoria.cs` y `src\HelpDeskWebIA.Datos\Interceptors\AuditoriaInterceptor.cs` (actualizar para limitar las exenciones), `src\HelpDeskWebIA.Datos\Context\HelpDeskWebIADbContext.cs` y `src\HelpDeskWebIA.Datos\Configurations\UsuarioConfiguration.cs` (actualizar), `src\HelpDeskWebIA.Datos\Migrations\` (crear migraciones), `src\HelpDeskWebIA.Web\Program.cs` (actualizar), `src\HelpDeskWebIA.Web\appsettings.json` (actualizar)
- Descripción: Configurar proveedor SQL Server con `UseCompatibilityLevel(160)`, guardar las claves de Data Protection en el contexto SQL Server con `PersistKeysToDbContext` y fijar `SetApplicationName("HelpDeskWebIA")`. Leer la cadena de conexión desde configuración/variables de entorno y generar migraciones para Identity y Data Protection. Por las referencias permitidas en `rules.md`, verificar el script/esquema generado ahora y aplazar el test automatizado de esquema a T-012.
- Hecho cuando:
  - [x] ~~Las migraciones crean las tablas de Identity y Data Protection con índices y claves esperados.~~
  - [x] ~~La configuración conserva nivel de compatibilidad 160 y nombre fijo de aplicación.~~
  - [x] ~~No hay secretos de conexión versionados y la aplicación puede resolver la configuración externa.~~
  - [x] ~~El script de migración generado confirma el esquema; el test automatizado de CA-2 queda para T-012.~~

## T-005 · Provisionar roles y cuenta administradora inicial
- Estado: [x] hecha
- Cubre: RF-3, CA-3, CA-4, CA-5, RNF-6, RNF-7
- Depende de: T-004
- Archivos: `src\HelpDeskWebIA.Web\Security\IdentityInitializer.cs` (crear), `src\HelpDeskWebIA.Web\Program.cs` (actualizar), `src\HelpDeskWebIA.Web\appsettings.json` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\IdentityInitializerTests.cs` (crear)
- Descripción: Añadir inicialización idempotente para los roles Solicitante, Agente y Administrador y crear el Administrador inicial desde variables de entorno mediante ASP.NET Core Identity. Requerir la configuración solo cuando no exista un usuario con rol Administrador; si el correo está ocupado por una cuenta sin ese rol, fallar explícitamente sin elevarla. Una cuenta administradora existente conserva su contraseña y permite retirar las variables después de provisionar.
- Hecho cuando:
  - [x] ~~El primer arranque configurado crea los tres roles y una cuenta Administrador con perfil y correo configurados.~~
  - [x] ~~Los arranques posteriores no duplican cuenta, no sobrescriben contraseña y funcionan sin variables de provisión.~~
  - [x] ~~Configuración faltante/inválida o colisión de correo con cuenta no administradora detiene el arranque con error claro y sin revelar secretos.~~
  - [x] ~~Tests de CA-3, CA-4 y CA-5 pasan.~~

## T-006 · Crear el catálogo y la semilla mínima de permisos
- Estado: [x] hecha
- Cubre: RF-8, RF-10, CA-17, CA-20, RNF-7
- Depende de: T-002, T-004, T-005
- Archivos: `src\HelpDeskWebIA.Entidades\Permiso.cs` (crear), `src\HelpDeskWebIA.Entidades\RolPermiso.cs` (crear), `src\HelpDeskWebIA.Entidades\UsuarioPermiso.cs` (crear), `src\HelpDeskWebIA.Negocio\Common\Permisos.cs` (crear), `src\HelpDeskWebIA.Negocio\Interfaces\Services\IPermisoInitializer.cs` (crear), `src\HelpDeskWebIA.Datos\Configurations\PermisoConfiguration.cs` (crear), `src\HelpDeskWebIA.Datos\Configurations\RolPermisoConfiguration.cs` (crear), `src\HelpDeskWebIA.Datos\Configurations\UsuarioPermisoConfiguration.cs` (crear), `src\HelpDeskWebIA.Datos\Seeders\PermisoInitializer.cs` (crear), `src\HelpDeskWebIA.Datos\Interceptors\ContextoAuditoria.cs` (actualizar), `src\HelpDeskWebIA.Datos\Context\HelpDeskWebIADbContext.cs` (actualizar), `src\HelpDeskWebIA.Datos\DependencyInjection.cs` (actualizar), `src\HelpDeskWebIA.Datos\Migrations\` (actualizar), `src\HelpDeskWebIA.Web\Program.cs` (actualizar), `tests\HelpDeskWebIA.Negocio.Tests\Common\PermisosTests.cs` (crear; pruebas de integración de EF/SQL aplazadas a T-012)
- Descripción: Modelar el catálogo y las asignaciones de permisos conforme a las reglas, definiendo Inicio.Ver y Sesion.Cerrar como constantes con descripciones en español. Sincronizar el catálogo y otorgar ambos permisos a los tres roles de manera idempotente, sin duplicar permisos ni borrar asignaciones existentes. Ejecutar el inicializador al arranque mediante un contrato definido en Negocio e implementado en Datos.
- Hecho cuando:
  - [x] ~~El modelo contiene Permisos, RolPermisos y UsuarioPermisos con claves e índices requeridos.~~
  - [x] ~~La semilla crea o actualiza las descripciones del catálogo y asigna los dos permisos mínimos a los tres roles.~~
  - [x] ~~Ejecuciones repetidas no duplican datos ni eliminan asignaciones existentes.~~
  - [x] ~~Las pruebas compatibles de catálogo pasan; las pruebas de CA-17 y CA-20 que requieren EF/SQL quedan para T-012.~~

## T-007 · Aplicar autorización dinámica y verificación cerrada de acciones
- Estado: [x] hecha
- Cubre: RF-8, RF-9, CA-15, CA-16, CA-18, CA-19, RNF-1, RNF-6
- Depende de: T-006
- Archivos: `src\HelpDeskWebIA.Web\Security\TienePermisoAttribute.cs` (crear), `src\HelpDeskWebIA.Web\Security\PermisoRequirement.cs` (crear), `src\HelpDeskWebIA.Web\Security\PermisoHandler.cs` (crear), `src\HelpDeskWebIA.Web\Security\PermisoPolicyProvider.cs` (crear), `src\HelpDeskWebIA.Web\Security\VerificadorEndpoints.cs` (crear), `src\HelpDeskWebIA.Web\Security\UsuarioClaimsPrincipalFactory.cs` (crear), `src\HelpDeskWebIA.Negocio\Interfaces\Services\IPermisosEfectivosProvider.cs` (crear), `src\HelpDeskWebIA.Datos\Repositories\PermisosEfectivosProvider.cs` (crear), `src\HelpDeskWebIA.Datos\DependencyInjection.cs` (actualizar), `src\HelpDeskWebIA.Web\DependencyInjection.cs` (actualizar), `src\HelpDeskWebIA.Web\Program.cs` y `src\HelpDeskWebIA.Web\appsettings.json` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\AutorizacionPermisosTests.cs` (crear)
- Descripción: Implementar autorización dinámica con requirement, handler y proveedor de políticas; consultar permisos efectivos de roles y usuario mediante un contrato de Negocio implementado en Datos y cargarlos en claims `permiso` al crear/renovar la cookie. Configurar la revalidación de SecurityStamp según las reglas, FallbackPolicy y una verificación compartida que detecte al inicio acciones MVC sin `[TienePermiso]` o `[AllowAnonymous]` permitido.
- Hecho cuando:
  - [x] ~~La autorización deniega una acción cuando falta el permiso y no consulta permisos en cada petición.~~
  - [x] ~~Las cookies llevan Inicio.Ver y Sesion.Cerrar para los tres roles y observan la política de revalidación definida en `docs/rules.md`.~~
  - [x] ~~La FallbackPolicy exige autenticación y la verificación rechaza acciones sin atributo o con uso de `[AllowAnonymous]` no permitido.~~
  - [x] ~~Tests de CA-15, CA-16, CA-18 y CA-19 pasan.~~

## T-008 · Exponer autenticación mediante contrato de Negocio y adaptador Web
- Estado: [x] hecha
- Cubre: RF-5, RF-6, RF-7 (consulta del nombre), CA-10 (fallo genérico), CA-13 (bloqueo), RNF-1, RNF-7
- Depende de: T-007
- Archivos: `src\HelpDeskWebIA.Negocio\Interfaces\Services\IAccountService.cs` (crear), `src\HelpDeskWebIA.Web\Security\AccountService.cs` (crear), `src\HelpDeskWebIA.Web\Program.cs` (actualizar), `src\HelpDeskWebIA.Web\appsettings.json` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\AccountServiceTests.cs` (crear)
- Descripción: Definir el contrato de cuenta en Negocio y su adaptador en Web/Security usando ASP.NET Core Identity para iniciar/cerrar sesión y obtener el nombre completo del usuario actual. Configurar cookies, login por correo y bloqueo predeterminado de Identity; los controladores, formularios, la redirección local y antifalsificación se implementan en T-009/T-010. El contrato acepta `CancellationToken` y el adaptador lo comprueba antes y después de las llamadas Identity, que no ofrecen cancelación en vuelo.
- Hecho cuando:
  - [x] ~~`IAccountService` no expone tipos de ASP.NET Core Identity y cubre login, logout y consulta del nombre completo actual.~~
  - [x] ~~El adaptador busca por correo, solicita bloqueo ante fallos y devuelve el mismo resultado fallido para correo inexistente, credenciales incorrectas o cuenta bloqueada.~~
  - [x] ~~Identity y `IAccountService` quedan registrados; la cookie usa las rutas configuradas, `HttpOnly`, `SameSite=Lax` y `SecurePolicy=Always`.~~
  - [x] ~~El adaptador comprueba cancelación antes y después de cada llamada Identity; las APIs Identity no admiten cancelación durante la ejecución.~~
  - [x] ~~Tests del contrato y adaptador pasan; los flujos MVC de login/logout, redirección y antifalsificación se cubren en T-009/T-010.~~

## T-009 · Implementar el registro público de solicitantes
- Estado: [x] hecha
- Cubre: RF-4, RF-6, CA-6, CA-7, CA-8, CA-12, RNF-5, RNF-7
- Depende de: T-008
- Archivos: `src\HelpDeskWebIA.Negocio\Interfaces\Services\IAccountService.cs` (actualizar con `RegisterAsync` y el resultado tipado), `src\HelpDeskWebIA.Negocio\Interfaces\Services\AccountRegistrationResult.cs` (crear), `src\HelpDeskWebIA.Web\Security\AccountService.cs` (actualizar), `src\HelpDeskWebIA.Datos\Interceptors\ContextoAuditoria.cs` (actualizar para limitar altas, actualizaciones y rollback de Usuario al alcance público de registro), `src\HelpDeskWebIA.Web\Controllers\AccountController.cs` (crear con acciones de registro), `src\HelpDeskWebIA.Web\ViewModels\Account\RegisterViewModel.cs` (crear), `src\HelpDeskWebIA.Web\Views\Account\Register.cshtml` (crear), `src\HelpDeskWebIA.Web\Views\Shared\_ValidationScriptsPartial.cshtml` (crear o actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\AccountServiceTests.cs` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\AccountControllerTests.cs` (crear)
- Descripción: Crear vistas y acción MVC de registro con ViewModel para nombre completo, correo y contraseña. Validar entradas en servidor con Data Annotations y en cliente con las librerías autorizadas; el servidor asigna exclusivamente rol Solicitante, activa la cuenta e inicia sesión en éxito siguiendo Post/Redirect/Get. El controlador consume `IAccountService`; Identity permanece en el adaptador Web. El alcance de auditoría permite exclusivamente altas/actualizaciones de Usuario y el borrado lógico de rollback durante el registro público. El adaptador comprueba `CancellationToken` antes y después de llamadas de Identity, que no ofrecen cancelación en vuelo.
- Hecho cuando:
  - [x] ~~El registro válido crea un solicitante activo y lo autentica automáticamente.~~
  - [x] ~~Correo duplicado, modelo inválido o política de contraseña incumplida devuelve errores en español sin duplicar cuentas.~~
  - [x] ~~El rol nunca se toma de entrada controlada por el cliente.~~
  - [x] ~~El POST valida antifalsificación y ModelState antes de invocar el servicio.~~
  - [x] ~~Las escrituras de Identity y el rollback permanecen dentro del alcance explícito de auditoría pública.~~
  - [x] ~~Tests de CA-6, CA-7, CA-8 y CA-12 pasan.~~

## T-010 · Crear la página inicial y las vistas de acceso
- Estado: [x] hecha
- Cubre: RF-5, RF-7, RF-9, CA-11, CA-14, RNF-3, RNF-5
- Depende de: T-009
- Archivos: `src\HelpDeskWebIA.Web\Controllers\AccountController.cs` (actualizar con Login y Logout), `src\HelpDeskWebIA.Web\Controllers\HomeController.cs` (actualizar el controlador MVC existente), `src\HelpDeskWebIA.Web\ViewModels\Account\LoginViewModel.cs` (crear), `src\HelpDeskWebIA.Web\ViewModels\Home\HomeViewModel.cs` (crear), `src\HelpDeskWebIA.Web\Views\Home\Index.cshtml` (actualizar), `src\HelpDeskWebIA.Web\Views\Account\Login.cshtml` (crear), `src\HelpDeskWebIA.Web\Views\Shared\_Layout.cshtml` (actualizar), `src\HelpDeskWebIA.Web\Views\Shared\Error.cshtml` (actualizar), `tests\HelpDeskWebIA.Web.Tests\Security\AccountAccessControllerTests.cs` (crear)
- Descripción: Implementar la bienvenida con el nombre completo del usuario, acciones MVC de login/logout y las vistas de login, error y navegación necesaria. Proteger Home con Inicio.Ver y Logout con Sesion.Cerrar; aplicar `[AllowAnonymous]` únicamente a acciones de login, registro y error, y no mostrar entidades ni datos de tickets. Login solo redirige a una URL local solicitada; destinos externos caen en Home. Las pruebas web cubren los flujos de autenticación y autorización de Home.
- Hecho cuando:
  - [x] ~~Home muestra el nombre completo al usuario autenticado autorizado, sin datos de tickets.~~
  - [x] ~~Login válido aplica Post/Redirect/Get y solo vuelve a un destino local; login inválido o bloqueado muestra un mensaje genérico.~~
  - [x] ~~Logout solo se ejecuta por POST, valida antifalsificación, cierra la sesión y redirige a Login.~~
  - [x] ~~Home y Logout están protegidos por permiso; las acciones públicas son solo Login, Register y Error.~~
  - [x] ~~Las vistas de acceso y error están en español y no exponen entidades ni detalles técnicos.~~
  - [x] ~~Tests de CA-11 y CA-14 pasan.~~

## T-011 · Validar permisos de endpoints al arrancar y en pruebas web
- Estado: [x] hecha
- Cubre: RF-9, CA-18, CA-19, RNF-8
- Depende de: T-007, T-009, T-010
- Archivos: `src\HelpDeskWebIA.Web\Program.cs` (verificar el uso compartido del verificador al arrancar), `tests\HelpDeskWebIA.Web.Tests\Security\EndpointsPermisosTests.cs` (crear), `tests\HelpDeskWebIA.Web.Tests\HelpDeskWebIA.Web.Tests.csproj` (solo actualizar si las referencias existentes no bastan)
- Descripción: Ejecutar al arranque la misma clase verificadora usada en la prueba de reflexión de todos los controladores y acciones MVC. Asegurar que acciones sin atributo y `[AllowAnonymous]` fuera del allowlist fallen con mensajes que identifiquen la acción, y cubrir el comportamiento de denegación de accesos no autorizados.
- Hecho cuando:
  - [x] ~~La aplicación no completa el arranque si encuentra una acción MVC sin autorización explícita.~~
  - [x] ~~La prueba web examina todos los controladores y usa la misma clase de verificación del arranque.~~
  - [x] ~~Los casos inválidos identifican las acciones faltantes o anónimas no permitidas.~~
  - [x] ~~Tests de CA-18 y CA-19 pasan.~~

## T-012 · Completar pruebas de cuentas y verificar la definición de hecho
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-5, RF-6, RF-7, RF-8, RF-9, RF-10, CA-1 a CA-20, RNF-1 a RNF-8
- Depende de: T-001, T-002, T-003, T-004, T-005, T-006, T-007, T-008, T-009, T-010, T-011
- Archivos: `tests\HelpDeskWebIA.Negocio.Tests\` (actualizar según interfaces aplicables), `tests\HelpDeskWebIA.Web.Tests\` (actualizar según escenarios pendientes), `specs\001-base-login-roles\tasks.md` (actualizar estados al terminar)
- Descripción: Completar pruebas automatizadas para aprovisionamiento idempotente, registro, login, logout, permisos, claims, protección antifalsificación y casos de error que no hayan quedado cubiertos en tareas anteriores. Ejecutar build, suite de pruebas y `dotnet format --verify-no-changes`, corrigiendo solo defectos de este spec y revisando la definición de hecho de `docs/rules.md`.
- Hecho cuando:
  - [x] ~~Cada RF y CA está cubierto por pruebas automatizadas o su limitación verificable queda documentada en `docs/memory.md`; CA-2, CA-17 y CA-20 requieren pruebas de persistencia fuera de la matriz de referencias autorizada.~~
  - [x] ~~`dotnet build` y `dotnet test` terminan correctamente.~~
  - [x] ~~`dotnet format --verify-no-changes` termina correctamente.~~
  - [x] ~~No hay secretos de configuración en los archivos versionados y la autorización de endpoints está cerrada por defecto.~~
