# Competitions And Tournaments — Copa Amistosa

[![CI](https://github.com/sgermosen/TorneoPredicciones/actions/workflows/ci.yml/badge.svg)](https://github.com/sgermosen/TorneoPredicciones/actions/workflows/ci.yml)

App de "apuestas amistosas" basada en **predicciones** de partidos de torneos y
competencias. Un administrador configura ligas, equipos, torneos y partidos;
desde la app los usuarios predicen el marcador de cada partido y acumulan puntos:

- **3 puntos** si aciertan el marcador exacto.
- **1 punto** si aciertan solo el resultado (ganador o empate).

Este repositorio contiene el proyecto original modernizado y llevado a **.NET 10
(2026)**, con el backend como API + panel de administración y una nueva app
móvil en **.NET MAUI**.

> Proyecto inspirado en los tutoriales y mentoría de Juan Carlos Zuluaga
> (https://www.youtube.com/user/jzuluaga55).

## Estructura de la solución

| Proyecto | Descripción |
| --- | --- |
| `CompeTournament.Backend` | ASP.NET Core (.NET 10): panel MVC de administración + API REST con JWT. |
| `CompeTournament.Shared` | Contratos (DTOs) y lógica de puntuación compartidos entre backend y app. |
| `CompeTournament.Mobile.Core` | Lógica del cliente móvil sin dependencias de MAUI (cliente HTTP + ViewModels MVVM). |
| `CompeTournament.Mobile` | App .NET MAUI (Android/iOS/MacCatalyst/Windows). |
| `CompeTournament.Tests` | Pruebas de puntuación e integración de API y cliente (xUnit). |

## Novedades de la modernización

- Migración de ASP.NET Core 2.2 (fin de soporte) a **.NET 10 LTS**.
- **API REST** con autenticación JWT para la app móvil, además del panel MVC.
- Proveedor de base de datos configurable: **SQLite** por defecto para
  desarrollo/pruebas y **SQL Server** para producción.
- Patrones de seguridad: rate limiting en autenticación, cabeceras de seguridad,
  CORS restringido, bloqueo por intentos fallidos, política de contraseñas y
  resolución de la clave de firma desde configuración/secretos.
- Nueva app **.NET MAUI** con MVVM (CommunityToolkit.Mvvm) y un sistema visual
  cohesivo.
- Datos de ejemplo sembrados automáticamente y pruebas automatizadas.

## Funcionalidades 2026

- **Tiempo real (SignalR):** el leaderboard y las posiciones se actualizan en
  vivo al cerrarse un partido, y el chat de cada partido se difunde al instante.
- **Autenticación robusta:** JWT de corta vida + refresh tokens con rotación y
  auto-refresh en el cliente.
- **Gamificación:** predicción *banker* (dobla los puntos de un partido por
  grupo) y estadísticas del jugador (precisión y rachas).
- **Crecimiento social:** invitaciones por código/link y chat por partido.
- **Cierre automático:** un servicio en segundo plano bloquea los partidos al
  kickoff y los cierra cuando hay resultado, mediante un proveedor de resultados
  enchufable (preparado para conectar una API deportiva real).
- **Resumen automático de jornada:** endpoint que narra el estado del grupo en
  lenguaje natural a partir de una plantilla.
- **Notificaciones push:** registro de dispositivos como base para FCM/APNs.
- **Observabilidad:** health checks y OpenTelemetry (trazas y métricas).

Todo el backend y la lógica del cliente están cubiertos por pruebas
automatizadas (integración de API, tiempo real y ViewModels).

## Esquema de base de datos

El esquema se versiona con migraciones de EF Core, una serie por proveedor:
`Data/Migrations/Sqlite` y `Data/Migrations/SqlServer`. Se aplican solas al
iniciar. Si la base venía de una versión anterior creada con `EnsureCreated`, se
marca la migración `Initial` como aplicada y se conservan los datos.

Al cambiar una entidad hay que generar la migración en los dos proveedores (una
prueba falla si falta alguna):

```bash
cd CompeTournament.Backend
dotnet ef migrations add NombreDelCambio --context SqliteDbContext -o Data/Migrations/Sqlite
dotnet ef migrations add NombreDelCambio --context SqlServerDbContext -o Data/Migrations/SqlServer
```

## Requisitos

- SDK de **.NET 10**.
- Para compilar la app MAUI: `dotnet workload install maui`.

## Ejecutar el backend (SQLite, sin configuración externa)

```bash
cd CompeTournament.Backend
dotnet run
```

Al iniciar se crea y siembra una base SQLite local (`competournament.db`) con
estados, tipos, usuarios de ejemplo y un torneo demo. El documento OpenAPI queda
disponible en `/openapi/v1.json` en desarrollo.

### Con Docker (API + SQL Server)

```bash
cp .env.example .env
docker compose up --build
```

Antes de levantarlo, completa en `.env` los valores de `MSSQL_SA_PASSWORD`,
`TOKENS_KEY` y `SEED_DEFAULT_PASSWORD`. El archivo `.env` no se versiona.

Levanta el backend en `http://localhost:8080` junto con SQL Server, que guarda sus
datos en un volumen de Docker. Verifica con `http://localhost:8080/health`. Para
publicarlo detrás de un proxy con HTTPS, pon `PROXY_ENABLED=true` y tu dominio en
`ALLOWED_HOSTS`.

### Usuarios de ejemplo

Se crean al iniciar con la contraseña de `Seed:DefaultPassword`, que es
obligatoria fuera de Development:

- `admin@example.com` — Admin, miembro del torneo demo.
- `organizador@example.com` — Admin.
- `jugador1@example.com`, `jugador2@example.com` — Usuarios.

## Configuración de secretos

Ningún secreto se versiona. En desarrollo usa User Secrets; en producción,
variables de entorno o un gestor de secretos. Ver [SECURITY.md](SECURITY.md).

```bash
cd CompeTournament.Backend
dotnet user-secrets set "Tokens:Key" "$(openssl rand -base64 48)"
```

Para producción con SQL Server:

```
Database__Provider=SqlServer
ConnectionStrings__SqlServerCnn=<tu-cadena>
Tokens__Key=<clave-fuerte>
```

## Ejecutar las pruebas

```bash
dotnet test CompeTournament.Tests
```

Corren sobre SQLite sin instalar nada. Para correrlas sobre SQL Server, indica un
servidor de pruebas en `TEST_SQLSERVER`; cada grupo de pruebas crea su propia base
y la borra al terminar:

```bash
export TEST_SQLSERVER="Server=localhost;User Id=sa;Password=<clave>;TrustServerCertificate=true"
dotnet test CompeTournament.Tests
```

## App móvil

Ver [CompeTournament.Mobile/README.md](CompeTournament.Mobile/README.md) para la
arquitectura de la app y los pasos de compilación con MAUI.

## Endpoints principales de la API

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/auth/token` | Inicio de sesión (devuelve JWT + refresh token). |
| `POST` | `/api/auth/refresh` | Renueva el par de tokens (rota el refresh). |
| `POST` | `/api/auth/logout` | Revoca el refresh token. |
| `POST` | `/api/auth/register` | Registro de usuario. |
| `GET` | `/api/auth/me` | Perfil y puntos del usuario actual. |
| `GET` | `/api/groups` | Lista de torneos/grupos. |
| `GET` | `/api/groups/mine` | Grupos del usuario. |
| `GET` | `/api/groups/{id}` | Detalle con partidos y posiciones. |
| `POST` | `/api/groups/{id}/join` | Solicitud para unirse a un grupo. |
| `GET` | `/api/groups/{id}/invite` | Código de invitación del grupo (miembros). |
| `POST` | `/api/groups/join-by-code` | Unirse a un grupo con su código. |
| `GET` | `/api/groups/{id}/leaderboard` | Ranking de miembros. |
| `GET` | `/api/groups/{id}/recap` | Resumen de la jornada en lenguaje natural. |
| `GET` | `/api/matches/{id}` | Detalle de partido y mi predicción. |
| `POST` | `/api/matches/{id}/close` | Cierra el partido (admin) y difunde en vivo. |
| `GET` | `/api/matches/{id}/comments` | Chat del partido. |
| `POST` | `/api/matches/{id}/comments` | Publicar comentario. |
| `POST` | `/api/predictions` | Crear/actualizar predicción (incluye banker). |
| `GET` | `/api/predictions/mine` | Mis predicciones. |
| `GET` | `/api/insights/me` | Estadísticas del jugador (precisión, rachas). |
| `POST` | `/api/devices` | Registrar dispositivo para push. |
| `GET` | `/health` | Estado del servicio. |
| `WS` | `/hubs/tournament` | Hub SignalR de tiempo real. |
