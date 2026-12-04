# Defensa TP Final — Turnero Médico MVC (`TurneroMedicoMVC`)

## 1. Qué hace la aplicación

Es una aplicación web **ASP.NET Core MVC** para gestionar un **Turnero Médico**. Permite realizar el **ABM (CRUD completo)** de turnos médicos: listar todos los turnos ordenados por horario, crear un nuevo turno, editar un turno existente y eliminar un turno previa confirmación.

El dominio trabaja con tres entidades relacionadas en una base de datos relacional local (**SQLite** con **Entity Framework Core**):

- **`Doctor`** (`Id`, `Nombre`, `Especialidad`): catálogo de médicos precargados con datos semilla.
- **`Paciente`** (`Id`, `Nombre`, `Dni`): catálogo de pacientes precargados con datos semilla.
- **`Turno`** (`Id`, `Horario`, `Motivo`, `DoctorId`, `PacienteId`): entidad principal del CRUD. Tiene dos **claves foráneas** (`DoctorId` y `PacienteId`) y sus propiedades de navegación (`Doctor` y `Paciente`) para vincular un turno con su médico y su paciente.

En la base de datos hay una relación **1 a N** entre `Doctor` → `Turno` (un doctor puede tener muchos turnos, un turno pertenece a un doctor) y **1 a N** entre `Paciente` → `Turno` (un paciente puede tener muchos turnos, un turno pertenece a un paciente).

---

## 2. División del trabajo entre Javier Romano y Mateo Domínguez

| Integrante | Responsabilidad | Archivos principales |
| --- | --- | --- |
| **Javier Romano** | Base de datos, entidades, DTOs, CRUD del repositorio y vistas de listado/formularios | `Models/Doctor.cs`, `Models/Paciente.cs`, `Models/Turno.cs`, `DTOs/TurnoDtos.cs`, `Data/TurneroDbContext.cs`, `appsettings.json`, `Migrations/`, `Repositories/ITurnoRepository.cs` y `TurnoRepository.cs` (CRUD de Turno), `Views/Turnos/Index.cshtml`, `Create.cshtml`, `Edit.cshtml` |
| **Mateo Domínguez** | Catálogos y consultas de validación, Mapper, Service (reglas de negocio), Controller, vista Delete y DI en `Program.cs` | `Repositories/ITurnoRepository.cs` y `TurnoRepository.cs` (catálogos Doctor/Paciente y validaciones), `Mappers/TurnoMapper.cs`, `Services/ITurnoService.cs`, `Services/TurnoService.cs`, `Controllers/TurnosController.cs`, `Views/Turnos/Delete.cshtml`, `Program.cs` |

---

## 3. Versión, librerías y base de datos

El proyecto `TurneroMedicoMVC/TurneroMedicoMVC.csproj` usa **`net10.0`** (SDK .NET 10).

| Librería / Herramienta | Versión | Uso |
| --- | --- | --- |
| `Microsoft.EntityFrameworkCore.Sqlite` | `10.0.0` | ORM Entity Framework Core conectado a la base local SQLite (`turnero.db`). |
| `Microsoft.EntityFrameworkCore.Design` | `10.0.0` | Soporte en tiempo de diseño para generar y aplicar migraciones. |
| `dotnet-ef` (herramienta local en `dotnet-tools.json`) | `10.0.0` | Comandos `dotnet ef migrations add` y `dotnet ef database update`. |

La cadena de conexión está en `TurneroMedicoMVC/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=turnero.db"
}
```

Al aplicar la migración inicial (`InitialCreate`), Entity Framework crea `turnero.db` con las tablas `Doctores`, `Pacientes` y `Turnos`, e inserta automáticamente los datos semilla (`HasData`):
- Doctores: `Dra. Laura Gomez` (Clinica), `Dr. Carlos Perez` (Cardiologia).
- Pacientes: `Ana Torres` (DNI `35123456`), `Luis Sosa` (DNI `38987654`).

---

## 4. Mapa rápido: qué archivo abrir en la defensa

