# API de ClientBravum

Referencia de endpoints. Base: `{{baseUrl}}` (p. ej. `http://localhost:5000`). Swagger UI: `{{baseUrl}}/swagger`.

## Convenciones

- Formato JSON (`Content-Type: application/json`).
- Salvo indicación, la respuesta HTTP es `200 OK` con el envoltorio `ResponseDTO<T>`: `{ "error": bool, "message": string, "token": string, "details": T }`. Los errores de negocio se devuelven con `error: true` y `message` (HTTP 200).
- No hay autenticación: ningún endpoint valida el campo `token`.
- Las eliminaciones se exponen como `GET`.
- Los controladores `UserController`, `PermissionController`, `TableOfTableController`, `TypeCommercialOfferController`, `TypeFunctionalQualityController` y `UnityMesurementController` usan `[RoutePrefix("api/v1")]` y `[EnableCors("*", "Accept, Origin, Content-Type", "POST, GET")]`. `BranchesController`, `ProductController`, `QuarantineController` y `TypeOfSectionsController` no tienen prefijo ni CORS.
- Además existe la ruta por convención `api/{controller}/{id}` (`WebApiConfig.cs`).
- Los parámetros `{id}` de ruta son enteros.


## UserController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| POST | `/api/v1/users` | Crear usuario | cuerpo JSON (ver ejemplo) | `ResponseDTO<UserInformationDTO>` |
| GET | `/api/v1/users` | Listar usuarios con sus roles | - | `ResponseDTO<List<RolxUserDTO>>` |
| POST | `/api/v1/login` | Iniciar sesión | cuerpo JSON (ver ejemplo) | `ResponseDTO<User>` |
| POST | `/api/v1/CreateRolxUser` | Crear usuario y asignar roles | cuerpo JSON (ver ejemplo) | `ResponseDTO<CRolxUsuarioDTO>` |

## PermissionController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| GET | `/api/v1/permissions` | Listar permisos | - | `ResponseDTO<List<LPermissionDTO>>` |
| GET | `/api/v1/RolesPermission` | Listar roles con sus permisos | - | `ResponseDTO<List<PermissionsRolesDTO>>` |
| POST | `/api/v1/RolesPermission` | Crear rol con permisos | cuerpo JSON (ver ejemplo) | `ResponseDTO<CPermissionRolDTO>` |
| POST | `/api/v1/UpdateRolesPermission` | Actualizar rol y permisos | cuerpo JSON (ver ejemplo) | `ResponseDTO<UPermissionsRolDTO>` |
| GET | `/api/v1/DeleteRolesPermission/{idRol}/{idPermission}` | Quitar un permiso de un rol | `idRol` (ruta, int), `idPermission` (ruta, int) | `ResponseDTO<PermissionsRolesDTO>` |
| GET | `/api/v1/DeleteRolPermission/{idRol}` | Quitar todos los permisos de un rol | `idRol` (ruta, int) | `ResponseDTO<List<User>>` |
| GET | `/api/v1/DeleteRol/{idRol}` | Eliminar un rol | `idRol` (ruta, int) | `ResponseDTO<PermissionsRolesDTO>` |

## TableOfTableController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| GET | `/api/v1/TableOfTableId` | Listar identificadores/nombres de tablas | - | `ResponseDTO<List<TableNameDTO>>` |
| GET | `/api/v1/TableOfTable` | Listar elementos de la tabla de tablas | - | `ResponseDTO<List<CTableOfTableDTO>>` |
| GET | `/api/v1/TableOfTable/{id}` | Listar elementos por id de tabla | `id` (ruta, int) | `ResponseDTO<List<CTableOfTableDTO>>` |
| GET | `/api/v1/DeleteTableOfTable/{id}` | Eliminar elemento | `id` (ruta, int) | `ResponseDTO<CTableOfTableDTO>` |
| POST | `/api/v1/UpdateTableOfTable` | Actualizar elemento | cuerpo JSON (ver ejemplo) | `ResponseDTO<CTableOfTableDTO>` |
| POST | `/api/v1/TableOfTable` | Crear elemento | cuerpo JSON (ver ejemplo) | `ResponseDTO<TableOfTableDTO>` |
| GET | `/api/v1/count/{id}` | Indica si la tabla tiene elementos (bool, sin envoltorio) | `id` (ruta, int) | `bool` |

