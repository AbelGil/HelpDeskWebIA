# Reglas del proyecto

> Fuente de verdad técnica. Todo lo que no esté permitido aquí está prohibido.
> Solo el usuario modifica este archivo (o Claude con su confirmación explícita).
> Toda decisión que cambie este archivo se registra también en `docs/memory.md` → "Decisiones".

## 1. Stack permitido

| Área | Tecnología | Versión |
|------|-----------|---------|
| Lenguaje | C# | 14 |
| Runtime | .NET | 10 |
| Framework web | ASP.NET Core MVC (controladores + vistas Razor `.cshtml`) | 10 |
| Frontend (estilos) | Bootstrap | 5.3.x |
| Arquitectura | N capas | — |
| Base de datos | SQL Server (versión de producción por definir) | Nivel de compatibilidad 160 (SQL Server 2022) |
| ORM / acceso a datos | Entity Framework Core (con migraciones) | 10 |
| Testing | xUnit v3 | 3.x |
| Formato | `dotnet format` + `.editorconfig` | incluido en el SDK |

### Librerías aprobadas (lista cerrada)
Además del SDK de .NET 10 y ASP.NET Core, solo se permiten estos paquetes, y únicamente en el proyecto indicado. Los paquetes de Microsoft (EF Core, Identity, Data Protection) usan siempre la versión 10.x, alineada con .NET 10.

| Paquete | Proyecto | Para qué |
|---------|----------|----------|
| `Microsoft.EntityFrameworkCore.SqlServer` | Datos | Proveedor de EF Core para SQL Server |
| `Microsoft.EntityFrameworkCore.Design` | Datos / Web | Herramientas para crear migraciones |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | Datos | Almacenamiento de Identity en EF Core |
| `Microsoft.AspNetCore.DataProtection.EntityFrameworkCore` | Datos | Claves de Data Protection compartidas entre instancias, guardadas en SQL Server |
| `Microsoft.Extensions.Identity.Stores` | Entidades | Clases base `IdentityUser<int>` e `IdentityRole<int>` para `Usuario` y `Rol` |
| `xunit.v3`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` | Negocio.Tests, Web.Tests | Framework de pruebas y ejecución |
| `NSubstitute` | Negocio.Tests, Web.Tests | Simular repositorios e interfaces en las pruebas |
| Bootstrap 5.3.x (en `wwwroot/lib`) | Web | Estilos y componentes del frontend |
| jQuery, jQuery Validation, jQuery Validation Unobtrusive (en `wwwroot/lib`, los de la plantilla MVC) | Web | Solo validación en el cliente de los formularios. No se usa jQuery para nada más. |
| `Ulid` (Cysharp) | Entidades (Negocio y Datos lo usan por referencia transitiva) | Identificador público `UrlId` |

### Prohibido explícitamente
- Instalar paquetes NuGet, librerías JavaScript o CSS que no estén en la lista anterior.
- Usar un paquete aprobado en un proyecto distinto del indicado.
- Lógica de negocio en controladores o vistas.
- Acceder al `DbContext` fuera de `HelpDeskWebIA.Datos`.

## 2. Convenciones de nombres

### 2.1 Idioma (mixto)
**Regla:** lo que describe el **negocio** va en español; lo que describe la **mecánica técnica** va en inglés.

| Elemento | Idioma | Ejemplo |
|----------|--------|---------|
| Entidades y sus propiedades | Español | `Pedido`, `FechaEntrega`, `Total` |
| Booleanos del dominio | Español (prefijo `Es`/`Esta`/`Tiene`) | `EstaActivo`, `TieneDescuento` |
| Sufijos técnicos | Inglés | `PedidoService`, `IPedidoRepository`, `PedidoViewModel`, `PedidoController` |
| Verbos de métodos | Inglés + sustantivo en español | `GetPedidosPendientesAsync`, `CreatePedidoAsync`, `ExistsClienteAsync` |
| Acciones MVC | Inglés (convención de ASP.NET) | `Index`, `Details`, `Create`, `Edit`, `Delete` |
| Variables y parámetros | Español | `pedidoActual`, `totalConIva` |
| Infraestructura y utilidades | Inglés | `EmailSender`, `PagedResult<T>`, `DateTimeProvider` |

- Comentarios del código y mensajes de commit: **español**.

### 2.2 Mayúsculas (convenciones de C#)
| Elemento | Convención | Ejemplo |
|----------|-----------|---------|
| Clases, records, enums | PascalCase | `Pedido`, `EstadoPedido` |
| Interfaces | Prefijo `I` + PascalCase | `IPedidoService` |
| Métodos y propiedades | PascalCase | `CreatePedidoAsync`, `FechaEntrega` |
| Métodos asíncronos | Sufijo `Async` | `GetClienteByIdAsync` |
| Variables locales y parámetros | camelCase | `pedidoActual` |
| Campos privados | `_camelCase` | `_pedidoRepository` |
| Constantes | PascalCase | `MaxIntentos` |
| Archivos `.cs` | Igual que el tipo que contienen (un tipo por archivo) | `PedidoService.cs` |
| Tablas BD | PascalCase, plural (convención de EF Core) | `Pedidos`, `Clientes` |
| Columnas BD | Igual que la propiedad C# | `Id`, `FechaEntrega`, `EstaActivo` |
| Claves primarias | `Id`, de tipo `int` IDENTITY | `Pedidos.Id` |
| Identificador público | `UrlId` (ULID) | `Pedidos.UrlId` |
| Claves foráneas | `<Entidad>Id` | `ClienteId` |

## 3. Arquitectura en N capas

### 3.1 Proyectos de la solución
```
HelpDeskWebIA.slnx
src/
  HelpDeskWebIA.Web          → Presentación: controladores, vistas Razor, ViewModels, wwwroot (Bootstrap)
  HelpDeskWebIA.Negocio      → Lógica de negocio: servicios, interfaces de servicios e interfaces de repositorios
  HelpDeskWebIA.Datos        → Acceso a datos: DbContext, configuraciones EF Core, repositorios, migraciones
  HelpDeskWebIA.Entidades    → Entidades del dominio y enums
