# Guía de contribución

## Flujo de trabajo

1. Cree una rama desde la principal: `git checkout -b feature/descripcion-corta` (o `fix/...`).
2. Realice cambios pequeños y enfocados.
3. Compile la solución completa (`ClientBravum.sln`) en Debug y Release sin errores.
4. Verifique manualmente los endpoints afectados (Swagger en `/swagger` o la colección `docs/postman_collection.json`).
5. Actualice la documentación (`README.md`, `docs/API.md`, `CHANGELOG.md`) si cambia el comportamiento.
6. Abra un Pull Request describiendo el cambio, el motivo y cómo se probó.

## Convenciones

- Estructura por capas: Controller (`ClientBravum/Controllers`) -> Model (`ClientBravum/Models`) -> Servicio (`ClientBravum.Data`) -> EF/SP (`ClientBravum.Modelo`).
- Toda respuesta nueva debe usar `ResponseDTO<T>` salvo justificación.
- Los DTOs van en `ClientBravum.Object` con propiedades en camelCase.
- Nuevas rutas: declare `[Route]` y `[ResponseType]`; mantenga el prefijo `api/v1` en controladores nuevos.
- Acceso a datos mediante procedimientos almacenados; documente los nuevos en el README.
- Mensajes de commit en español, en imperativo y descriptivos (p. ej. `Agrega endpoint para listar sucursales`).
- Si modifica `BravumModel.edmx`, regenere las plantillas T4 y valide el modelo.

## Seguridad

- Nunca versione `Web.config` con credenciales reales; use `Web.config.example`.
- No incluya contraseñas, llaves ni cadenas de conexión en commits, issues ni PRs. Ver `docs/SEGURIDAD.md`.

## Registro de cambios

Agregue una entrada bajo `[Sin publicar]` en `CHANGELOG.md` por cada cambio visible.
