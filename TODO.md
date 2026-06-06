# TODO - API Web con MySQL + Swagger + JWT

## 1) Inicialización del proyecto
- [ ] Crear proyecto ASP.NET Core Web API (C#).
- [ ] Configurar paquetes: EF Core, MySQL provider, Swagger, JWT.

## 2) Modelo y persistencia
- [ ] Crear entidad `Product`.
- [ ] Crear `AppDbContext` con MySQL.
- [ ] Configurar `appsettings.json` para conexión a MySQL.

## 3) Autenticación
- [ ] Implementar JWT (configuración, generación y validación).
- [ ] Proteger endpoints con `[Authorize]`.
- [ ] Configurar Swagger para enviar Bearer token.

## 4) Endpoints CRUD
- [ ] Implementar `POST /api/products`.
- [ ] Implementar `GET /api/products`.
- [ ] Implementar `GET /api/products/{id}`.
- [ ] Implementar `PUT /api/products/{id}`.
- [ ] Implementar `DELETE /api/products/{id}`.

## 5) Docker / MySQL
- [ ] Crear `docker-compose.yml` para MySQL.
- [ ] Verificar comandos para levantar MySQL en Docker Desktop.

## 6) Migraciones
- [x] Crear migración EF Core.
- [x] Aplicar migración (update database) contra MySQL.


## 7) Documentación y evidencia
- [ ] Crear `Analisis.MD` con: decisiones, comandos EF, comandos Docker, manual vs IA.
- [ ] Preparar evidencia: Swagger documentado y solicitudes con autenticación.
- [ ] Subir proyecto al Canvas con código + evidencias.

