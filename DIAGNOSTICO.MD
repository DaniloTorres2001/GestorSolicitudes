# DIAGNOSTICO

## Escenario 1

### El servidor API presenta lentitud cuando aumenta la cantidad de solicitudes concurrentes

Posibles causas:

- Consultas sin paginación.
- Falta de índices.
- Consultas N+1.
- Operaciones síncronas bloqueantes.
- Recursos insuficientes del servidor.
- Falta de cache.

Diagnóstico:

1. Revisar métricas CPU, RAM y disco.
2. Analizar tiempos de respuesta.
3. Revisar logs.
4. Verificar consultas SQL lentas.
5. Evaluar cantidad de conexiones simultáneas.

Acciones:

- Aplicar paginación.
- Optimizar consultas.
- Usar índices.
- Incorporar cache.
- Escalar infraestructura.

Implementación realizada:

El sistema implementa paginación en el listado de solicitudes para evitar cargar toda la información simultáneamente.

---

## Escenario 2

### El frontend Angular tarda demasiado al listar información

Posibles causas:

- Demasiados registros.
- Falta de paginación.
- Carga innecesaria.
- Render excesivo.

Acciones:

- Paginación.
- Filtros.
- Lazy loading futuro.
- Indicadores visuales.

Implementación realizada:

El proyecto usa filtros y paginación en solicitudes.

---

## Escenario 3

### El servidor queda inaccesible luego del despliegue

Posibles causas:

- Error de configuración.
- Variables incorrectas.
- Contenedores caídos.
- Dependencias no disponibles.

Diagnóstico:

Verificar:

```bash
docker ps
docker logs gestor_backend
docker logs gestor_frontend
docker logs gestor_sqlserver
```

Verificar puertos:

```bash
netstat -ano
```

Acciones:

- Reiniciar servicios.
- Revisar logs.
- Validar conectividad.

---

## Escenario 4

### SQL Server presenta degradación

Posibles causas:

- Falta de índices.
- Consultas pesadas.
- Crecimiento de tablas.
- Bloqueos.

Acciones:

- Revisar execution plans.
- Crear índices.
- Optimizar consultas.
- Revisar historial.

---

## Escenario 5

### Se detecta alto uso de CPU en backend

Posibles causas:

- Loops.
- Consultas repetidas.
- Serialización excesiva.
- Carga simultánea.

Acciones:

- Revisar logs.
- Perfilar consultas.
- Optimizar procesos.

---

## Estrategia aplicada en el proyecto

Se aplicaron:

- JWT.
- Guard.
- Interceptor.
- Paginación.
- Validaciones backend.
- Docker Compose.
- Historial de cambios.
- Restricción por roles.