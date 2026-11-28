# Customer Management API (.NET 10)

Caso de estudio para practicar conceptos que suelen aparecer en una prueba técnica: **DDD**, **Clean Architecture**, **CQRS**, **Entity Framework Core** y diseño de una API REST.

La solución implementa operaciones básicas para administrar clientes. El objetivo principal es estudiar cómo se distribuyen las responsabilidades entre capas y cómo fluye una petición desde HTTP hasta el dominio y la persistencia; no pretende ser una plantilla lista para producción.

## Tecnologías

- .NET 10 y ASP.NET Core Web API.
- Entity Framework Core 10 con SQL Server LocalDB.
- AutoMapper para algunos mapeos entre entidades y DTOs.
- Migraciones de EF Core para versionar el esquema de base de datos.

## Estructura de la solución

La solución está en `CustomerManagement/CustomerManagement.slnx` y contiene:

```text
CustomerManagement/
├── CustomerManagement.API/                 # HTTP, controllers y composición de dependencias
├── CustomerManagement.Application/         # Commands, queries, handlers, DTOs y contratos
├── CustomerManagement.Domain/              # Entidades, value objects e invariantes de negocio
└── CustomerManagement.Infraestructure/     # EF Core, DbContext, repositorio y migraciones
```

### Responsabilidades y dependencias

- **Domain** define `Customer`, sus objetos de valor (`CustomerFirstName`, `CustomerLastName`, `CustomerAge`) y las reglas de negocio. No depende de las demás capas.
- **Application** coordina los casos de uso mediante comandos, consultas y handlers. Define `ICustomerRepository`, que representa lo que necesita la aplicación sin acoplarla a EF Core.
- **Infrastructure** implementa el contrato del repositorio con `CustomerRepository` y configura `CustomerDbContext`, SQL Server y el mapeo de los objetos de valor.
- **API** expone los endpoints del controller y registra Application e Infrastructure en el contenedor de dependencias.

La dirección de las dependencias mantiene los detalles técnicos fuera del dominio: la infraestructura conoce el contrato de Application, pero Application no depende de la implementación concreta del repositorio.

## DDD aplicado en el caso

`Customer` es la entidad principal del dominio y hereda un `Id` de `Base`. Los datos que tienen reglas propias se representan con objetos de valor: nombre, apellido y edad. La entidad valida sus argumentos y mantiene las reglas del número de documento al crear o actualizar un cliente.

El contexto de EF Core configura esos objetos como tipos propios (`OwnsOne`): se persisten en columnas de la tabla `Customers`, no como entidades con tablas separadas. También existe un índice único compuesto por `DocType` y `DocNumber`, para impedir duplicados del mismo documento y tipo.

## CQRS: flujo y alcance

CQRS separa las operaciones que **cambian estado** de las que **consultan estado**. En este proyecto la separación es explícita mediante records y handlers; no se utiliza MediatR ni un bus de mensajes. El controller invoca directamente el handler correspondiente.

### Commands (escrituras)

1. El controller recibe el cuerpo HTTP y crea el command correspondiente.
2. El handler coordina el caso de uso y usa `ICustomerRepository` para consultar o persistir.
3. En creación se construye la entidad y sus objetos de valor; en actualización se recupera la entidad existente y se llama a `Customer.Update(...)`.
4. La respuesta se proyecta a un DTO y vuelve al controller.

Commands actuales: `CommandCreateCustomer`, `CommandUpdateCustomer` y `CommandDeleteCustomer`.

### Queries (lecturas)

1. El controller crea una query con los criterios necesarios (por ejemplo, el `Id`).
2. El query handler pide los datos al repositorio.
3. El handler transforma el resultado en DTO de respuesta, sin pedirle a la entidad que cambie su estado.

Queries actuales: `QueryGetAllCustomers` y `QueryGetCustomerById`.

**Alcance actual:** CQRS está aplicado a nivel de modelo de aplicación y de handlers, pero las lecturas y escrituras comparten el mismo `ICustomerRepository`, `DbContext` y base de datos. No hay bases de datos separadas, modelos de lectura especializados ni mensajería asíncrona; esos elementos no son requisitos para practicar la separación básica de CQRS.

AutoMapper se usa para la proyección desde `Customer` hacia DTOs y para construir la entidad al crear. La actualización invoca el método de dominio para conservar las invariantes. Los DTOs son los contratos de entrada/salida de la aplicación y evitan exponer directamente la entidad como respuesta HTTP.

## Requisitos previos

En Windows instala o verifica:

1. **.NET 10 SDK** (`dotnet --version`).
2. **SQL Server Express LocalDB**, con la instancia `MSSQLLocalDB` disponible. Puedes comprobarla con `sqllocaldb info MSSQLLocalDB` y arrancarla con `sqllocaldb start MSSQLLocalDB` si está detenida.
3. La herramienta de línea de comandos `dotnet-ef` compatible con la versión de EF Core del proyecto, si aún no la tienes instalada. La migración inicial ya está incluida en el repositorio.

## Preparar la base de datos local

La aplicación está configurada en `CustomerManagement.API/appsettings.json` para usar SQL Server LocalDB y adjuntar un archivo `.mdf` bajo `CustomerManagement.API/App_Data`. La ruta del archivo es absoluta y corresponde al entorno donde se creó originalmente el proyecto; **ajústala a la ruta local de tu clon antes de ejecutar la aplicación o las migraciones**. Conserva el nombre de la conexión `DbConnectionString` y apunta `AttachDbFilename` a `CustomerManagement.API/App_Data/CustomerManagement.mdf` dentro de tu copia del repositorio.