| Si te preguntan… | Abrí… | Qué señalar |
| --- | --- | --- |
| ¿Dónde se conectan todas las capas y se configura la BD? | `Program.cs` | `AddDbContext<TurneroDbContext>`, los tres `AddScoped` (Repository, Service, Mapper) y `MapControllerRoute` apuntando a `Turnos/Index`. |
| ¿Dónde está la cadena de conexión? | `appsettings.json` | Clave `ConnectionStrings:DefaultConnection` con `Data Source=turnero.db`. |
| ¿Cómo son las tablas y los datos iniciales? | `Data/TurneroDbContext.cs` | Los tres `DbSet` (`Doctores`, `Pacientes`, `Turnos`) y `OnModelCreating` con `HasData`. |
| ¿Cómo se relacionan Turno, Doctor y Paciente? | `Models/Turno.cs` | Claves foráneas `DoctorId` y `PacienteId` + propiedades de navegación `Doctor?` y `Paciente?`. |
| ¿Qué datos viajan entre las Vistas y el Controller? | `DTOs/TurnoDtos.cs` | `TurnoCreateDto`, `TurnoEditDto` y `TurnoListDto` (cada uno tiene solo lo que necesita su pantalla). |
| ¿Cómo se convierten Entidades en DTOs y viceversa? | `Mappers/TurnoMapper.cs` | Métodos `ToEntity`, `ToEditDto` y `ToListDto`. |
| ¿Dónde están las consultas SQL / EF Core? | `Repositories/TurnoRepository.cs` | Uso de `_context.Turnos`, `.Include(t => t.Doctor).Include(t => t.Paciente)`, `Add`, `Update`, `Remove`, `SaveChanges()`. |
| ¿Dónde están las reglas de negocio? | `Services/TurnoService.cs` | `CrearTurno` y `EditarTurno`: motivo obligatorio, horario no pasado, existencia de doctor/paciente y control de doble turno. |
| ¿Cómo entran las peticiones del navegador? | `Controllers/TurnosController.cs` | Acciones `Index`, `Create` (GET/POST), `Edit` (GET/POST), `Delete` (GET/POST) y `CargarListas()`. |
| ¿Cómo se muestran los datos y formularios al usuario? | `Views/Turnos/*.cshtml` | `@model` tipado con DTOs, `asp-for`, `asp-items="ViewBag.Doctores"` y `ViewBag.Error`. |

> **Consejo para el oral:** cuando te pidan explicar el proyecto entero, abrí los archivos en este orden: `Program.cs` → `TurnosController.cs` → `TurnoService.cs` → `TurnoMapper.cs` → `TurnoRepository.cs` → `TurneroDbContext.cs` → una Vista (por ejemplo `Create.cshtml`). Ese orden sigue exactamente el camino de una petición.

---

## 5. Arquitectura general: cómo fluyen las peticiones y los datos

La aplicación está separada en **capas**. Ninguna capa se saltea a la siguiente:

```text
[ Navegador del Usuario ]
         │  (1) Petición HTTP (GET o POST)
         ▼
[ ASP.NET Core Routing (Program.cs) ]
         │  (2) Decide qué Controller y qué Acción ejecutar
         ▼
[ TurnosController ]  ◄──── recibe/envía DTOs + ViewBag
         │  (3) Llama a ITurnoService
         ▼
[ TurnoService ]  ◄────►  [ TurnoMapper ] (convierte Entidad ⇄ DTO)
         │  (4) Aplica reglas de negocio y llama a ITurnoRepository
         ▼
[ TurnoRepository ]  ◄──── trabaja únicamente con Entidades (Turno, Doctor, Paciente)
         │  (5) Usa TurneroDbContext (EF Core)
         ▼
[ TurneroDbContext ]
         │  (6) Traduce LINQ / Add / Update / Remove a SQL
         ▼
[ Base de Datos SQLite (turnero.db) ]

   ─── Caminito de vuelta ───
SQLite ──► TurneroDbContext (entidades Turno) ──► TurnoRepository
  ──► TurnoService (llama a TurnoMapper para pasar a DTO)
  ──► TurnosController (elige la Vista o Redirección)
  ──► Vista Razor (.cshtml genera HTML con el DTO)
  ──► Navegador del Usuario (dibuja la página)
```

### Regla de oro de los datos en cada frontera