## TypeCommercialOfferController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| GET | `/api/v1/TypeCommercialOffer` | Listar tipos de oferta comercial | - | `ResponseDTO<List<CTypeCommercialOfferDTO>>` |
| POST | `/api/v1/TypeCommercialOffer` | Crear tipo de oferta comercial | cuerpo JSON (ver ejemplo) | `ResponseDTO<TypeCommercialOfferDTO>` |
| POST | `/api/v1/UpdateTypeCommercialOffer` | Actualizar tipo de oferta comercial | cuerpo JSON (ver ejemplo) | `ResponseDTO<CTypeCommercialOfferDTO>` |
| GET | `/api/v1/DeleteTypeCommercialOffer/{id}` | Eliminar tipo de oferta comercial | `id` (ruta, int) | `ResponseDTO<TypeCommercialOfferDTO>` |
| GET | `/api/v1/GetListTradeType` | Listar tipos de comercio | - | `ResponseDTO<List<TradeTypeDTO>>` |
| GET | `/api/v1/GetTypeCommercialOfferQuarentine` | Listar ofertas en cuarentena | - | `ResponseDTO<List<CTypeCommercialOfferDTO>>` |
| POST | `/api/v1/UpdateTypeCommercialOfferQuarentine/{quarentine}` | Actualizar cuarentena de ofertas (lista en el cuerpo) | `quarentine` (ruta, int); cuerpo JSON (ver ejemplo) | `ResponseDTO<CTypeCommercialOfferDTO>` |
| POST | `/api/v1/CreateTypeCommerciaQuarentine` | Crear ofertas en cuarentena (lista en el cuerpo) | cuerpo JSON (ver ejemplo) | `ResponseDTO<CTypeCommercialOfferDTO>` |

## TypeFunctionalQualityController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| GET | `/api/v1/TypeFunctionalQuality` | Listar cualidades funcionales | - | `ResponseDTO<List<TypeFunctionalQuality>>` |
| POST | `/api/v1/TypeFunctionalQuality` | Crear cualidad funcional | cuerpo JSON (ver ejemplo) | `ResponseDTO<CTypeFunctionalQuality>` |
| POST | `/api/v1/UpdateTypeFunctionalQuality` | Actualizar cualidad funcional | cuerpo JSON (ver ejemplo) | `ResponseDTO<TypeFunctionalQuality>` |
| GET | `/api/v1/DeleteTypeFunctionalQuality/{id}` | Eliminar cualidad funcional | `id` (ruta, int) | `ResponseDTO<TypeFunctionalQuality>` |
| GET | `/api/v1/TypeFunctionalQualityQuarentine` | Listar cualidades en cuarentena | - | `ResponseDTO<List<TypeFunctionalQuality>>` |
| POST | `/api/v1/UpdateTypeFunctionalQualityQuarentine/{quarentine}` | Actualizar cuarentena de cualidades (lista en el cuerpo) | `quarentine` (ruta, int); cuerpo JSON (ver ejemplo) | `ResponseDTO<CTypeFunctionalQuality>` |
| POST | `/api/v1/CreateFunctionalQualityQuarentine` | Crear cualidades en cuarentena (lista en el cuerpo) | cuerpo JSON (ver ejemplo) | `ResponseDTO<CTypeFunctionalQuality>` |

## UnityMesurementController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| GET | `/api/v1/UnitOfMeasurement` | Listar unidades de medida | - | `ResponseDTO<List<RUnitOfMeasurementDTO>>` |
| POST | `/api/v1/UnitOfMeasurement` | Crear unidad de medida | cuerpo JSON (ver ejemplo) | `ResponseDTO<UnitOfMeasurementDTO>` |
| POST | `/api/v1/UpdateUnitOfMeasurement` | Actualizar unidad de medida | cuerpo JSON (ver ejemplo) | `ResponseDTO<RUnitOfMeasurementDTO>` |
| GET | `/api/v1/DeleteUnitOfMeasurement/{idUnity}` | Eliminar unidad de medida | `idUnity` (ruta, int) | `ResponseDTO<RUnitOfMeasurementDTO>` |

## BranchesController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| GET | `/branches` | Listar sucursales con horarios | - | `ResponseDTO<List<BranchOfficeDTO>>` |
| POST | `/branches` | Crear/actualizar sucursal | cuerpo JSON (ver ejemplo) | `ResponseDTO<BranchOfficeDTO>` |
| GET | `/deleteBranch/{id}` | Eliminar sucursal | `id` (ruta, int) | `ResponseDTO<BranchOfficeDTO>` |

