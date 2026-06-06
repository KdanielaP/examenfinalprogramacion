# Analisis

## 1) Decisiones sobre estructuras de datos / entidades
- Entidad principal: **Product**
  - `Id` (int, PK)
  - `Name` (string requerido, máximo 200)
  - `Description` (string opcional)
  - `Price` (decimal(18,2))
  - `Stock` (int)
  - `CreatedAt` y `UpdatedAt` para auditoría mínima.
- Para persistencia se usa **EF Core** con **MySQL** (Pomelo) y un `DbContext` (`AppDbContext`).
- Endpoints CRUD están separados en `ProductsController` y protegidos con `[Authorize]`.

## 2) Migraciones EF Core
> Nota: Esto se ejecuta contra MySQL usando la conexión de `ConnectionStrings:MySql`.

Comandos:
```bash
# En la carpeta del proyecto
cd AlmacenarProductosApi

# Crear migración
dotnet ef migrations add InitialCreate

# Aplicar migración
dotnet ef database update
```

## 3) Comandos Docker utilizados
Archivo `docker-compose.yml` incluido.

Comandos:
```bash
# Levantar MySQL en background
docker compose up -d

# Ver logs (opcional)
docker compose logs -f

# Parar (opcional)
docker compose down
```

## 4) Qué partes se crearon manualmente y cuáles con IA
- **Manual**: estructura general del proyecto (decidir EF Core + MySQL + Swagger + JWT fijo + Docker), selección de endpoints, y validaciones básicas.
- **Asistencia de IA**: generación rápida de código base (estructura de entidades, DbContext, controladores, configuración inicial de Swagger/JWT, scaffolding de autenticación fija y composición de Program.cs).

