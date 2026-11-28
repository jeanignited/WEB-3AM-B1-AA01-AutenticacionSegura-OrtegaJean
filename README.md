# Módulo de Autenticación y Seguridad - Taller Automotriz

Sistema desarrollado en **ASP.NET Core MVC (.NET 10)** con **Entity Framework Core**, **SQL Server** y **ASP.NET Core Identity**, siguiendo una arquitectura lógica de 3 capas (`Data`, `Services`, `Controllers/Views/Models`).

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server / SQL Server Express (`(local)\SQLEXPRESS`)
- Herramienta CLI de EF Core (`dotnet-ef`)

## Configuración inicial

### 1. Base de datos

La cadena de conexión en `AutenticacionTaller/appsettings.json` apunta a:

```text
Server=(local)\SQLEXPRESS;Database=TallerAuthDB;Trusted_Connection=True;TrustServerCertificate=True;
```

Para crear la base de datos y aplicar las migraciones, ejecuta desde la carpeta `AutenticacionTaller/`:

```bash
dotnet ef database update
```

Como alternativa, puedes ejecutar directamente el archivo `AutenticacionTaller/script_bd.sql` en SQL Server Management Studio (SSMS).

### 2. Configuración de correo SMTP (User Secrets)

El envío de correos para recuperación de contraseña utiliza Gmail SMTP y lee las credenciales desde la configuración (`Smtp:Host`, `Smtp:Port`, `Smtp:Email`, `Smtp:Password`). No guardes contraseñas en `appsettings.json`; usa **User Secrets** ejecutando dentro de `AutenticacionTaller/`:

```bash
dotnet user-secrets init
dotnet user-secrets set "Smtp:Host" "smtp.gmail.com"
dotnet user-secrets set "Smtp:Port" "587"
dotnet user-secrets set "Smtp:Email" "tu-correo@gmail.com"
dotnet user-secrets set "Smtp:Password" "tu-contrasena-de-aplicacion"
```

> Nota: Para Gmail debes generar una **Contraseña de aplicación** en la configuración de seguridad de tu cuenta de Google.

## Ejecución

Desde la carpeta `AutenticacionTaller/`:

```bash
dotnet run
```

Al iniciar la aplicación por primera vez, el sistema crea automáticamente los roles `Administrador` y `Cliente`, junto con el usuario administrador inicial.

## Usuarios de prueba

| Rol | Correo | Contraseña |
| :--- | :--- | :--- |
| **Administrador** | `admin@taller.com` | `Admin123*` |
| **Cliente** | *(Registrarse desde `/Account/Register`)* | *(La elegida en el registro)* |

## Funcionalidades implementadas

- **Registro** (`/Account/Register`): Crea usuarios con rol automático `Cliente` y correo único.
- **Login y Logout** (`/Account/Login`, `/Account/Logout`): Autenticación con opción *Recordarme*, mensajes genéricos ante error, bloqueo temporal tras 3 intentos fallidos (5 minutos) y cookies configuradas con `HttpOnly`, `Secure` y `SameSite`.
- **Recuperación de contraseña** (`/Account/ForgotPassword`, `/Account/ResetPassword`): Envío de correo real con enlace y token de Identity con expiración de 1 hora (se invalida al usarse).
- **Perfil de usuario** (`/Account/Profile`): Protegido con `[Authorize]`, muestra datos del usuario y permite cambiar la contraseña actual.
- **Panel de Administración** (`/Admin/Index`): Protegido con `[Authorize(Roles = "Administrador")]`, lista usuarios, cambia roles (`Cliente` / `Administrador`) y habilita/deshabilita cuentas impidiendo deshabilitarse a sí mismo o quitar/deshabilitar al último administrador activo.
- **Acceso Denegado** (`/Account/AccessDenied`): Vista personalizada para accesos no autorizados.