## ProductController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| GET | `/products` | Listar productos | - | `ResponseDTO<List<ProductDTO>>` |
| POST | `/products` | Actualizar producto | cuerpo JSON (ver ejemplo) | `ResponseDTO<ProductDTO>` |

## QuarantineController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| GET | `/quarantine` | Listar elementos en cuarentena | - | `List<QuarantineDTO> (sin envoltorio)` |
| POST | `/quarantine` | Editar estado de elementos en cuarentena (lista) | cuerpo JSON (ver ejemplo) | `bool (sin envoltorio)` |

## TypeOfSectionsController

| Método | Ruta | Descripción | Parámetros / cuerpo | Respuesta |
|---|---|---|---|---|
| POST | `/sections` | Crear tipo de sección | cuerpo JSON (ver ejemplo) | `ResponseDTO<TypeOfSectionsDTO>` |
| GET | `/sections` | Listar tipos de sección | - | `ResponseDTO<List<CTypeOfSectionsDTO>>` |
| GET | `/deleteSections/{id}` | Eliminar tipo de sección | `id` (ruta, int) | `ResponseDTO<TypeOfSectionsDTO>` |
| POST | `/updateSections` | Actualizar tipo de sección | cuerpo JSON (ver ejemplo) | `ResponseDTO<CTypeOfSectionsDTO>` |

## Ejemplos de cuerpo

`POST /api/v1/users`

```json
{
  "name": "Ana",
  "firstName": "Pérez",
  "lastName": "Gómez",
  "email": "ana@ejemplo.com",
  "password": "secreto"
}
```

`POST /api/v1/login`

```json
{
  "email": "ana@ejemplo.com",
  "password": "secreto"
}
```

`POST /api/v1/CreateRolxUser`

```json
{
  "idUser": 1,
  "name": "Ana",
  "firstName": "Pérez",
  "lastName": "Gómez",
  "email": "ana@ejemplo.com",
  "password": "secreto",
  "roles": [
    1,
    2
  ]
}
```

`POST /api/v1/RolesPermission`

```json
{
  "name": "Administrador",
  "permissions": [
    {
      "idPermission": 1,
      "create": true,
      "read": true,
      "update": true,
      "delete": false
    }
  ]
}
```

`POST /api/v1/UpdateRolesPermission`

```json
{
  "idRol": 1,
  "name": "Administrador",
  "permissions": [
    {
      "idPermission": 1,
      "create": true,
      "read": true,
      "update": true,
      "delete": true
    }
  ]
}
```

`POST /api/v1/UpdateTableOfTable`

```json
{
  "id": 1,
  "idTable": 1,
  "idLenguage": "es",
  "code": "C1",
  "shortDescription": "Corta",
  "longDescription": "Larga",
  "value1": 0,
  "value2": 0
}
```

`POST /api/v1/TableOfTable`

```json
{
  "idTable": 1,
  "idLenguage": "es",
  "code": "C1",
  "shortDescription": "Corta",
  "longDescription": "Larga",
  "value1": 0,
  "value2": 0
}
```

`POST /api/v1/TypeCommercialOffer`

```json
{
  "tradeType": 1,
  "idCountry": 56,
  "idLanguage": "es",
  "name": "Oferta",
  "idTrade": 1,
  "quarantine": 0
}
```

`POST /api/v1/UpdateTypeCommercialOffer`

```json
{
  "id": 1,
  "tradeType": 1,
  "idCountry": 56,
  "idLanguage": "es",
  "name": "Oferta",
  "idTrade": 1,
  "quarantine": 0
}
```

`POST /api/v1/UpdateTypeCommercialOfferQuarentine/{quarentine}`

```json
[
  {
    "id": 1,
    "tradeType": 1,
    "idCountry": 56,
    "idLanguage": "es",
    "name": "Oferta",
    "idTrade": 1,
    "quarantine": 0
  }
]
```

`POST /api/v1/TypeFunctionalQuality`

```json
{
  "idTypeTrade": 1,
  "idLanguage": "es",
  "name": "Vegano",
  "searchable": 1,
  "allergen": false,
  "logo": "logo.png",
  "idUnitMeasurement": 1
}
```