- **Entre Navegador y Controller:** viajan datos HTTP (formularios, query/ruta `id`) que ASP.NET Core convierte automáticamente en **DTOs** (o `int id`) mediante **Model Binding**.
- **Entre Controller y Service:** viajan **DTOs** (`TurnoCreateDto`, `TurnoEditDto`, `TurnoListDto`), listas de catálogos (`Doctor`, `Paciente` para los `<select>`) y un `string?` con el mensaje de error (`null` si salió todo bien).
- **Entre Service y Repository:** viajan **Entidades** (`Turno`, `Doctor`, `Paciente`) o primitivos (`int id`, `DateTime horario`, `bool`). El Repository **no sabe qué es un DTO**.
- **Entre Repository y Base de Datos:** `TurneroDbContext` traduce las operaciones sobre entidades en sentencias SQL (`SELECT`, `INSERT`, `UPDATE`, `DELETE`).

---

## 6. Cómo funcionan las instancias y la Inyección de Dependencias (`Program.cs`)

Una pregunta muy común en la defensa es: **«¿En qué momento se hace `new TurnoService(...)` o `new TurnoRepository(...)` si en el código nunca aparece ese `new`?»**

La respuesta es **Inyección de Dependencias (DI)** configurada en `Program.cs`:

```csharp
builder.Services.AddDbContext<TurneroDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITurnoRepository, TurnoRepository>();
builder.Services.AddScoped<ITurnoService, TurnoService>();
builder.Services.AddScoped<TurnoMapper>();
```

### Qué pasa exactamente en memoria cada vez que llega una petición HTTP

Cuando el navegador pide, por ejemplo, `GET /Turnos/Index`, ASP.NET Core abre un **Scope** (un ámbito exclusivo para esa petición) y construye el árbol de instancias automáticamente de abajo hacia arriba:

1. Necesita crear un `TurnosController`, pero su constructor pide `ITurnoService`.
2. Busca quién implementa `ITurnoService` → encuentra `TurnoService`. Su constructor pide `ITurnoRepository` y `TurnoMapper`.
3. Para `ITurnoRepository`, encuentra `TurnoRepository`. Su constructor pide `TurneroDbContext`.
4. Crea la instancia de **`TurneroDbContext`** conectada a `turnero.db`.
5. Crea la instancia de **`TurnoRepository`** pasándole ese `TurneroDbContext`.
6. Crea la instancia de **`TurnoMapper`** (no tiene dependencias).
7. Crea la instancia de **`TurnoService`** pasándole ese `TurnoRepository` y ese `TurnoMapper`.
8. Crea la instancia de **`TurnosController`** pasándole ese `TurnoService`.
9. Ejecuta el método del controlador (`Index`, `Create`, `Edit` o `Delete`).
10. Cuando termina de devolver la respuesta HTTP al navegador, ASP.NET Core **destruye el Scope** y cierra/libera `TurneroDbContext` y todas las instancias creadas para esa petición.

### Qué hace cada instancia concretamente

| Instancia | Tiempo de vida | Rol concreto durante la petición |
| --- | --- | --- |
| `TurnosController` | Por petición | Recibe la petición HTTP, carga `ViewBag` si necesita combos, delega en `_service` y decide qué Vista o `RedirectToAction` responder. |
| `TurnoService` | `Scoped` (1 por petición) | Cerebro de negocio: valida reglas (motivo, fecha futura, existencia de doctor/paciente, no doble turno), coordina `_mapper` y `_repo`. |
| `TurnoMapper` | `Scoped` (1 por petición) | Traductor puro en memoria: copia propiedades entre `Turno` y los DTOs. Nunca toca la BD ni tiene estado. |
| `TurnoRepository` | `Scoped` (1 por petición) | Encapsula EF Core: ejecuta consultas (`Include`, `OrderBy`, `Where`, `FirstOrDefault`) y persiste cambios (`Add`, `Update`, `Remove`, `SaveChanges`). |
| `TurneroDbContext` | `Scoped` (1 por petición) | Sesión con SQLite: mantiene el rastreo de entidades (*Change Tracker*) y envía el SQL real a `turnero.db`. |

> **¿Por qué `AddScoped` y no `AddSingleton`?** Porque `TurneroDbContext` no es seguro para usarse simultáneamente desde dos peticiones a la vez (*thread-safe*). Si el servicio o el repositorio fueran `Singleton`, intentarían reutilizar un `DbContext` ya cerrado o compartido entre usuarios, causando errores. Con `Scoped`, cada petición HTTP tiene su propio `DbContext`, su propio `TurnoRepository`, su propio `TurnoService` y su propio `TurnoMapper`, completamente aislados.