tests/
  HelpDeskWebIA.Negocio.Tests
  HelpDeskWebIA.Web.Tests
```

### 3.2 Dependencias permitidas (no se agrega ninguna otra referencia entre proyectos)
| Proyecto | Puede referenciar a |
|----------|---------------------|
| `HelpDeskWebIA.Entidades` | Ninguno |
| `HelpDeskWebIA.Negocio` | `Entidades` |
| `HelpDeskWebIA.Datos` | `Negocio`, `Entidades` |
| `HelpDeskWebIA.Web` | `Negocio`, `Entidades`, y `Datos` **solo** para registrar servicios en `Program.cs` |
| `HelpDeskWebIA.Negocio.Tests` | `Negocio`, `Entidades` |
| `HelpDeskWebIA.Web.Tests` | `Web`, `Negocio`, `Entidades` |

### 3.3 Reglas de capas
- La capa de negocio define las interfaces de repositorio (`IPedidoRepository`); la capa de datos las implementa.
- `DbContext`, `DbSet` y cualquier tipo de EF Core solo existen en `HelpDeskWebIA.Datos`.
- EF Core se configura con `UseCompatibilityLevel(160)` (SQL Server 2022). No se usan funciones de T-SQL de versiones posteriores hasta que se fije la versión de producción.
- Los controladores solo usan interfaces de servicio de la capa de negocio. Nunca usan repositorios ni el `DbContext`.
- Las entidades no salen hacia las vistas: el controlador las convierte en ViewModels.
- Identificadores:
  - Toda entidad que se muestre o se enlace en la interfaz tiene `Id` (`int` IDENTITY, uso interno) y `UrlId` (tipo `Ulid`).
  - En la base de datos, `UrlId` es `CHAR(26) NOT NULL` con índice único. La conversión entre `Ulid` y `string` se configura en `Configurations/` de `HelpDeskWebIA.Datos`.
  - La capa de negocio asigna `UrlId = Ulid.NewUlid()` al crear la entidad, antes de guardarla.
  - Las rutas, enlaces, formularios y ViewModels usan siempre `UrlId`. El `Id` interno nunca aparece en una vista, una URL ni un campo oculto.
  - Los controladores buscan siempre por `UrlId` (por ejemplo, `GetPedidoByUrlIdAsync`).
- Auditoría y borrado lógico:
  - Todas las entidades de negocio heredan de `EntidadAuditable` (en `HelpDeskWebIA.Entidades/Common/`), que incluye `FechaCreacion`, `CreadoPorId`, `FechaModificacion`, `ModificadoPorId`, `EstaEliminado` y `FechaEliminacion`.
  - Las fechas se guardan siempre en UTC.
  - Un interceptor de EF Core (`HelpDeskWebIA.Datos/Interceptors/AuditoriaInterceptor.cs`) rellena estos campos al guardar. El código de negocio nunca los asigna a mano.
  - El usuario actual se obtiene mediante la interfaz `IUsuarioActual`, definida en `Negocio/Interfaces/Services/` e implementada en `Web/Security/` a partir de `HttpContext`.
  - Eliminar significa `EstaEliminado = true`. El interceptor convierte cualquier `Remove` en un borrado lógico. Eliminar algo ya eliminado no produce error.
  - Un filtro global de consulta (`HasQueryFilter`) excluye los registros eliminados en todas las entidades auditables.
  - Los índices únicos de claves de negocio se filtran con `EstaEliminado = 0`, para que un registro eliminado no bloquee crear otro con la misma clave.
  - `Usuario` y `Rol` no heredan de `EntidadAuditable` (ya heredan de Identity), pero declaran los mismos campos de auditoría.
- Cada capa expone sus servicios mediante un método de extensión de registro, por ejemplo `AddNegocio()` y `AddDatos(configuration)`, que se llama en `Program.cs`.

### 3.4 Carpetas dentro de cada proyecto (organización por tipo)
```
HelpDeskWebIA.Web/
  Controllers/        PedidoController.cs
  Views/<Entidad>/    Index.cshtml, Details.cshtml, Create.cshtml, Edit.cshtml
  Views/Shared/       _Layout.cshtml, parciales compartidas
  ViewModels/<Entidad>/  PedidoViewModel.cs
  Security/           TienePermisoAttribute.cs, handler, proveedor de políticas, verificador de endpoints
  wwwroot/            css/, js/, lib/bootstrap/
  Program.cs
