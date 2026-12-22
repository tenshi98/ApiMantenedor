# Despliegue en IIS

## Requisitos del servidor

- Windows Server con IIS 8 o superior.
- Características de IIS: Servidor web > Desarrollo de aplicaciones > ASP.NET 4.8, Extensibilidad de .NET 4.8, Extensiones ISAPI y filtros ISAPI.
- .NET Framework 4.8 (runtime).
- Acceso de red al servidor SQL Server (puerto TCP 1433 por defecto) y base de datos con tablas y procedimientos almacenados.

## Publicación

1. Compile en Release: `msbuild ClientBravum.sln /p:Configuration=Release`.
2. Publique el proyecto `ClientBravum` (Visual Studio > Publicar > Carpeta) o con MSBuild:
   `msbuild ClientBravum\ClientBravum.csproj /p:Configuration=Release /p:DeployOnBuild=true /p:WebPublishMethod=FileSystem /p:publishUrl=C:\publicar\ClientBravum`
3. Copie la carpeta publicada al servidor, p. ej. `C:\inetpub\wwwroot\ClientBravum`.
4. Cree el `Web.config` a partir de `Web.config.example` en el destino, con las cadenas de conexión reales, y establezca `<compilation debug="false" ...>`.

## Sitio y grupo de aplicaciones

1. En el Administrador de IIS cree un grupo de aplicaciones: versión de .NET CLR `v4.0`, modo de canalización `Integrado`.
2. Cree un sitio o aplicación apuntando a la carpeta publicada y asígnele ese grupo.
3. Si usa autenticación integrada contra SQL Server, ejecute el grupo con una identidad con acceso a la base; con usuario/contraseña SQL no es necesario.
4. Otorgue permisos de lectura a la identidad del grupo sobre la carpeta del sitio.
5. Si el sitio se publica como aplicación, la URL base será `http://servidor/ClientBravum` y los endpoints quedarán bajo ella (p. ej. `/ClientBravum/api/v1/permissions`).

## Verificación

- `GET http://servidor/ClientBravum/swagger` muestra la documentación.
- `GET http://servidor/ClientBravum/api/v1/permissions` responde JSON.

## HTTPS

Enlace el sitio con un certificado TLS y redirija HTTP a HTTPS (módulo URL Rewrite). Los endpoints no tienen autenticación, por lo que se recomienda restringirlos por red o proxy inverso.

## Configuración recomendada de producción

- `compilation debug="false"`.
- Deshabilitar Swagger en producción si no se requiere (`SwaggerConfig.cs` se registra vía `PreApplicationStartMethod`).
- Restringir el origen de `[EnableCors("*", ...)]` a dominios conocidos.
- Guardar secretos fuera del `Web.config` versionado (ver [SEGURIDAD.md](SEGURIDAD.md)).
- Habilitar registro de IIS y monitoreo del grupo de aplicaciones.

## Problemas frecuentes

| Problema | Solución |
|---|---|
| HTTP 500.19 / handler no encontrado | Instalar ASP.NET 4.8 en IIS y usar modo integrado |
| HTTP 404 en rutas sin extensión | Verificar el handler `ExtensionlessUrlHandler-Integrated-4.0` y el modo integrado |
| Error al conectar con SQL Server | Revisar cadenas de conexión, firewall y credenciales |
| `Could not load file or assembly` | Publicar con todas las dependencias (carpeta `bin`) y revisar `bindingRedirect` |