---

## 7. Cómo funciona `TurnoMapper` y cómo interviene en todo

### Por qué existen DTOs y un Mapper

La clase `Turno` es una **entidad de base de datos** (tiene `DoctorId`, `PacienteId`, referencias completas a `Doctor` y `Paciente`). En cambio, cada pantalla necesita datos distintos:

- **`TurnoListDto`** (para `Index.cshtml` y `Delete.cshtml`): necesita `Id`, `Horario`, `Motivo`, **`NombreDoctor`** y **`NombrePaciente`** (texto listo para mostrar, no los IDs).
- **`TurnoCreateDto`** (para `Create.cshtml`): necesita `Horario`, `Motivo`, `DoctorId`, `PacienteId`. **No tiene `Id`**, porque todavía no existe en la BD (SQLite lo autogenera).
- **`TurnoEditDto`** (para `Edit.cshtml`): necesita `Id` (para saber qué fila modificar) más `Horario`, `Motivo`, `DoctorId`, `PacienteId`.

`TurnoMapper` vive exclusivamente dentro de `TurnoService` (`private readonly TurnoMapper _mapper;`) y traduce en los dos sentidos:

| Método de `TurnoMapper` | Entrada → Salida | Cuándo interviene | Qué hace exactamente |
| --- | --- | --- | --- |
| `ToListDto(Turno)` | `Turno` → `TurnoListDto` | En `ListarTurnos()` (`Index`) y `BuscarDetalle(id)` (`Delete` GET) | Copia `Id`, `Horario`, `Motivo` y extrae `turno.Doctor.Nombre` y `turno.Paciente.Nombre` (protegiéndose de `null` con operador ternario). |
| `ToEntity(TurnoCreateDto)` | `TurnoCreateDto` → `Turno` | En `CrearTurno(dto)` (`Create` POST) | Crea un `new Turno()`, copia `Horario`, limpia espacios con `dto.Motivo.Trim()`, y copia `DoctorId` y `PacienteId`. |
| `ToEditDto(Turno)` | `Turno` → `TurnoEditDto` | En `BuscarParaEditar(id)` (`Edit` GET) | Convierte el `Turno` traído de la BD en un `TurnoEditDto` para precargar los campos del formulario de edición. |

> **Dato clave para el oral:** En `EditarTurno(TurnoEditDto dto)` no hace falta crear un `new Turno()` desde cero porque primero buscamos la entidad existente en la BD (`_repo.ObtenerPorId(dto.Id)`), que EF Core ya está rastreando, y actualizamos sus propiedades (`Horario`, `Motivo`, `DoctorId`, `PacienteId`) antes de llamar a `_repo.Actualizar(turno)`.

> **¿Cómo logra `ToListDto` obtener `NombreDoctor` y `NombrePaciente`?** Porque en `TurnoRepository`, tanto `ObtenerTodos()` como `ObtenerPorId(id)` usan `.Include(t => t.Doctor).Include(t => t.Paciente)`. Eso le dice a EF Core que haga un `JOIN` en SQL y cargue los objetos `Doctor` y `Paciente` relacionados. Sin el `.Include(...)`, `turno.Doctor` y `turno.Paciente` vendrían `null` y el nombre saldría vacío.

---

## 8. Recorrido paso a paso de todas las peticiones HTTP

### Flujo A: Listar Turnos (`GET /` o `GET /Turnos/Index`)

1. El usuario entra a `http://localhost:5xxx/`.
2. `Program.cs` aplica la ruta por defecto `"{controller=Turnos}/{action=Index}/{id?}"`, por lo que invoca `TurnosController.Index()`.
3. `TurnosController.Index()` llama a `_service.ListarTurnos()`.
4. `TurnoService.ListarTurnos()`:
   - Llama a `_repo.ObtenerTodos()`.
   - `TurnoRepository.ObtenerTodos()` ejecuta en EF Core:
     `_context.Turnos.Include(t => t.Doctor).Include(t => t.Paciente).OrderBy(t => t.Horario).ToList()`.
   - SQLite devuelve las filas unidas (`INNER JOIN`) con `Doctores` y `Pacientes`, ordenadas por fecha/hora.
   - `TurnoService` recorre esa `List<Turno>` con un `foreach`, convierte cada `Turno` a `TurnoListDto` usando `_mapper.ToListDto(t)` y devuelve `List<TurnoListDto>`.
