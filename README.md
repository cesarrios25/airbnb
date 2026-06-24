# CesarAirbnbBackend

Proyecto ASP.NET Core MVC en .NET 9 basado en la prueba `PruebaC6-ASP.NET.pdf`, dejando por fuera el módulo de IA/KYC por solicitud del usuario.

## Qué incluye

- Registro e inicio de sesión con ASP.NET Identity
- Roles `Guest` y `Admin`
- Catálogo público con filtro por ubicación y fechas
- Favoritos persistentes para huéspedes
- Reservas con prevención de solapamiento
- Check-in automático a las 2:00 PM y check-out a las 12:00 PM
- Dashboard para dueños con métricas e inventario
- Exportación de reportes `.xlsx`
- Notificaciones dentro de la aplicación
- MySQL con Docker Compose
- Dockerfile y `docker-compose.yml`

## Requisitos previos

- .NET SDK 9.0
- Docker Desktop

## Ejecutar localmente

`dotnet run` usa MySQL local.
Antes de arrancar, debes tener creada la base `cesarairbnb` y el usuario `cesar` con clave `123456789`.

```bash
dotnet restore
dotnet run
```

La app queda disponible en `http://127.0.0.1:5099`.

## Ejecutar con Docker


```bash
docker compose up --build
```

La app queda disponible en `http://localhost:8080`.
MySQL queda accesible solo dentro de Docker para evitar choques con servicios locales que usen `3306`.

Docker por sí solo no puede abrir el navegador del host automáticamente con `docker compose up`.
Si quieres abrir Docker y lanzar todo con apertura automática de la página en macOS, usa:

```bash
./start.command
```

## Credenciales admin

- Admin inicial: `admin@admin.com` / `admin123!`

## Arquitectura

- `Controllers/`: flujo MVC por módulo
- `Data/`: `AppDbContext` y siembra inicial
- `Models/`: entidades del dominio
- `Services/`: notificaciones y exportación Excel
- `Views/`: vistas Razor por funcionalidad

## Decisiones técnicas

- MySQL en Docker Compose para una ejecución consistente
- ASP.NET Identity para autenticación y roles
- EF Core con creación automática del esquema al arrancar
- ClosedXML para exportar reportes Excel
