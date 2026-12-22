# Seguridad

## Credenciales expuestas

`ClientBravum/Web.config` contiene en texto plano la conexión a SQL Server (servidor, base de datos, usuario y contraseña) en las claves `appSettings/strconn` y `connectionStrings/BravumEntities`. `ClientBravum.Modelo/App.Config` contiene además una conexión de diseño con un usuario local. Estos valores se consideran comprometidos desde el momento en que forman parte de un repositorio.

### Rotación (acciones recomendadas)

1. Cambiar de inmediato la contraseña del usuario SQL configurado y verificar sus permisos (principio de mínimo privilegio: solo ejecutar los procedimientos y leer/escribir las tablas necesarias).
2. Revisar los registros de acceso del servidor SQL en busca de usos no autorizados.
3. Actualizar el `Web.config` del servidor con la nueva credencial.
4. Eliminar los secretos del historial del repositorio (por ejemplo con `git filter-repo`) y forzar la rotación incluso después de limpiar, ya que el historial pudo ser clonado.
5. Restringir el acceso al puerto 1433 por IP (lista blanca) o por VPN; evitar exponer SQL Server directamente a Internet.

## Mover los secretos fuera del código

- Mantener únicamente `Web.config.example` (con placeholders) en el repositorio; `Web.config` real queda en `.gitignore`.
- En IIS, usar variables de entorno del grupo de aplicaciones o un archivo externo referenciado con `configSource` / `file`:
  ```xml
  <appSettings file="secretos\appSettings.config" />
  <connectionStrings configSource="secretos\connectionStrings.config" />
  ```
  (Las rutas son relativas al directorio de la aplicación; agregue `secretos/` al `.gitignore`.)
- Cifrar secciones con `aspnet_regiis -pef "connectionStrings" <ruta_del_sitio>`.
- Preferir autenticación integrada de Windows con una cuenta de servicio dedicada cuando sea posible.
- En CI/CD, inyectar los valores desde el gestor de secretos de la plataforma.

## Qué no versionar

- `Web.config` / `App.config` con credenciales, `*.pubxml` con contraseñas, `*.user`, `.env`.
- Carpetas `bin/`, `obj/`, `packages/`, `.vs/`.
- Respaldos de base de datos y volcados con datos reales.
- Certificados y llaves privadas.

## Observaciones sobre el código

- La API no tiene autenticación ni autorización: los endpoints son públicos y el campo `token` de `ResponseDTO` no se valida. `GetToken` devuelve un valor fijo (`ClientBravum.CommonUtility`).
- Las contraseñas de usuarios se envían a los procedimientos almacenados (`SPCREA_USUARIO`, `SPCONSULTA_USUARIO`) tal cual; verifique si se almacenan con hash. Las consultas de usuarios devuelven la columna `Contraseña`.
- CORS permite cualquier origen (`*`) en los controladores que lo declaran.
- Las operaciones destructivas usan `GET`, lo que facilita su ejecución accidental o mediante enlaces (CSRF).
- Se recomienda: HTTPS obligatorio, autenticación por token (JWT/OAuth2), hash de contraseñas (bcrypt/PBKDF2), limitar CORS, y `compilation debug="false"` en producción.