5. `TurnosController` retorna `View(lista)`, enviando la `List<TurnoListDto>` a `Views/Turnos/Index.cshtml`.
6. Razor renderiza el HTML (si `Model.Count == 0` muestra mensaje vacío; si hay turnos, genera una fila `<tr>` por cada `TurnoListDto` con enlaces a `Edit` y `Delete` llevando `asp-route-id="@item.Id"`) y lo envía al navegador (`200 OK`).

---

### Flujo B: Mostrar Formulario de Creación (`GET /Turnos/Create`)

1. El usuario hace clic en **"Nuevo Turno"**. El navegador envía `GET /Turnos/Create`.
2. `TurnosController.Create()` (GET):
   - Llama a `CargarListas()`:
     - `_service.ListarDoctores()` → `_repo.ObtenerDoctores()` → `_context.Doctores.ToList()` → guarda `new SelectList(..., "Id", "Nombre")` en `ViewBag.Doctores`.
     - `_service.ListarPacientes()` → `_repo.ObtenerPacientes()` → `_context.Pacientes.ToList()` → guarda `new SelectList(..., "Id", "Nombre")` en `ViewBag.Pacientes`.
   - Crea un `TurnoCreateDto` inicial con `Horario = DateTime.Today.AddDays(1).AddHours(9)` (mañana a las 09:00) para que el `<input type="datetime-local">` arranque con una fecha válida y cómoda.
   - Devuelve `View(modelo)`.
3. `Views/Turnos/Create.cshtml` dibuja el `<form asp-action="Create" method="post">`:
   - Los `<select asp-for="DoctorId" asp-items="ViewBag.Doctores">` muestran los nombres de los doctores, pero envían su `Id` al hacer submit.
   - El Tag Helper `<form asp-action="Create">` inyecta automáticamente un campo oculto `__RequestVerificationToken` para protección CSRF.

---

### Flujo C: Guardar Nuevo Turno (`POST /Turnos/Create`)

1. El usuario completa fecha/horario, elige doctor, paciente y motivo, y presiona **"Guardar"**.
2. El navegador envía `POST /Turnos/Create` con los campos del formulario en el cuerpo HTTP (`Horario`, `DoctorId`, `PacienteId`, `Motivo`, `__RequestVerificationToken`).
3. ASP.NET Core:
   - Valida el token antifalsificación por `[ValidateAntiForgeryToken]`.
   - Arma automáticamente el objeto `TurnoCreateDto dto` emparejando los nombres de los inputs con las propiedades del DTO (**Model Binding**).
4. `TurnosController.Create(TurnoCreateDto dto)` llama a `string? error = _service.CrearTurno(dto)`.
5. `TurnoService.CrearTurno(dto)` ejecuta las **5 reglas de negocio en orden**:
   1. ¿`Motivo` está vacío o solo espacios? → devuelve `"El motivo es obligatorio."`.
   2. ¿`Horario < DateTime.Now`? → devuelve `"El horario del turno no puede estar en el pasado."`.
   3. ¿`!_repo.ExisteDoctor(dto.DoctorId)`? → consulta `Doctores` en BD; si no existe, devuelve `"El doctor seleccionado no existe."`.
   4. ¿`!_repo.ExistePaciente(dto.PacienteId)`? → consulta `Pacientes` en BD; si no existe, devuelve `"El paciente seleccionado no existe."`.
   5. ¿`_repo.ExisteTurnoParaDoctorEnHorario(dto.DoctorId, dto.Horario)`? → busca si ese mismo doctor ya tiene otro turno en exactamente ese `Horario`; si existe, devuelve `"Ese doctor ya tiene un turno asignado en ese horario."`.
6. **Camino si hubo error (`error != null`):**
   - `TurnosController` guarda `ViewBag.Error = error`.
   - Vuelve a ejecutar `CargarListas()` (¡fundamental! Porque `ViewBag` solo dura una petición; si no se recarga, los `<select>` quedarían vacíos).
   - Devuelve `View(dto)` mostrando el mensaje rojo y conservando lo que el usuario había escrito.