`POST /api/v1/UpdateTypeFunctionalQuality`

```json
{
  "id": 1,
  "idTypeTrade": 1,
  "idLanguage": "es",
  "name": "Vegano",
  "searchable": 1,
  "allergen": false,
  "logo": "logo.png",
  "idUnitMeasurement": 1,
  "tradeName": "",
  "unitMeasurementName": "",
  "check": false
}
```

`POST /api/v1/UpdateTypeFunctionalQualityQuarentine/{quarentine}`

```json
[
  {
    "id": 1,
    "idTypeTrade": 1,
    "idLanguage": "es",
    "name": "Vegano",
    "searchable": 1,
    "allergen": false,
    "logo": "logo.png",
    "idUnitMeasurement": 1,
    "tradeName": "",
    "unitMeasurementName": "",
    "check": true
  }
]
```

`POST /api/v1/UnitOfMeasurement`

```json
{
  "idTypeUnityOfMeasure": 1,
  "unitOfMeasurement": "Kilogramo",
  "initials": "kg",
  "metricAnglasajon": "1",
  "conversionCoefficient": 1.0,
  "add": 0,
  "max": 0,
  "min": 0,
  "hasMaxMin": false
}
```

`POST /api/v1/UpdateUnitOfMeasurement`

```json
{
  "idUnity": 1,
  "code": "KG",
  "tableName": "Masa",
  "idTypeUnityOfMeasure": 1,
  "unitOfMeasurement": "Kilogramo",
  "initials": "kg",
  "metricAnglasajon": "1",
  "conversionCoefficient": 1.0,
  "add": 0,
  "max": 0,
  "min": 0,
  "hasMaxMin": false
}
```

`POST /branches`

```json
{
  "idBranch": 1,
  "idCommerce": 1,
  "nameBranch": "Sucursal Centro",
  "capacity": 50,
  "tables": 10,
  "tipRepartition": 0,
  "stateInPlatform": 1,
  "delivery": 1,
  "takeAway": 1,
  "ownParking": 0,
  "terrace": 1,
  "petFriendly": 1,
  "specialDiets": 0,
  "paymentMethodts": 1,
  "image": "a.png",
  "imagexBranch": "b.png",
  "trace": 0,
  "hours": [
    {
      "index": 0,
      "timeStart": "09:00",
      "timeEnd": "18:00",
      "days": [
        {
          "day": "L",
          "value": true
        },
        {
          "day": "M",
          "value": true
        }
      ]
    }
  ]
}
```

`POST /products`

```json
{
  "idProduct": 1,
  "nameProduct": "Producto",
  "fancyName": "Nombre fantasía",
  "image": "foto.png"
}
```

`POST /quarantine`

```json
[
  {
    "idTable": 1,
    "idElement": 10,
    "status": 1
  }
]
```

`POST /sections`

```json
{
  "idLanguage": "es",
  "tradeType": 1,
  "ubication": "1",
  "name": "Entradas",
  "quarantine": "0",
  "iconOn": "on.png",
  "iconOff": "off.png"
}
```

`POST /updateSections`

```json
{
  "idSection": 1,
  "idLanguage": "es",
  "tradeType": 1,
  "ubication": "1",
  "name": "Entradas",
  "quarantine": "0",
  "iconOn": "on.png",
  "iconOff": "off.png"
}
```

## Notas sobre los DTOs

- `CTableOfTableDTO`, `CTypeCommercialOfferDTO`, `CTypeOfSectionsDTO` heredan de su DTO base y añaden `id` / `idSection`.
- `RUnitOfMeasurementDTO` hereda de `UnitOfMeasurementDTO` y añade `code`, `tableName`, `idUnity`.
- `TypeFunctionalQuality` hereda de `CTypeFunctionalQuality` y añade `id`, `tradeName`, `unitMeasurementName`, `check`.
- `RolxUserDTO` hereda de `User` (`id`, `name`, `email`) y añade `roles`.
- `QuarantineDTO` hereda de `CQuarantineDTO` (`idTable`, `idElement`, `status`) y añade `name` (el DTO base ya incluye `idElement`).
- Los valores de los ejemplos son ilustrativos; la semántica de campos como `ubication`, `metricAnglasajon` o `quarantine` depende de los procedimientos almacenados, no incluidos en el repositorio.
