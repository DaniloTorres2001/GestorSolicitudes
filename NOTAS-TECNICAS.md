# NOTAS TECNICAS

## Decisiones tomadas

### Backend

Se utilizó .NET 8 Web API por compatibilidad con la prueba y soporte actual.

Se implementó Entity Framework Core con migraciones para permitir recrear la base de datos.

Se utilizó JWT para autenticación y autorización.

Swagger fue habilitado para pruebas y documentación.

---

### Frontend

Se utilizó Angular con arquitectura por responsabilidades:

```txt
auth
core
shared
dashboard
solicitudes
```

Se implementó:

- AuthGuard
- HttpInterceptor
- Reactive Forms
- Snackbar
- Helpers reutilizables
- Environments

---

## Seguridad implementada

- JWT
- Restricción por roles
- Rutas protegidas
- Interceptor HTTP
- Validaciones frontend y backend

---

## Reglas de negocio implementadas

- Solicitudes cerradas registran fecha de cierre.
- Comentario obligatorio al cerrar.
- No editar solicitudes cerradas.
- Historial de estados.
- Validación de vencimiento.
- Resaltado visual de críticas.

---

## Supuestos realizados

Se asumió que:

- El operador solo modifica solicitudes asignadas.
- El administrador posee permisos completos.
- El historial solo registra cambios de estado.
- El despliegue objetivo es Docker local.

---

## Limitaciones actuales

No implementado:

- Refresh token.
- Recuperación de contraseña.
- Auditoría avanzada.
- Notificaciones por correo.
- Adjuntos.
- Exportación Excel/PDF.
- Soft delete.
- Cache.

---

## Mejoras futuras

- Refresh token.
- Dashboard avanzado.
- Reportes.
- Adjuntos.
- WebSocket.
- Auditoría completa.
- Observabilidad.
- CI/CD.
- Pruebas unitarias.
- Integración cloud.

---

## Infraestructura

Se implementó despliegue mediante Docker Compose:

```txt
Frontend Angular + Nginx
Backend .NET
SQL Server
```

Permitiendo despliegue reproducible sin dependencias locales.