HelpDeskWebIA.Negocio/
  Interfaces/Services/      IPedidoService.cs
  Interfaces/Repositories/  IPedidoRepository.cs
  Services/                 PedidoService.cs
  Common/                   Result.cs, Result{T}.cs, CodigosError.cs
  DependencyInjection.cs    AddNegocio()
HelpDeskWebIA.Datos/
  Context/            HelpDeskWebIADbContext.cs
  Configurations/     PedidoConfiguration.cs (IEntityTypeConfiguration)
  Repositories/       PedidoRepository.cs
  Interceptors/       AuditoriaInterceptor.cs
  Migrations/         (generadas por EF Core)
  DependencyInjection.cs    AddDatos(configuration)
HelpDeskWebIA.Entidades/
  <Entidad>.cs        Pedido.cs
  Common/             EntidadAuditable.cs
  Enums/              EstadoPedido.cs
tests/HelpDeskWebIA.Negocio.Tests/
  Services/           PedidoServiceTests.cs
tests/HelpDeskWebIA.Web.Tests/
  Security/           EndpointsPermisosTests.cs
```
- Si un archivo nuevo no encaja en ninguna de estas carpetas, pregunta antes de crear una carpeta nueva.

### 3.5 Seguridad: autenticación, roles y permisos
**Autenticación**
- ASP.NET Core Identity con cookies. Las pantallas de login, registro y gestión son vistas MVC propias; no se usa el paquete de Identity UI (Razor Pages).
- Las tablas de Identity (`AspNetUsers`, `AspNetRoles`…) son la única excepción a la convención de nombres de tablas.
- `Usuario : IdentityUser<int>` y `Rol : IdentityRole<int>` viven en `HelpDeskWebIA.Entidades`, tienen `UrlId` como el resto de entidades y se relacionan directamente con las demás.
- `Entidades` no puede tener más dependencias que `Microsoft.Extensions.Identity.Stores` y `Ulid`. Ningún tipo de EF Core entra en ese proyecto.

**Modelo de permisos**
- Los permisos se nombran `Modulo.Accion`: `Pedidos.Ver`, `Pedidos.Crear`, `Pedidos.Editar`, `Pedidos.Eliminar`.
- El catálogo se define en código como constantes anidadas en una clase estática `Permisos` (por ejemplo `Permisos.Pedidos.Ver`), con su descripción en español. Esta es la fuente de verdad.
- Tablas propias:
  - `Permisos`: catálogo (`Id`, `Nombre` único, `Descripcion`, `Modulo`).
  - `RolPermisos`: relación muchos a muchos entre roles y permisos.
  - `UsuarioPermisos`: permisos asignados directamente a un usuario.
- Una semilla idempotente sincroniza el catálogo del código con la tabla `Permisos` al arrancar: inserta los que faltan y actualiza las descripciones. Nunca duplica ni borra asignaciones existentes.
- **Permisos efectivos** = la unión de los permisos de todos los roles del usuario y de sus permisos directos. Solo suman: no existe "denegar".
- Los permisos efectivos se cargan como claims de tipo `permiso` al iniciar sesión.
- **Actualización de permisos:** cuando cambian los permisos directos de un usuario, se actualiza su `SecurityStamp`. Cuando cambian los permisos de un rol, se actualiza el `SecurityStamp` de todos los usuarios de ese rol. El `SecurityStampValidator` revalida la cookie cada **5 minutos** (valor en `appsettings.json`) y la regenera con los permisos vigentes. Los permisos no se consultan en cada petición.

**Autorización de endpoints (cerrado por defecto)**
- Se configura una política de respaldo global (`FallbackPolicy`) que exige un usuario autenticado. Además, cada acción de cada controlador **debe** tener una de estas dos cosas:
  - `[TienePermiso(Permisos.Modulo.Accion)]`, o
  - `[AllowAnonymous]` explícito (solo para login, registro, recuperación de contraseña y la página de error).
- Una acción sin ninguno de los dos atributos se considera un error y se detecta en dos puntos:
  - **En las pruebas:** `HelpDeskWebIA.Web.Tests` recorre todos los controladores por reflexión y falla si alguna acción no tiene el atributo.
  - **Al arrancar:** `Program.cs` hace la misma comprobación y detiene la aplicación con un error que indica qué acciones faltan.
  - Ambas comprobaciones usan la misma clase de verificación, ubicada en `HelpDeskWebIA.Web/Security/`, para no duplicar la lógica.
- `[TienePermiso]` se implementa con un `IAuthorizationRequirement`, su handler y un proveedor de políticas dinámico. No se crea una política a mano para cada permiso.
- Las vistas ocultan botones y enlaces según los permisos del usuario, pero la seguridad real está siempre en el atributo del controlador.

## 4. Principios obligatorios
Todo el código debe ser **mantenible, idempotente y escalable**. Estos criterios concretan qué significa cada principio. Si una tarea no puede cumplir alguno, detente y pregunta.

### 4.1 Mantenible
- Cada clase y cada método tienen una sola responsabilidad.
- Las dependencias entre capas se inyectan por interfaces usando la inyección de dependencias nativa de ASP.NET Core. Nunca se usa `new` para crear servicios ni repositorios.
- Sin código duplicado: si una lógica aparece dos veces, se extrae.
- Sin números ni textos mágicos: se usan constantes, enums o configuración (`appsettings.json`).
- Los controladores no contienen lógica de negocio. Solo reciben la petición, llaman a la capa de negocio y devuelven la vista.
- Las vistas Razor no contienen lógica de negocio ni acceso a datos. Usan ViewModels específicos, nunca entidades de la base de datos.
- Los comentarios explican el *porqué*, no el *qué*.

### 4.2 Idempotente
- Las acciones `GET` no modifican datos.
- Los formularios `POST` usan el patrón Post/Redirect/Get y un token antifalsificación (`[ValidateAntiForgeryToken]`). Así, recargar la página o hacer doble clic no duplica la operación.
- Antes de crear un registro se comprueba si ya existe según su clave de negocio. Si existe, no se duplica.
- Las operaciones de actualización y eliminación producen el mismo resultado aunque se ejecuten varias veces. Eliminar algo que ya no existe no lanza un error.
- Los scripts de base de datos, migraciones y datos semilla se pueden ejecutar varias veces sin error ni duplicados.

### 4.3 Escalable
- La aplicación no guarda estado en memoria del servidor entre peticiones (no se usan variables estáticas mutables ni sesión en memoria para datos de negocio). Así puede ejecutarse en varias instancias.
- Toda operación de E/S (base de datos, archivos, red) es asíncrona (`async`/`await`) y acepta un `CancellationToken`.
- Todo listado que pueda crecer usa paginación. Nunca se carga una tabla completa.
- Las consultas traen solo las columnas y filas necesarias.
- La configuración se lee de `appsettings.json` y de variables de entorno, nunca escrita en el código.
- Las claves de Data Protection se guardan en SQL Server (tabla `DataProtectionKeys`, mediante `PersistKeysToDbContext`) con un nombre de aplicación fijo (`SetApplicationName("HelpDeskWebIA")`). Así todas las instancias pueden leer las cookies de autenticación y los tokens antifalsificación.

## 5. Estilo de código

### 5.1 Manejo de errores (patrón Result)
- Los servicios de negocio devuelven `Result` o `Result<T>` (clases propias, sin librería, en `HelpDeskWebIA.Negocio/Common/`) para todo error **esperado**: validaciones, entidad no encontrada, reglas de negocio incumplidas.
- `Result` contiene: `EsExito`, `Valor` (en `Result<T>`), `Error` (código) y `Mensaje` (texto en español para el usuario).
- Los códigos de error se definen como constantes o enum en `HelpDeskWebIA.Negocio/Common/`; no se escriben como texto suelto.
- Los controladores no usan `try/catch` para errores de negocio: comprueban `EsExito` y deciden qué vista, mensaje o código HTTP devolver (por ejemplo, `NotFound()` cuando no existe).
- Las excepciones se reservan para fallos **inesperados** (base de datos caída, errores de programación). No se capturan para ocultarlas: las gestiona el manejador global de ASP.NET Core (`UseExceptionHandler`), que muestra una página de error genérica.
- Nunca se muestra al usuario el detalle técnico de una excepción.

### 5.2 Validación
- **Formato de entrada** (obligatorio, longitud, rango, formato): Data Annotations en los ViewModels (`[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`…) con mensajes en español.
- Toda acción `POST` comprueba `ModelState.IsValid` antes de llamar a la capa de negocio. Si no es válido, devuelve la misma vista con el ViewModel para mostrar los errores.
- Las vistas con formularios incluyen `_ValidationScriptsPartial` para la validación en el cliente.
- **Reglas de negocio** (duplicados, existencias, estados permitidos): se validan en el servicio y se devuelven como `Result` con error. El controlador las añade a `ModelState` con `ModelState.AddModelError` para mostrarlas en la vista.
- La validación en el cliente nunca sustituye a la del servidor.
- Las entidades no llevan Data Annotations de validación: sus restricciones de base de datos se configuran en `Configurations/` con Fluent API.

### 5.3 Logs
- Solo se usa `ILogger<T>` nativo de .NET, inyectado por constructor. No se usa ninguna librería de logging externa.
- Los mensajes son estructurados, con plantillas y parámetros con nombre, nunca con interpolación: `logger.LogInformation("Pedido {UrlId} creado por {UsuarioId}", pedido.UrlId, usuarioId)`.
- Niveles:
  - `Information` para operaciones de negocio relevantes (crear, modificar, eliminar).
  - `Warning` para errores de negocio esperados que merecen seguimiento.
  - `Error` para excepciones inesperadas.
- Nunca se registran contraseñas, tokens ni datos personales sensibles.
- La salida y los niveles se configuran en `appsettings.json`.

### 5.4 Estilo de C#
Se aplica con `.editorconfig` en la raíz y `dotnet format` siempre que sea posible.
- `<Nullable>enable</Nullable>` y `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` en todos los proyectos, preferiblemente en un `Directory.Build.props` en la raíz.
- Namespaces de archivo: `namespace HelpDeskWebIA.Negocio.Services;`
- Constructores primarios para la inyección de dependencias: `public sealed class PedidoService(IPedidoRepository pedidoRepository) : IPedidoService`. Sus parámetros siguen camelCase; la convención `_camelCase` solo se aplica a los campos privados declarados explícitamente.
- `var` solo cuando el tipo es evidente en la misma línea (`var pedido = new Pedido();`).
- Clases `sealed` por defecto, salvo las diseñadas para heredarse (por ejemplo, `EntidadAuditable`).
- Métodos de 30 líneas como máximo y 4 parámetros como máximo; si se necesitan más, se usa una clase o record de parámetros.
- Llaves `{}` siempre, incluso en bloques de una línea.
- Los ViewModels son clases con `{ get; set; }`, porque el model binding de MVC lo requiere. Los valores inmutables internos usan `record`.

## 6. Comandos
- Restaurar: `dotnet restore`
- Compilar: `dotnet build`
- Ejecutar: `dotnet run --project src/HelpDeskWebIA.Web`
- Tests: `dotnet test`
- Formato: `dotnet format --verify-no-changes`

## 7. Definición de "hecho" (aplica a todas las tareas)
- [ ] El código cumple las secciones 1 a 5
- [ ] Se revisó cada criterio de la sección 4 (mantenible, idempotente, escalable)
- [ ] `dotnet build` compila sin errores ni advertencias nuevas
- [ ] Los tests de la tarea pasan
- [ ] `dotnet format --verify-no-changes` pasa sin cambios
