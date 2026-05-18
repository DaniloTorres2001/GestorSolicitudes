# Evidencias

## Pantalla de login
![Pantalla de login](../img/01-login.png)
Pantalla de autenticación Angular.

![Pantalla de login](../img/01-login1.png)
Login operador.


![Pantalla de login](../img/01-login2.png)
Login admin.


Se evidencia:

- Validación de credenciales.
- Ambos Roles creados.

---

## Dashboard
![Dashboard](../img/02-dashboard.png)

Dashboard principal (Ambos roles es el mismo).

Se evidencia:

- Total solicitudes.
- Solicitudes abiertas.
- Solicitudes críticas.
- Solicitudes vencidas.
- Solicitudes cerradas.

---

## Listado de Solicitudes
![Listado](../img/03-listado.png)
Listado principal, vista de admin.

![Listado](../img/03-listado2.png)
Listado principal, vista de operador.

Se evidencia:

- Filtros.
- Paginación.
- Resaltado de críticas.
- Permisos según el rol
    - admin: ver, editar, crear solicitudes.
    - operador: ver solicitudes (Mas adelante se evidencia que se puede cambiar el estado).

---

## Creacion de Solicitud
![Creacion](../img/09-creacion.png)
Vista de creación de solicitud.

Se evidencia:

- Información Requerida.
- Validación de campos.

---

## Detalle de Solicitud

![Detalle](../img/04-detalle.png)
Detalle de una solictud vsita desde un operador(Es igual desde el admin).


Se evidencia:

- Datos completos.
- Historial.
- Información de seguimiento.

---

## Cambio de Estado.png
![Cambio estado](../img/05-cambio-estado.png)
Validacion de cambio de Estado.

![Cambio estado](../img/05-cambio-estado1.png)
Cambio de Esatdo Realizado.

![Cambio estado](../img/05-cambio-estado2.png)
Vista de una solictud ua cerrada, se puede solo visualizar, pero ya no modificar(Ambos roles es la misma vista).

Se evidencia:

- Actualización.
- Comentario obligatorio.
- Snackbar.
- Historial automático.

---

## Swagger
![Cambio estado](../img/06-swagger.png)
Vista del swagger.

![Cambio estado](../img/06-swagger1.png)
Vista del health.

Se evidencia:

- Endpoints.
- JWT.
- Health.

---

## Docker Compose.png
![DockerCompose](../img/07-docker-compose.png)
Construcción Docker.

Comando:

```bash
docker compose up --build
```

---

## Contenedores

![Contenedores](../img/08-docker-ps.png)
Contenedores activos.

Servicios:

- Frontend
- Backend
- SQL Server

---
