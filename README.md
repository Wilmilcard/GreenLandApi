# GreenLandApi

API REST desarrollada en **.NET 8** para la gestión de contenedores, creada como prueba técnica empresarial. Permite consultar, crear, actualizar y eliminar contenedores, con documentación interactiva mediante Swagger, manejo global de excepciones y un mecanismo de resiliencia (Circuit Breaker) para las operaciones contra la base de datos.

## Características

- CRUD completo de contenedores.
- Arquitectura por capas (Domain, Application, Infrastructure y API).
- Persistencia con Entity Framework Core y SQL Server.
- Patrón Repository e inyección de dependencias.
- Circuit Breaker con Polly para proteger las operaciones de base de datos.
- Manejo global de errores con respuesta JSON estandarizada.
- Documentación de la API con Swagger/OpenAPI.

## Tecnologías y requisitos

Para ejecutar el proyecto se debe tener instalado:

| Herramienta | Versión / detalle |
|---|---|
| .NET SDK | 8.0 o superior compatible con `net8.0` |
| SQL Server | SQL Server Express, Developer o superior |
| Git | Cualquier versión reciente |
| Editor (opcional) | Visual Studio 2022 o VS Code con la extensión C# |

### Paquetes NuGet principales

- `Microsoft.EntityFrameworkCore` 8.0.22
- `Microsoft.EntityFrameworkCore.SqlServer` 8.0.22
- `Polly` 8.5.2
- `Swashbuckle.AspNetCore` 6.6.2

## Estructura del proyecto

```text
GreenLandApi/
├── GreenLandApi/                     # Proyecto API (controllers, middleware, configuración)
├── GreenLandApi.Application/         # DTOs, interfaces de servicios y lógica de aplicación
├── GreenLandApi.Domain/              # Entidades e interfaces de repositorios
├── GreenLandApi.Infrastructure/      # DbContext, repositorios, configuraciones y resiliencia
└── GreenLandApi.sln
```

## Cómo clonar el repositorio

```bash
git clone https://github.com/Wilmilcard/GreenLandApi.git
cd GreenLandApi
```

## Configurar la base de datos

La cadena de conexión se encuentra en `GreenLandApi/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=PruebaTecnica;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
}
```

Por defecto se espera una instancia local de SQL Server Express (`localhost\SQLEXPRESS`) y la base de datos `PruebaTecnica`. Si tu instancia o autenticación es diferente, ajusta el valor de `DefaultConnection`.

> Nota: el proyecto no incluye migraciones de EF Core, por lo que la base de datos y la tabla deben crearse manualmente. Puedes usar el siguiente script en SQL Server Management Studio o en tu cliente SQL preferido:

```sql
CREATE DATABASE PruebaTecnica;
GO

USE PruebaTecnica;
GO

CREATE TABLE dbo.contenedores (
    id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    prefijo VARCHAR(5) NULL,
    numero VARCHAR(15) NULL,
    digito_control VARCHAR(1) NULL,
    idnaviera INT NULL,
    fechafabricacion DATE NULL,
    tara DECIMAL(18,2) NULL
);
GO
```

## Cómo ejecutar el proyecto

1. Restaurar las dependencias (desde la raíz de la solución):

```bash
dotnet restore
```

2. Ejecutar la API:

```bash
dotnet run --project GreenLandApi
```

La aplicación se inicia por defecto en el perfil `http` en:

- API: `http://localhost:5057`
- Swagger UI: `http://localhost:5057/swagger`

También se puede ejecutar con HTTPS:

```bash
dotnet run --project GreenLandApi --launch-profile https
```

En ese caso la API queda disponible en `https://localhost:7233` y `http://localhost:5057`.

## Endpoints disponibles

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/Contenedores` | Lista todos los contenedores |
| GET | `/api/Contenedores/{id}` | Obtiene un contenedor por ID |
| POST | `/api/Contenedores` | Crea un nuevo contenedor |
| PUT | `/api/Contenedores/{id}` | Actualiza un contenedor existente |
| DELETE | `/api/Contenedores/{id}` | Elimina un contenedor existente |

### Ejemplo de cuerpo para POST / PUT

```json
{
  "prefijo": "ABC",
  "numero": "123456789",
  "digitoControl": "1",
  "idNaviera": 1,
  "fechaFabricacion": "2026-01-15",
  "tara": 2500.50
}
```

### Ejemplo con curl

```bash
curl -X POST http://localhost:5057/api/Contenedores \
  -H "Content-Type: application/json" \
  -d '{"prefijo":"ABC","numero":"123456789","digitoControl":"1","idNaviera":1,"fechaFabricacion":"2026-01-15","tara":2500.50}'
```

## Manejo de errores y resiliencia

- **GlobalExceptionHandler**: middleware que captura errores no controlados y responde con estado `500` y un JSON estandarizado (`success`, `message`, `data`, `status`). Los recursos no encontrados responden `404`.
- **Circuit Breaker (Polly)**: configurado en `GreenLandApi.Infrastructure/Resilience/DatabaseCircuitBreaker.cs`. Se activa ante `SqlException`, `TimeoutException` y `DbUpdateException` cuya excepción interna sea `SqlException`, con un umbral de fallos del 50%, mínimo 5 ejecuciones en 30 segundos y apertura del circuito durante 15 segundos.

## Notas

- La API no requiere autenticación ni autorización para esta prueba técnica.
- Al iniciar, Swagger se habilita únicamente en el entorno `Development`.
- Para consultar la documentación OpenAPI en formato JSON: `http://localhost:5057/swagger/v1/swagger.json`.