7. **Camino exitoso (`error == null`):**
   - `TurnoService` llama a `_mapper.ToEntity(dto)` para obtener un objeto `Turno`.
   - Llama a `_repo.Agregar(turno)` → `_context.Turnos.Add(turno)` + `_context.SaveChanges()` → EF Core ejecuta `INSERT INTO Turnos ...` en `turnero.db`.
   - Devuelve `null` (sin error) al Controller.
   - `TurnosController` devuelve `RedirectToAction("Index")` (`302 Found`). El navegador pide `GET /Turnos/Index` y ve el turno recién creado.

> **¿Por qué `RedirectToAction("Index")` en vez de `return View("Index")`?** Se llama patrón **PRG (Post-Redirect-Get)**: evita que si el usuario aprieta F5 (recargar), el navegador vuelva a enviar el `POST` y duplique la operación.

---

### Flujo D: Editar Turno (`GET /Turnos/Edit/{id}` y `POST /Turnos/Edit`)

**Paso 1 — Cargar el formulario (`GET /Turnos/Edit/5`):**
1. El `id` (`5`) llega desde la URL (`{controller}/{action}/{id?}`).
2. `TurnosController.Edit(5)` llama a `_service.BuscarParaEditar(5)`.
3. `TurnoService` pide `_repo.ObtenerPorId(5)`. Si devuelve `null`, el Controller retorna `NotFound()` (`404`).
4. Si existe, `_mapper.ToEditDto(turno)` devuelve el `TurnoEditDto`.
5. `TurnosController` ejecuta `CargarListas()` y retorna `View(dto)` (`Edit.cshtml`).
6. `Edit.cshtml` guarda el `Id` en `<input type="hidden" asp-for="Id" />` y preselecciona el horario, doctor, paciente y motivo actuales.

**Paso 2 — Guardar cambios (`POST /Turnos/Edit`):**
1. Llega `TurnoEditDto dto` (incluyendo el `Id` oculto).
2. `TurnosController.Edit(dto)` llama a `_service.EditarTurno(dto)`.
3. `TurnoService.EditarTurno(dto)` valida:
   - Motivo obligatorio.
   - Horario no en el pasado.
   - Que el turno con `dto.Id` todavía exista en BD (`_repo.ObtenerPorId(dto.Id)`).
   - Que el doctor y el paciente seleccionados existan.
   - Que el doctor no tenga **otro** turno en ese mismo horario: llama a `_repo.ExisteTurnoParaDoctorEnHorario(dto.DoctorId, dto.Horario, dto.Id)`.
     - **Detalle importante:** se pasa `dto.Id` como `ignorarTurnoId` para que, si el usuario solo cambió el motivo o el paciente pero mantuvo el mismo doctor y horario, **no choque consigo mismo**.
4. Si todo es válido, actualiza las propiedades de la entidad `turno`, llama a `_repo.Actualizar(turno)` → `_context.Turnos.Update(turno)` + `_context.SaveChanges()` (`UPDATE Turnos SET ... WHERE Id = ...`), y el Controller redirige a `Index`.

---

### Flujo E: Eliminar Turno (`GET /Turnos/Delete/{id}` y `POST /Turnos/Delete`)

**Paso 1 — Pantalla de confirmación (`GET /Turnos/Delete/5`):**
1. `TurnosController.Delete(5)` llama a `_service.BuscarDetalle(5)`.
2. `TurnoService` obtiene el `Turno` (con `Include` de `Doctor` y `Paciente`) y lo convierte con `_mapper.ToListDto(turno)` para mostrar los nombres reales en la confirmación.
3. Si no existe, retorna `NotFound()`. Si existe, muestra `Views/Turnos/Delete.cshtml`.

**Paso 2 — Eliminación efectiva (`POST /Turnos/Delete`):**
1. Al pulsar **"Si, eliminar"**, el formulario envía `POST /Turnos/Delete` con el `Id` oculto y el token antiforgery.
2. En C# no puede haber dos métodos llamados `Delete(int id)` con los mismos parámetros en la misma clase. Por eso el método se llama `DeleteConfirmed(int id)` y lleva el atributo `[HttpPost, ActionName("Delete")]`, indicándole a MVC que responde a la ruta `POST /Turnos/Delete`.
3. `TurnosController` llama a `_service.EliminarTurno(id)` → `_repo.ObtenerPorId(id)` → si existe, `_repo.Eliminar(turno)` → `_context.Turnos.Remove(turno)` + `_context.SaveChanges()` (`DELETE FROM Turnos WHERE Id = ...`).
4. Redirige a `Index`.

