# VetManager

Sistema de gestión veterinaria con historia clínica digital, manejo de pacientes y propietarios, y carga de archivos por paciente.

## Stack tecnológico

| Capa | Tecnología |
|---|---|
| Backend | ASP.NET Core 8 · C# |
| Base de datos | PostgreSQL 18 · Entity Framework Core 8 |
| Autenticación | JWT Bearer |
| Frontend | Vanilla JS · Tailwind CSS · Font Awesome |
| Deploy | Docker · Railway |

## Estructura del proyecto

```
VetManagerAPI/
├── Controllers/         # Endpoints HTTP (Auth, Propietarios, Mascotas, Consultas, Archivos, Usuarios)
├── Data/                # DbContext de Entity Framework
├── DTOs/                # Objetos de transferencia de datos (request / response)
├── Migrations/          # Migraciones de base de datos (EF Core)
├── Models/              # Entidades del dominio
├── wwwroot/             # SPA frontend (HTML + JS + CSS)
├── uploads/             # Archivos subidos por usuarios (excluido de git)
├── appsettings.json     # Configuración base (sin secretos)
├── appsettings.example.json  # Plantilla para configuración local
├── Dockerfile           # Imagen Docker para producción
└── railway.toml         # Configuración de despliegue en Railway
```

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [PostgreSQL 15+](https://www.postgresql.org/)
- (Opcional) [Docker](https://www.docker.com/)

## Configuración local

1. **Clonar el repositorio**

   ```bash
   git clone https://github.com/edisonmv-19/proyecto-emivet.git
   cd proyecto-emivet/VetManagerAPI
   ```

2. **Crear configuración local** (nunca se sube a git)

   ```bash
   cp appsettings.example.json appsettings.Development.json
   ```

   Editar `appsettings.Development.json` con tu cadena de conexión y clave JWT:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=vetmanager;Username=postgres;Password=TU_PASSWORD"
     },
     "Jwt": {
       "Key": "clave-secreta-minimo-32-caracteres!",
       "Issuer": "VetManagerAPI",
       "Audience": "VetManagerWeb"
     }
   }
   ```

3. **Aplicar migraciones y ejecutar**

   ```bash
   dotnet ef database update
   dotnet run
   ```

   La primera vez se crea automáticamente el usuario `admin` con contraseña `Admin1234!`.  
   Cámbiala desde **Ajustes → Mi cuenta** al iniciar sesión.

4. **Acceder al sistema**

   Abrir `http://localhost:5035` en el navegador.

## Roles de usuario

| Rol | Permisos |
|---|---|
| `admin` | Todo: usuarios, propietarios, mascotas, historia clínica |
| `veterinario` | Historia clínica (crear, editar), propietarios, mascotas |
| `auxiliar` | Solo lectura: propietarios, mascotas, historia clínica |

## Despliegue con Docker

```bash
docker build -t vetmanager .
docker run -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Host=...;Database=vetmanager;..." \
  -e Jwt__Key="tu-clave-secreta" \
  -e Jwt__Issuer="VetManagerAPI" \
  -e Jwt__Audience="VetManagerWeb" \
  vetmanager
```

## Funcionalidades actuales

- **Propietarios**: registro, búsqueda, edición y eliminación
- **Mascotas**: asociadas a propietarios, con datos completos (especie, raza, edad, peso)
- **Historia clínica**: consultas con anamnesis, examen físico y diagnóstico; seguimientos simplificados
- **Archivos por paciente**: carga de imágenes/documentos (hasta 50 MB) con descarga autenticada
- **Usuarios**: gestión de roles (admin, veterinario, auxiliar)
- **Dashboard**: estadísticas generales
- **Rate limiting**: 120 req/min por defecto

## Convenciones de desarrollo

- Los DTOs van en `DTOs/` y siempre son `record` inmutables
- Las migraciones se crean con `dotnet ef migrations add <Nombre>` y se aplican con `dotnet ef database update`
- Los archivos subidos se almacenan en `uploads/{mascotaId}/{guid}.ext` (fuera de git)
- Los secretos nunca van en `appsettings.json` — usar `appsettings.Development.json` localmente y variables de entorno en producción
