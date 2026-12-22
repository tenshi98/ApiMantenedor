# ClientBravum (API Mantenedor)

API REST construida con ASP.NET Web API 2 sobre .NET Framework 4.8 para el mantenimiento (CRUD) de catálogos de la plataforma: usuarios, roles y permisos, sucursales y horarios, productos, tipos de oferta comercial, tipos de cualidades funcionales, tipos de secciones, unidades de medida, "tabla de tablas" y elementos en cuarentena. Los datos residen en SQL Server y se acceden con Entity Framework 6 (modelo EDMX Database First) y procedimientos almacenados.

## Tabla de Contenidos

- [Tecnologías utilizadas](#tecnologías-utilizadas)
- [Credenciales utilizadas](#credenciales-utilizadas)
- [Características](#características)
- [Requisitos](#requisitos)
- [Instalación](#instalación)
- [Scripts para crear la base de datos](#scripts-para-crear-la-base-de-datos)
- [Configuración](#configuración)
- [Cómo ejecutar el proyecto](#cómo-ejecutar-el-proyecto)
- [Ejemplos de uso](#ejemplos-de-uso)
- [Estructura de carpetas completa](#estructura-de-carpetas-completa)
- [Explicación breve de cada módulo](#explicación-breve-de-cada-módulo)
- [Migración a otras bases de datos](#migración-a-otras-bases-de-datos)
- [Solución de problemas](#solución-de-problemas)
- [Notas adicionales](#notas-adicionales)

Documentación complementaria: [API](docs/API.md) · [Diagrama ER](docs/DIAGRAMA_ER.md) · [Despliegue en IIS](docs/DESPLIEGUE.md) · [Seguridad](docs/SEGURIDAD.md) · [Colección Postman](docs/postman_collection.json) · [Cambios](CHANGELOG.md) · [Contribuir](CONTRIBUIR.md)

## Tecnologías utilizadas

| Tecnología | Versión / detalle | Origen |
|---|---|---|
| .NET Framework | 4.8 (`TargetFrameworkVersion v4.8`); `Web.config` declara `targetFramework="4.7.2"` | `*.csproj`, `Web.config` |
| ASP.NET Web API 2 | System.Web.Http 5.2.7 (enrutamiento por atributos + ruta `api/{controller}/{id}`) | `WebApiConfig.cs` |
| Entity Framework | 6.4.4, Database First (`BravumModel.edmx`) con SQL Server | `packages.config` |
| Microsoft.AspNet.WebApi.Cors | 5.2.7 | `ClientBravum.csproj` |
| Swashbuckle.Core | 5.6.0 (Swagger UI, solo en `ClientBravum`) | `SwaggerConfig.cs` |
| Newtonsoft.Json | 12.0.2 (API) / 7.0.1 (CommonUtility) | `*.csproj` |
| ADO.NET (`System.Data.SqlClient`) | Clase `Connector` | `ClientBravum.CommonUtility` |
| SQL Server | Procedimientos almacenados + tablas | `BravumModel.edmx` |
| IIS | Hospedaje | `Web.config` |

## Credenciales utilizadas

Valores tal cual aparecen en los archivos de configuración del repositorio.

| Recurso | Valor | Archivo de origen |
|---|---|---|
| Servidor SQL Server | `198.59.144.4` | `ClientBravum/Web.config` (`appSettings/strconn` y `connectionStrings/BravumEntities`) |
| Base de datos | `bravumcl_main` | `ClientBravum/Web.config` |
| Usuario | `bravumcl_main` | `ClientBravum/Web.config` |
| Contraseña | `Bravum2022..` | `ClientBravum/Web.config` |
| Cadena `strconn` | `Server=198.59.144.4;Database=bravumcl_main;User Id=bravumcl_main;Password=Bravum2022..` | `ClientBravum/Web.config` |
| Cadena EF `BravumEntities` | `data source=198.59.144.4;initial catalog=bravumcl_main;user id=bravumcl_main;password=Bravum2022..;MultipleActiveResultSets=True;App=EntityFramework` | `ClientBravum/Web.config` |
| Conexión comentada (alterna) | `Server=EC2AMAZ-BDFHV0B;Database=Bravum;Trusted_Connection=True;` (autenticación integrada) | `ClientBravum/Web.config` (comentario) |
| Conexión de diseño EF | `data source=DESKTOP-APPCBV5\SQLEXPRESS;initial catalog=Bravum;persist security info=True;user id=root` (sin contraseña) | `ClientBravum.Modelo/App.Config` |
| Token de respuesta | `GetOtaskngfsdapki` (valor fijo devuelto en el campo `token`) | `ClientBravum.CommonUtility/GetToken.cs` |

> Advertencia: estos secretos están en texto plano. No los versione y rótelos; ver [docs/SEGURIDAD.md](docs/SEGURIDAD.md). La API no valida el token ni exige autenticación en sus endpoints.

## Características

- API REST bajo `api/v1/...` (algunos controladores sin prefijo, ver [docs/API.md](docs/API.md)).
- CRUD de usuarios (alta, listado, login), roles por usuario, roles y permisos (con matriz Create/Read/Update/Delete).
- Gestión de sucursales (`AtributosComercio`) con horarios por día (`Horarios_Sucursal`).
- Catálogos: tipos de oferta comercial, tipos de cualidades funcionales, tipos de sección, unidades de medida y "tabla de tablas" multi-idioma.
- Manejo de "cuarentena" (elementos pendientes de aprobación) para ofertas, cualidades y categorías.
- Respuesta estándar `ResponseDTO<T>` (`error`, `message`, `token`, `details`).
- CORS habilitado (`*`, métodos `POST, GET`) en varios controladores.
- Documentación Swagger en `/swagger` (proyecto `ClientBravum`).
- Acceso a datos mediante procedimientos almacenados (EF6) y utilitario ADO.NET (`Connector`).

## Requisitos

- Windows con Visual Studio 2019/2022 (carga de trabajo "ASP.NET y desarrollo web") o MSBuild equivalente.
- .NET Framework 4.8 Developer Pack.
- NuGet (restauración de paquetes; carpeta `packages/` no se versiona).
- SQL Server (2012 o superior) con la base y los procedimientos almacenados requeridos.
- IIS Express o IIS 8+ con ASP.NET 4.x para ejecutar.

## Instalación

1. Clonar el repositorio.
2. Abrir `ClientBravum.sln` en Visual Studio.
3. Restaurar paquetes NuGet (clic derecho en la solución > Restaurar paquetes NuGet, o `nuget restore ClientBravum.sln`).
4. Copiar `ClientBravum/Web.config.example` a `ClientBravum/Web.config` y completar la cadena de conexión.
5. Crear la base de datos (sección siguiente).
6. Compilar: `msbuild ClientBravum.sln /p:Configuration=Release`.

## Scripts para crear la base de datos

> IMPORTANTE: el repositorio no contiene scripts `.sql`. El DDL siguiente fue **reconstruido (inferido)** a partir del modelo EDMX (`ClientBravum.Modelo/BravumModel.edmx`) y de las clases de resultado de los procedimientos almacenados. **Debe validarse** contra la base real antes de usarse. Los tipos, longitudes y nombres marcados como "supuesto" no están en el repositorio.

Las 6 tablas con `-- EDMX` están definidas en el modelo; las demás se infieren de las columnas que devuelven los procedimientos (`SPLISTA_*`). Los procedimientos almacenados (47 declarados en el EDMX, p. ej. `SPCREA_USUARIO`, `SPCONSULTA_USUARIO`, `SPLISTA_ROLES`, `SPCREA_TABLA_TABLA`) **no** se reconstruyen aquí porque su cuerpo no está en el repositorio.

```sql
-- Base de datos (nombre tomado de la configuración)
CREATE DATABASE bravumcl_main;
GO
USE bravumcl_main;
GO

-- EDMX: AtributosComercio (sucursales)
CREATE TABLE dbo.AtributosComercio (
    IdRegistro            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdComercio            INT           NOT NULL,
    NombreSucursal        NVARCHAR(MAX) NOT NULL,
    Aforo                 INT           NOT NULL,
    NumerodeMesas         INT           NOT NULL,
    ReparticionPropina    INT           NOT NULL,
    EstadoenlaPlataforma  INT           NOT NULL,
    Delivery              INT           NOT NULL,
    TakeAway              INT           NOT NULL,
    EstacionamientoPropio INT           NOT NULL,
    Terraza               INT           NOT NULL,
    PetFriendly           INT           NOT NULL,
    DietasEspeciales      INT           NOT NULL,
    MediosdePago          INT           NOT NULL,
    Imagen                NVARCHAR(MAX) NOT NULL,
    ImagenxSucursal       NVARCHAR(MAX) NOT NULL,
    Estatus               BIT           NULL,
    Direccion             VARCHAR(200)  NULL,
    DepartamentoOficina   VARCHAR(200)  NULL
);

-- EDMX: Horarios_Sucursal
CREATE TABLE dbo.Horarios_Sucursal (
    Id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdSucursal INT         NULL,
    HoraInicio VARCHAR(10) NULL,
    HoraFin    VARCHAR(10) NULL,
    Lunes BIT NULL, Martes BIT NULL, Miercoles BIT NULL, Jueves BIT NULL,
    Viernes BIT NULL, Sabado BIT NULL, Domingo BIT NULL,
    Estatus    BIT NULL,
    CONSTRAINT FK_Horarios_Sucursal_AtributosComercio
        FOREIGN KEY (IdSucursal) REFERENCES dbo.AtributosComercio (IdRegistro)
);

-- EDMX: Permisos
CREATE TABLE dbo.Permisos (
    IdPermiso   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre      VARCHAR(200) NULL,
    Descripcion VARCHAR(MAX) NULL,
    Estatus     BIT NULL
);

-- EDMX: Roles
CREATE TABLE dbo.Roles (
    Id      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre  VARCHAR(100) NULL,
    Estatus BIT NULL
);

-- EDMX: Roles_Permisos
CREATE TABLE dbo.Roles_Permisos (
    IdRolPermiso INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdRol        INT NULL,
    IdPermiso    INT NULL,
    [Create] BIT NULL, [Read] BIT NULL, [Update] BIT NULL, [Delete] BIT NULL,
    Estatus      BIT NULL,
    CONSTRAINT FK_Roles_Permisos_Roles    FOREIGN KEY (IdRol)     REFERENCES dbo.Roles (Id),
    CONSTRAINT FK_Roles_Permisos_Permisos FOREIGN KEY (IdPermiso) REFERENCES dbo.Permisos (IdPermiso)
);

-- EDMX: TabladeTablas (catálogo multi-idioma)
CREATE TABLE dbo.TabladeTablas (
    IdRegistro       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdTabla          INT           NOT NULL,
    IdIdioma         VARCHAR(20)   NULL,
    Codigo           NVARCHAR(MAX) NOT NULL,
    DescripcionCorta NVARCHAR(MAX) NOT NULL,
    DescripcionLarga NVARCHAR(MAX) NOT NULL,
    Valor1           INT NOT NULL,
    Valor2           INT NOT NULL,
    Estatus          BIT NULL
);

-- INFERIDO (supuesto): usuarios (SPCONSULTA_USUARIO / SPLISTA_USUARIOS / SPCREA_USUARIO)
CREATE TABLE dbo.Usuarios (
    Id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre     VARCHAR(100) NULL,
    APaterno   VARCHAR(100) NULL,
    AMaterno   VARCHAR(100) NULL,
    Correo     VARCHAR(200) NULL,
    Contraseña VARCHAR(200) NULL,
    Estatus    BIT NULL
);

-- INFERIDO (supuesto): roles por usuario (SPLISTA_ROLES_X_USUARIO / SPCREA_ROL_USUARIO)
CREATE TABLE dbo.Roles_Usuarios (
    Id        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdUsuario INT NULL,
    IdRol     INT NULL,
    Estatus   BIT NULL,
    CONSTRAINT FK_Roles_Usuarios_Usuarios FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuarios (Id),
    CONSTRAINT FK_Roles_Usuarios_Roles    FOREIGN KEY (IdRol)     REFERENCES dbo.Roles (Id)
);

-- INFERIDO (supuesto): tipos de comercio (SPLISTA_TIPO_COMERCIO)
CREATE TABLE dbo.TipoComercio (
    IdComercio     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    NombreComercio VARCHAR(200) NULL
);

-- INFERIDO (supuesto): productos (SPLISTA_PRODUCTOS / SPEDITA_PRODUCTOS)
CREATE TABLE dbo.Productos (
    IdProducto            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdCategoria           INT NOT NULL,
    Nombre                VARCHAR(200) NULL,
    Descripcion           VARCHAR(MAX) NULL,
    IdIdioma              VARCHAR(20) NULL,
    NombredeFantasiaInterno VARCHAR(200) NULL,
    ControlaInventario    INT NOT NULL,
    ProductoFisico        INT NOT NULL,
    RecintodePreparacion  INT NOT NULL,
    FotoPrincipalAlta     VARCHAR(MAX) NULL,
    EstadoPlataforma      INT NOT NULL,
    Despacho              INT NOT NULL,
    TiempoPreparacion     INT NOT NULL,
    IdComercio            INT NULL,
    Estatus               BIT NULL,
    CONSTRAINT FK_Productos_TipoComercio FOREIGN KEY (IdComercio) REFERENCES dbo.TipoComercio (IdComercio)
);

-- INFERIDO (supuesto): tipos de oferta comercial (SPLISTA_TIPO_OFERTA_COMERCIALES)
CREATE TABLE dbo.TipoOfertaComercial (
    IdOferta       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TipoDeComercio INT NOT NULL,
    IdPais         DECIMAL(18,0) NOT NULL,
    IdIdioma       VARCHAR(20) NULL,
    Nombre         VARCHAR(200) NULL,
    IdComercio     INT NOT NULL,
    Cuarentena     INT NOT NULL,
    Estatus        BIT NULL
);

-- INFERIDO (supuesto): tipos de cualidades funcionales (SPLISTA_TIPO_CUALIDADES)
CREATE TABLE dbo.TipoCualidades (
    IdCualidad           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TipodeComercio       INT NOT NULL,
    IdIdioma             VARCHAR(20) NULL,
    Nombre               VARCHAR(200) NULL,
    IdTipoUnidaddeMedida INT NOT NULL,
    Buscable             INT NOT NULL,
    Alergeno             INT NOT NULL,
    Logo                 VARCHAR(MAX) NULL,
    Cuarentena           INT NOT NULL,
    Id                   INT NULL,
    Estatus              BIT NULL
);

-- INFERIDO (supuesto): tipos de secciones (SPLISTA_TIPO_SECCIONES)
CREATE TABLE dbo.TipoSecciones (
    IdSeccion    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdIdioma     VARCHAR(20) NULL,   -- el resultado del SP lo expone como INT; validar
    TipoComercio INT NOT NULL,
    Ubicacion    INT NOT NULL,
    Nombre       VARCHAR(200) NULL,
    Cuarentena   INT NOT NULL,
    IconoOn      VARCHAR(MAX) NULL,
    IconoOff     VARCHAR(MAX) NULL,
    Estatus      BIT NULL
);

-- INFERIDO (supuesto): unidades de medida (SPLISTA_UNIDADES_MEDIA_* / SPAGREGA_UNIDAD_DE_MEDIDA)
CREATE TABLE dbo.UnidadesMedida (
    IdUnidad              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdTipoUnidadMedia     INT NOT NULL,   -- referencia lógica a TabladeTablas.IdRegistro
    Sigla                 VARCHAR(50) NULL,
    MetricoAnglosajon     INT NOT NULL,
    CoeficienteConversion DECIMAL(18,6) NULL,
    Descripcion           VARCHAR(200) NULL,
    Adicion               DECIMAL(18,6) NULL
);

-- INFERIDO (supuesto): categorías en cuarentena (splista_cuarentena_tipo_categoria)
CREATE TABLE dbo.Categorias (
    IdRegistro INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdPais     VARCHAR(20) NULL,
    IdIdioma   VARCHAR(20) NULL,
    Id         INT NULL,
    Nivel      INT NULL,
    IdPadre    INT NULL,
    Nombre     VARCHAR(200) NULL,
    IdComercio INT NOT NULL,
    Cuarentena INT NOT NULL
);
GO
```

Procedimientos almacenados que la aplicación invoca (existencia verificada en `BravumModel.edmx` / `BravumModel.Context.cs`): `SPCREA_USUARIO`, `SPCONSULTA_USUARIO`, `SPLISTA_USUARIOS`, `SPLISTA_ROLES`, `SPLISTA_ROLES_X_USUARIO`, `SPCREA_ROL_USUARIO`, `SPEDITA_ROL`, `SP_DELETE_ROL`, `SPLISTA_PERMISOS`, `SPCREA_ROLPERMISO`, `SPELIMINA_ROL_PERMISO`, `SPELIMINAPERMISOS_POR_ROL`, `SPLISTA_TABLA_TABLA`, `SPLISTA_TABLA_TABLA_POR_ID`, `SPCREA_TABLA_TABLA`, `SPACTUALIZA_TABLA_TABLA`, `SPELIMINAR_ELEMENTO_TABLA_DE_TABLA`, `SPLISTA_TIPO_COMERCIO`, `SPLISTA_TIPO_OFERTA_COMERCIALES`, `SPCREA_TIPO_OFERTA_COMERCIAL`, `SPELIMINA_TIPO_DE_OFERTA_COMERCIAL`, `SPLISTA_TIPO_CUALIDADES`, `SPCREA_TIPO_CUALIDAD`, `SPEDITA_TIPO_CUALIDAD`, `SPELIMINA_TIPO_CUALIDAD`, `SPLISTA_TIPO_SECCIONES`, `SPCREA_TIPO_SECCIONES`, `SPEDITA_TIPO_SECCIONES`, `SPELIMINA_TIPO_SECCIONES`, `SPAGREGA_UNIDAD_DE_MEDIDA`, `SPEDITA_TUNIDAD_MEDIDA`, `SPELIMINA_UNIDAD_DE_MEDIDA`, `SPLISTA_PRODUCTOS`, `SPEDITA_PRODUCTOS`, `SPELIMINA_SUCURSAL`, `SPELIMINA_HORARIOS`, `spedita_cuarentena`, `spedita_cuarentena_categoria`, `splista_cuarentena_cualidades_funcionales`, `splista_cuarentena_tipo_categoria`, entre otros (lista completa: ver el EDMX).

## Configuración

Toda la configuración está en `ClientBravum/Web.config` (plantilla sin secretos: `ClientBravum/Web.config.example`).

| Clave | Ubicación | Descripción |
|---|---|---|
| `strconn` | `appSettings` | Cadena ADO.NET usada por `Connector` (CommonUtility) |
| `BravumEntities` | `connectionStrings` | Cadena Entity Framework (con `metadata=res://*/BravumModel...`) |
| `compilation debug="true"` | `system.web` | Cambiar a `false` en producción |
| Redirecciones de ensamblados | `runtime/assemblyBinding` | Newtonsoft.Json 12, Web API/MVC 5.2.7 |

Los archivos `Web.Debug.config` y `Web.Release.config` contienen solo el ejemplo de transformación predeterminado de Visual Studio.

## Cómo ejecutar el proyecto

1. Establecer `ClientBravum` como proyecto de inicio.
2. Ejecutar con IIS Express (F5 / Ctrl+F5).
3. Abrir `http://localhost:<puerto>/swagger` para ver la documentación interactiva.
4. Probar un endpoint, p. ej. `GET http://localhost:<puerto>/api/v1/permissions`.

Para IIS ver [docs/DESPLIEGUE.md](docs/DESPLIEGUE.md).

## Ejemplos de uso

Sustituya `{{baseUrl}}` por la URL de la aplicación (p. ej. `http://localhost:5000`).

```bash
# Login
curl -X POST "{{baseUrl}}/api/v1/login" -H "Content-Type: application/json" \
  -d '{"email":"usuario@ejemplo.com","password":"secreto"}'

# Crear usuario
curl -X POST "{{baseUrl}}/api/v1/users" -H "Content-Type: application/json" \
  -d '{"name":"Ana","firstName":"Pérez","lastName":"Gómez","email":"ana@ejemplo.com","password":"secreto"}'

# Listar usuarios con roles
curl "{{baseUrl}}/api/v1/users"

# Listar permisos
curl "{{baseUrl}}/api/v1/permissions"

# Crear rol con permisos
curl -X POST "{{baseUrl}}/api/v1/RolesPermission" -H "Content-Type: application/json" \
  -d '{"name":"Administrador","permissions":[{"idPermission":1,"create":true,"read":true,"update":true,"delete":false}]}'

# Listar sucursales (sin prefijo api/v1)
curl "{{baseUrl}}/branches"

# Eliminar sucursal (se usa GET)
curl "{{baseUrl}}/deleteBranch/5"
```

Respuesta típica:

```json
{ "error": false, "message": "Acceso correcto", "token": "GetOtaskngfsdapki", "details": { "id": 1, "name": "Ana Pérez", "email": "ana@ejemplo.com" } }
```

Todos los endpoints están en [docs/API.md](docs/API.md) y en la [colección Postman](docs/postman_collection.json).

## Estructura de carpetas completa

Se omiten `bin/`, `obj/` y `packages/`.

```
ApiMantenedor/
├── ClientBravum.sln
├── README.md
├── CHANGELOG.md
├── CONTRIBUIR.md
├── .gitignore
├── docs/
│   ├── API.md
│   ├── DESPLIEGUE.md
│   ├── DIAGRAMA_ER.md
│   ├── SEGURIDAD.md
│   └── postman_collection.json
├── ClientBravum/                     (en la .sln - API Web con Swagger)
│   ├── ClientBravum.csproj
│   ├── Global.asax / Global.asax.cs
│   ├── Web.config / Web.Debug.config / Web.Release.config / Web.config.example
│   ├── packages.config
│   ├── App_Start/ (WebApiConfig.cs, SwaggerConfig.cs)
│   ├── Properties/AssemblyInfo.cs
│   ├── Controllers/ (BranchesController, PermissionController, ProductController,
│   │                 QuarantineController, TableOfTableController, TypeCommercialOfferController,
│   │                 TypeFunctionalQualityController, TypeOfSectionsController,
│   │                 UnityMesurementController, UserController)
│   └── Models/ (BranchModel, PermissionsModel, ProductModel, QuarantineModel, TableOfTableModel,
│                TypeCommercialOfferModel, TypeFunctionalQualityModel, TypeOfSectionModel,
│                UnityMesurementModel, UserModel)
├── ClientBravum.Data/                (en la .sln - servicios de acceso a datos)
│   ├── ClientBravum.Data.csproj, App.config, packages.config, Properties/
│   ├── Interfaces/ (I*Service.cs, 10 archivos)
│   └── Implementations/ (*Service.cs, 10 archivos)
├── ClientBravum.Modelo/              (en la .sln como "ClientBravum.Model" - EF6 Database First)
│   ├── ClientBravum.Model.csproj, App.Config, packages.config, Properties/
│   ├── BravumModel.edmx (+ .diagram), BravumModel.tt, BravumModel.Context.tt
│   ├── BravumModel.cs, BravumModel.Context.cs, BravumModel.Designer.cs
│   ├── Entidades: AtributosComercio, Horarios_Sucursal, Permisos, Roles, Roles_Permisos, TabladeTablas
│   └── Resultados de SP: SP*_Result.cs / splista_*_Result.cs
├── ClientBravum.Object/              (en la .sln como "ClientBravum.Objects" - DTOs)
│   ├── ClientBravum.Objects.csproj, App.config, packages.config, Properties/
│   └── *DTO.cs, User.cs, UserSession.cs, TypeFunctionalQuality.cs, CTypeFunctionalQuality.cs, ...
├── ClientBravum.CommonUtility/       (en la .sln)
│   ├── ClientBravum.CommonUtility.csproj, app.config, packages.config, Properties/
│   ├── Connector.cs
│   └── GetToken.cs
├── ClienteBravum/                    (NO está en la .sln)
├── ClientBravum.Objects/             (NO está en la .sln)
├── ClientBravum.Model/               (NO está en la .sln)
└── CommonUtility/                    (NO está en la .sln)
```

## Explicación breve de cada módulo

| Proyecto | Rol |
|---|---|
| `ClientBravum` | Capa web. Controladores Web API que delegan en clases `*Model`, que a su vez llaman a los servicios de `ClientBravum.Data`. Incluye Swagger y CORS. |
| `ClientBravum.Data` | Servicios singleton (`*Service`) con su interfaz. Usan `BravumEntities` (EF6) para invocar procedimientos almacenados y acceder a tablas, y construyen `ResponseDTO<T>`. |
| `ClientBravum.Modelo` (`ClientBravum.Model` en la .sln) | Modelo EF Database First: `BravumEntities`, 6 entidades y los resultados tipados de los procedimientos almacenados. |
| `ClientBravum.Object` (`ClientBravum.Objects` en la .sln) | DTOs de entrada/salida (`ResponseDTO<T>`, `UserSession`, `BranchOfficeDTO`, etc.). Usa nombres en inglés/camelCase. |
| `ClientBravum.CommonUtility` | `Connector` (ADO.NET con `strconn`: `DataConexion`, `DataInformation`, `DataInformationAsync`, `DataConexionNonQuery`) y `GetToken` (devuelve el token fijo). |

## Migración a otras bases de datos

El acceso depende de SQL Server (proveedor `System.Data.SqlClient`, procedimientos almacenados T-SQL, `BravumModel.edmx`). Para migrar:

- **PostgreSQL**: usar el DDL anterior cambiando `INT IDENTITY` por `GENERATED ALWAYS AS IDENTITY` (o `SERIAL`), `BIT` por `BOOLEAN`, `NVARCHAR(MAX)`/`VARCHAR(MAX)` por `TEXT`, `NVARCHAR` por `VARCHAR`. Reescribir los procedimientos como funciones/procedimientos PL/pgSQL. Proveedor EF6: `Npgsql.EntityFramework` (regenerar el EDMX; el existente es específico de SQL Server).
- **MySQL**: `INT AUTO_INCREMENT`, `BIT` a `TINYINT(1)`, `MAX` a `TEXT/LONGTEXT`; los identificadores `Create/Read/Update/Delete` requieren acentos graves. Proveedor: `MySql.Data.Entity` (EF6). Reescribir los procedimientos en el dialecto MySQL.
- **Oracle**: `NUMBER GENERATED AS IDENTITY`, `BIT` a `NUMBER(1)`, `VARCHAR` a `VARCHAR2`, `MAX` a `CLOB`; `Create/Read/Update/Delete` son palabras reservadas (usar comillas o renombrar). Proveedor: `Oracle.ManagedDataAccess.EntityFramework`. Reescribir los procedimientos en PL/SQL.
- Pasos comunes: (1) crear el esquema, (2) regenerar `BravumModel.edmx` con el nuevo proveedor o migrar a Code First, (3) actualizar `connectionStrings` y `entityFramework/providers` en `Web.config`, (4) reemplazar `SqlConnection`/`SqlParameter` en `Connector.cs` por la abstracción `DbConnection`/`DbProviderFactory`, (5) migrar los datos y validar.

## Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| `Cannot open database ... requested by the login` / error de red | Servidor inaccesible o credenciales inválidas | Verificar `strconn` y `BravumEntities`, firewall (puerto 1433) y el usuario SQL |
| `Could not find stored procedure 'SP...'` | Base sin los procedimientos | Crear los procedimientos en la base destino |
| `Unable to load the specified metadata resource` | Ensamblado del modelo EF no cargado o cadena con `metadata` incorrecta | Comprobar que `ClientBravum.Modelo` se compila y que la cadena conserva `res://*/BravumModel...` |
| 404 en un endpoint | El controlador no tiene prefijo `api/v1` | Ver rutas exactas en [docs/API.md](docs/API.md) (`/branches`, `/products`, `/quarantine`, `/sections`) |
| 404 al eliminar con DELETE | Las eliminaciones usan `GET` | Usar `GET /api/v1/Delete.../{id}` |
| Error de CORS | Solo algunos controladores declaran `[EnableCors]` | Agregar el atributo o `config.EnableCors()` |
| Paquetes faltantes al compilar | `packages/` no versionada | Restaurar NuGet |
| Error de versión de Newtonsoft.Json | Versiones 12.0.2 y 7.0.1 mezcladas | Verificar `bindingRedirect` en `Web.config` |

## Notas adicionales

- **Proyectos incluidos en `ClientBravum.sln`**: `ClientBravum.Objects` (carpeta `ClientBravum.Object/`, archivo `ClientBravum.Objects.csproj`), `ClientBravum.Model` (carpeta `ClientBravum.Modelo/`, archivo `ClientBravum.Model.csproj`), `ClientBravum.Data`, `ClientBravum.CommonUtility` y `ClientBravum`.
- **Carpetas que NO están en la `.sln`**:
  - `ClienteBravum/`: proyecto web paralelo (usa MVC/Bundles, sin Swagger, con `Web.config` distinto). Referencia a `ClientBravum.Object`, `ClientBravum.Data` y `ClientBravum.CommonUtility`.
  - `ClientBravum.Objects/`: variante de DTOs cuyo `.csproj` (`ClientBravum.Objectos.csproj`) es un stub de 130 bytes y sin `Properties`, `packages.config` ni `CQuarantineDTO.cs`; varios DTOs difieren de `ClientBravum.Object/`.
  - `ClientBravum.Model/`: contiene solo un `ClientBravum.Model.csproj` de tipo SDK (`net5.0`) vacío.
  - `CommonUtility/`: `CommonUtility.csproj` SDK (`net5.0`) vacío y un `GetToken.cs` (namespace `CommonUtility`) que genera un token en Base64 a partir de fecha UTC + GUID; difiere del `GetToken` de `ClientBravum.CommonUtility`, que devuelve un valor fijo.
- Los nombres de carpeta y de ensamblado no coinciden en algunos casos (`ClientBravum.Modelo` -> ensamblado `ClientBravum.Modelo`, proyecto `ClientBravum.Model`; `ClientBravum.Object` -> `ClientBravum.Objects`).
- Las operaciones de eliminación se exponen como `GET`; CORS permite solo `POST, GET`.
- La contraseña se envía/consulta tal cual a los procedimientos (`SPCREA_USUARIO`, `SPCONSULTA_USUARIO`); el modelo devuelve la columna `Contraseña`.
- No hay pruebas automatizadas en el repositorio.
- **Seguridad**: las credenciales listadas arriba son reales y están en `Web.config`. No las versione, rótelas y use `Web.config.example` (ver [docs/SEGURIDAD.md](docs/SEGURIDAD.md)).