---

## 9. Resumen archivo por archivo

- **`Models/Doctor.cs`, `Paciente.cs`, `Turno.cs`** *(Javier)*: clases POCO que representan las tablas de SQLite. `Turno` vincula `Doctor` y `Paciente` mediante `DoctorId` y `PacienteId`.
- **`DTOs/TurnoDtos.cs`** *(Javier)*: objetos livianos (`TurnoCreateDto`, `TurnoEditDto`, `TurnoListDto`) diseñados para cada vista sin exponer directamente las entidades de EF Core.
- **`Data/TurneroDbContext.cs`** *(Javier)*: hereda de `DbContext`, declara los `DbSet` y carga datos semilla en `OnModelCreating`.
- **`appsettings.json`** *(Javier)*: guarda la cadena de conexión `DefaultConnection` hacia `turnero.db`.
- **`Repositories/ITurnoRepository.cs` y `TurnoRepository.cs`** *(Javier: CRUD de Turno / Mateo: catálogos y validaciones)*: única capa que toca `TurneroDbContext` y Entity Framework Core.
- **`Mappers/TurnoMapper.cs`** *(Mateo)*: convierte explícitamente entre `Turno` y los tres DTOs.
- **`Services/ITurnoService.cs` y `TurnoService.cs`** *(Mateo)*: contiene las reglas de negocio y coordina `TurnoMapper` con `ITurnoRepository`.
- **`Controllers/TurnosController.cs`** *(Mateo)*: puerta de entrada HTTP del patrón MVC; conecta Vistas con `ITurnoService`.
- **`Views/Turnos/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`** *(Javier)* y **`Delete.cshtml`** *(Mateo)*: plantillas Razor que generan el HTML usando los DTOs y `ViewBag`.
- **`Program.cs`** *(Mateo)*: arma el contenedor de dependencias (`AddDbContext`, `AddScoped`), el pipeline HTTP y la ruta por defecto `Turnos/Index`.

---

## 10. Preguntas típicas de defensa oral

1. **¿Por qué separaron el proyecto en Controller, Service, Repository y Mapper en vez de poner todo en el Controller?**
   Para respetar la separación de responsabilidades: el Controller solo maneja HTTP y vistas, el Service aplica reglas de negocio, el Mapper traduce objetos y el Repository encapsula EF Core. Si mañana cambia una validación o cambia la base de datos, solo se toca esa capa.
2. **¿Por qué no inyectar `TurneroDbContext` directamente en `TurnosController`?**
   Porque acoplaría el controlador a Entity Framework y mezclaría lógica HTTP con consultas SQL y reglas de negocio, volviendo el código difícil de mantener y probar.
3. **¿Qué problema resuelven los DTOs?**
   Evitan exponer directamente las entidades de base de datos a las vistas y permiten que cada pantalla reciba exactamente los datos que necesita (`TurnoCreateDto` sin `Id`, `TurnoListDto` con nombres ya resueltos de doctor y paciente).
4. **¿`TurnoMapper` accede a la base de datos?**
   No. Solo copia datos en memoria entre `Turno` y los DTOs. Quien accede a la base de datos es únicamente `TurnoRepository` a través de `TurneroDbContext`.
5. **¿Por qué eligieron un Mapper manual en vez de AutoMapper?**
   Porque al ser pocas propiedades, el mapeo explícito es 100% transparente, no tiene magia oculta, facilita el debug y permite ver línea por línea qué propiedad se copia a cuál.
6. **¿Para qué sirven las interfaces `ITurnoRepository` e `ITurnoService`?**
   Definen contratos. El Controller depende de `ITurnoService` (no de la clase concreta) y el Service depende de `ITurnoRepository`. Eso reduce el acoplamiento y permite cambiar implementaciones o testear con mocks sin tocar quien las consume.
7. **¿Qué hace `AddScoped` en `Program.cs` y por qué no `AddSingleton`?**
   `AddScoped` crea una instancia por cada petición HTTP y la descarta al terminar. Como el repositorio usa `TurneroDbContext` (que también es `Scoped` y no es seguro compartirlo entre hilos), todas las capas que dependen de él deben ser `Scoped`.
