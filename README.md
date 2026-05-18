# Gestor de Solicitudes Internas

Aplicación web para gestión de solicitudes internas de soporte, mantenimiento y tareas operativas.

Proyecto desarrollado con .NET 8, Angular y SQL Server como prueba técnica Full Stack.

---

# Tecnologías utilizadas

## Backend

- .NET 8 Web API
- Entity Framework Core
- JWT Authentication
- Swagger / OpenAPI
- SQL Server
- Docker

## Frontend

- Angular
- TypeScript
- Angular Material
- Reactive Forms
- AuthGuard
- HttpInterceptor

## Infraestructura

- Docker Compose
- SQL Server Container
- Nginx (frontend)

---

# Estructura del proyecto

```txt
GestorSolicitudes/

backend/
    GestorSolicitudes.Api/

frontend/
    gestor-solicitudes-web/

docs/
    DEPLOYMENT.md
    evidencias/

README.md
DIAGNOSTICO.md
NOTAS-TECNICAS.md
DEPLOYMENT.md
docker-compose.yml
```

---

# Usuarios de prueba

| Usuario | Clave | Rol |
|----------|----------|----------|
| admin | Admin123* | Administrador |
| operador | Operador123* | Operador |

---

# Roles

## Administrador

Puede:

- Crear solicitudes
- Editar solicitudes
- Asignar responsables
- Cambiar estado
- Cerrar solicitudes

## Operador

Puede:

- Consultar solicitudes
- Cambiar estado de solicitudes asignadas

---

# Reglas implementadas

- No crear solicitudes sin título, descripción, área y prioridad.
- Fecha de vencimiento no puede ser menor al día actual.
- Solicitudes cerradas requieren comentario obligatorio.
- Solicitudes cerradas registran fecha de cierre.
- No se permite editar solicitudes cerradas.
- Solicitudes críticas y vencidas se resaltan visualmente.
- Cada cambio de estado genera historial.

---

# Base de datos

Aplicar migraciones:

En el backend, en la ruta:
```txt
GestorSolicitudes\backend\GestorSolicitudes.Api\GestorSolicitudes.Api\Data\DbSeeder.cs
```
Se pueden modificar los datos que se quieren migrar.


```powershell
Update-Database
```

Generar script SQL:

```powershell
Script-Migration -Output migrations.sql
```

---

# Ejecución local

## Backend

Ingresar:

```powershell
cd backend/GestorSolicitudes.Api/GestorSolicitudes.Api
```

Ejecutar:

```powershell
dotnet run
```

Swagger:

```txt
http://localhost:5163/swagger
```

---

## Frontend

Ingresar:

```bash
cd frontend/gestor-solicitudes-web
```

Instalar:

```bash
npm install
```

Ejecutar:

```bash
ng serve
```

Abrir:

```txt
http://localhost:4200
```

---

# Ejecución con Docker

Desde la raíz:

```bash
docker compose up --build
```

Servicios:

Frontend:

```txt
http://localhost:4200
```

Backend:

```txt
http://localhost:8080/swagger
```

Health:

```txt
http://localhost:8080/health
```

Detener:

```bash
docker compose down
```

Eliminar volumen SQL:

```bash
docker compose down -v
```

---

# Endpoints

| Método | Endpoint |
|----------|----------|
| POST | /api/auth/login |
| GET | /api/solicitudes |
| GET | /api/solicitudes/{id} |
| POST | /api/solicitudes |
| PUT | /api/solicitudes/{id} |
| PATCH | /api/solicitudes/{id}/estado |
| GET | /api/dashboard/resumen |
| GET | /health |

---

# Evidencias

Las capturas de despliegue y ejecución se encuentran en:

```txt
docs/evidencias/
```