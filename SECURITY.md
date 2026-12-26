# Security Policy

## Manejo de secretos

Este repositorio es público. **Ningún secreto real debe vivir en el código ni en
archivos versionados.** Toda credencial se resuelve en tiempo de ejecución desde
la configuración (variables de entorno, User Secrets en desarrollo o un gestor de
secretos como Azure Key Vault en producción).

### Configuración local de desarrollo

El backend lee la clave de firma de los tokens desde `Tokens:Key`. En desarrollo,
usa User Secrets para no exponerla:

```bash
cd CompeTournament.Backend
dotnet user-secrets init
dotnet user-secrets set "Tokens:Key" "$(openssl rand -base64 48)"
dotnet user-secrets set "Mail:Password" "<tu-app-password>"
```

Si `Tokens:Key` no está configurada, en desarrollo se usa una clave fija solo
para desarrollo. En producción la aplicación **no arranca** sin una clave fuerte
propia, y rechaza las claves de ejemplo.

### Variables de entorno en producción

```
ConnectionStrings__SqlServerCnn=...
Database__Provider=SqlServer
Tokens__Key=...
Seed__DefaultPassword=...
Mail__Password=...
Cors__AllowedOrigins__0=https://tu-dominio
AllowedHosts=tu-dominio
Proxy__Enabled=true
```

`Proxy__Enabled` indica que delante hay un proxy (Azure App Service, Nginx,
Caddy) que agrega `X-Forwarded-For` y `X-Forwarded-Proto`. En producción viene
encendido. Apágalo si el puerto de la aplicación queda expuesto directamente: de
lo contrario cualquiera puede inventar su dirección y saltarse el límite de
intentos de inicio de sesión. `docker-compose.yml` lo trae apagado por eso.

Las llaves que protegen las sesiones del navegador se guardan en la base de
datos, cifradas con una clave derivada de `Tokens__Key`. Una copia de la base no
alcanza para fabricar una sesión, y cambiar `Tokens__Key` cierra todas las
sesiones abiertas.

## Reporte de vulnerabilidades

Si encuentras una vulnerabilidad, repórtala de forma privada desde la pestaña
«Security» del repositorio («Report a vulnerability»). No abras un issue público.
