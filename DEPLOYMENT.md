# Despliegue y ejecución

El proyecto puede ejecutarse localmente mediante Docker Compose.

---

# Requisitos

Instalar:

- Docker Desktop
- Docker Compose
- Git

Verificar:

```bash
docker --version
docker compose version
```

---

# Estructura usada

```txt
GestorSolicitudes/

backend/
frontend/

docker-compose.yml
```

---

# Construcción y despliegue

Ubicarse en la raíz:

```bash
cd GestorSolicitudes
```

Levantar:

```bash
docker compose up --build
```

Primer inicio:

- Descarga imágenes
- Construye backend
- Construye frontend
- Inicializa SQL Server

---

# Contenedores esperados

Verificar:

```bash
docker ps
```

Resultado esperado:

```txt
gestor_frontend
gestor_backend
gestor_sqlserver
```

---

# URLs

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

SQL Server:

```txt
localhost:1433
```

---

# Detener servicios

```bash
docker compose down
```

Mantiene volumen SQL.

---

# Eliminar volumen SQL

```bash
docker compose down -v
```

Elimina datos persistidos.

---


# Restauración

Reconstruir:

```bash
docker compose up --build
```

Eliminar imágenes:

```bash
docker system prune
```