8. **¿Qué hace `.Include(t => t.Doctor).Include(t => t.Paciente)` en `TurnoRepository`?**
   Es *Eager Loading* en EF Core: le indica que haga un `JOIN` en SQL para traer los datos del `Doctor` y del `Paciente` junto con cada `Turno`. Sin eso, `turno.Doctor` y `turno.Paciente` serían `null` al mapear `NombreDoctor` y `NombrePaciente`.
9. **¿Cómo evitan que un mismo doctor tenga dos turnos al mismo horario?**
   Antes de guardar en `TurnoService`, se llama a `_repo.ExisteTurnoParaDoctorEnHorario(dto.DoctorId, dto.Horario)`. Si devuelve `true`, se cancela el guardado y se retorna el mensaje de error al Controller.
10. **¿Qué pasa al editar un turno si no le cambio la fecha ni el doctor? ¿Choca consigo mismo?**
    No, porque `EditarTurno` le pasa `dto.Id` como tercer parámetro (`ignorarTurnoId`) a `ExisteTurnoParaDoctorEnHorario`. En el bucle `foreach`, si el turno encontrado tiene el mismo `Id` que el turno que se está editando, lo ignora.
11. **¿Por qué en `Create` y `Edit` (POST) se llama de nuevo a `CargarListas()` cuando hay un error?**
    Porque `ViewBag` no persiste entre peticiones HTTP. Al volver a devolver la vista con el error, hay que volver a llenar `ViewBag.Doctores` y `ViewBag.Pacientes` para que los `<select>` no aparezcan vacíos.
12. **¿Qué hace `[ValidateAntiForgeryToken]` en los POST?**
    Protege contra ataques CSRF verificando que el formulario enviado realmente fue generado por nuestra aplicación mediante el token oculto que agrega Razor automáticamente en `<form asp-action="...">`.
13. **¿Por qué `DeleteConfirmed` tiene `[HttpPost, ActionName("Delete")]`?**
    Porque en C# no pueden existir dos métodos `Delete(int id)` con la misma firma en el mismo controlador. Con `ActionName("Delete")`, la URL sigue siendo `POST /Turnos/Delete` aunque el método en C# se llame `DeleteConfirmed`.
14. **¿Por qué al crear, editar o eliminar redirigen con `RedirectToAction("Index")` en vez de devolver la vista?**
    Para aplicar el patrón **PRG (Post-Redirect-Get)** y evitar que al recargar la página el navegador vuelva a reenviar el formulario `POST`.
15. **¿Dónde se ejecuta `SaveChanges()`?**
    Siempre en `TurnoRepository` (`Agregar`, `Actualizar`, `Eliminar`), porque es la única capa responsable de persistir cambios en la base de datos.
16. **¿Cómo llegan los Doctores y Pacientes precargados si no hay un CRUD de ellos?**
    En `TurneroDbContext.OnModelCreating` se definió *Data Seeding* con `.HasData(...)`. Al generar la migración (`InitialCreate`) y correr `dotnet ef database update`, EF Core insertó esos registros automáticamente en SQLite.
17. **¿Por qué usaron `string?` como retorno de `CrearTurno` y `EditarTurno`?**
    Es una forma simple y clara de comunicar validaciones desde el Service al Controller: si devuelve `null`, la operación salió bien; si devuelve un texto, ese texto es el mensaje de error que el Controller muestra en `ViewBag.Error`.
18. **¿Qué diferencia hay entre la migración y `turnero.db`?**
    La carpeta `Migrations/` guarda el historial de cambios del esquema en código C# (versionable en Git). Al ejecutar `dotnet ef database update`, EF Core aplica esas migraciones sobre el archivo real de base de datos `turnero.db`.

---

## 11. Comandos útiles para la defensa

Desde la carpeta `TurneroMedicoMVC`:

```bash
# Ver versión del SDK de .NET
dotnet --version

# Ver paquetes NuGet instalados
dotnet list package

# Compilar el proyecto
dotnet build

# Aplicar migraciones (recrea/actualiza turnero.db si hace falta)
dotnet ef database update

# Ejecutar la aplicación web
dotnet run
```