Pasos desde PowerShell:

```powershell
cd .\CustomerManagement

# Restaurar dependencias de la solución
dotnet restore .\CustomerManagement.slnx

# Comprobar/arrancar LocalDB (el segundo comando es opcional si ya está iniciada)
sqllocaldb info MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

Si `dotnet-ef` no está disponible como comando, instala la herramienta global con una versión compatible con EF Core 10 (la versión del paquete `Microsoft.EntityFrameworkCore.Design` del proyecto):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

Si ya tienes instalada otra versión global, actualízala en lugar de instalarla de nuevo:

```powershell
dotnet tool update --global dotnet-ef --version 10.0.15
```

Desde la carpeta `CustomerManagement`, aplica la migración existente para crear/actualizar el esquema de la base de datos:

```powershell
dotnet ef database update --project .\CustomerManagement.Infraestructure\CustomerManagement.Infraestructure.csproj --startup-project .\CustomerManagement.API\CustomerManagement.API.csproj
```

EF Core obtiene la conexión desde el proyecto de inicio (API) y aplica las migraciones pendientes. `InitialCreate` crea la tabla `Customers`, las columnas de los value objects y el índice único para tipo y número de documento. No es necesario crear manualmente las tablas ni volver a generar `InitialCreate` al clonar el repositorio.

Como esta configuración utiliza `AttachDbFilename`, el archivo MDF indicado en la cadena de conexión debe existir y ser accesible para LocalDB. Si el MDF está incluido en tu copia, ajusta la ruta y ejecuta `database update`. Si no tienes el archivo, puedes crear una base vacía llamada `CustomerManagement` en la instancia `(localdb)\\MSSQLLocalDB` usando SQL Server Management Studio y cambiar temporalmente la cadena de conexión a `Server=(localdb)\\MSSQLLocalDB;Database=CustomerManagement;Integrated Security=True;TrustServerCertificate=True`. Después ejecuta el mismo comando `database update`; EF Core crea las tablas aplicando `InitialCreate`. Esta segunda opción deja que LocalDB almacene los archivos de la base en su ubicación predeterminada.

Para revisar qué migraciones conoce EF Core:

```powershell
dotnet ef migrations list --project .\CustomerManagement.Infraestructure\CustomerManagement.Infraestructure.csproj --startup-project .\CustomerManagement.API\CustomerManagement.API.csproj
```

Cuando cambie el modelo y quieras versionar el nuevo esquema, desde esa misma carpeta crea una migración y luego aplícala:

```powershell
dotnet ef migrations add NombreDescriptivo --project .\CustomerManagement.Infraestructure\CustomerManagement.Infraestructure.csproj --startup-project .\CustomerManagement.API\CustomerManagement.API.csproj --output-dir Migrations

dotnet ef database update --project .\CustomerManagement.Infraestructure\CustomerManagement.Infraestructure.csproj --startup-project .\CustomerManagement.API\CustomerManagement.API.csproj
```

Una migración registra los cambios del esquema; `database update` los aplica a la base configurada. En un entorno compartido, revisa el código generado antes de aplicar cambios y no borres migraciones que ya hayan sido aplicadas por otros entornos.

## Ejecutar la API

Desde `CustomerManagement`:

```powershell
dotnet run --project .\CustomerManagement.API\CustomerManagement.API.csproj --launch-profile http
```

El perfil HTTP está configurado en `http://localhost:5256`. La colección de ejemplos para Visual Studio/VS Code está en `CustomerManagement.API/CustomerManagement.API.http`. En Development, OpenAPI está disponible en `http://localhost:5256/openapi/v1.json`.

## Endpoints disponibles

| Método | Ruta | Caso de uso |
|---|---|---|
| `GET` | `/api/customers` | Obtener todos los clientes (query) |
| `GET` | `/api/customers/{id}` | Obtener cliente por ID (query) |
| `POST` | `/api/customers` | Crear cliente (command) |
| `PUT` | `/api/customers/{id}` | Actualizar cliente (command; el ID de ruta y cuerpo debe coincidir) |
| `DELETE` | `/api/customers/{id}` | Eliminar cliente (command) |

Ejemplo de creación:

```http
POST http://localhost:5256/api/customers
Content-Type: application/json

{
  "name": "Ana",
  "lastName": "García",
  "age": 30,
  "docType": 0,
  "docNumber": "0123456789"
}
```

`docType` corresponde al enum `CustomerDocType`: `0 = CC`, `1 = CE`, `2 = PASSPORT`. En este ejemplo, `docNumber` se envía como texto para conservar ceros iniciales.

## Ideas para estudiar/explicar en una prueba técnica

- ¿Por qué las reglas de negocio de `Customer` y sus value objects no deberían depender de EF Core ni de ASP.NET Core?
- ¿Qué responsabilidad tiene cada handler y por qué recibe una interfaz en lugar de `CustomerRepository` directamente?
- ¿Qué diferencia hay entre un command y una query? ¿Qué garantiza que una query no cambie estado?
- ¿Qué aporta una migración frente a crear tablas manualmente? ¿Cómo se revisa y aplica una migración nueva?
- ¿Qué significa mapear un objeto de valor como `OwnsOne` en EF Core?
- ¿Cuándo sería útil separar modelos o almacenes de lectura/escritura, y por qué esta solución aún no lo hace?
- ¿Qué respuestas HTTP deberían corresponder a entidad no encontrada, documento duplicado o datos de entrada inválidos?

