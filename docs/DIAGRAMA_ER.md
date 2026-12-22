# Diagrama Entidad-Relación

Las entidades `AtributosComercio`, `Horarios_Sucursal`, `Permisos`, `Roles`, `Roles_Permisos` y `TabladeTablas` y sus claves foráneas provienen de `ClientBravum.Modelo/BravumModel.edmx`. Las demás tablas (marcadas como inferidas) y sus relaciones se deducen de los resultados de los procedimientos almacenados; deben validarse contra la base real.

```mermaid
erDiagram
    AtributosComercio ||--o{ Horarios_Sucursal : "IdSucursal"
    Roles ||--o{ Roles_Permisos : "IdRol"
    Permisos ||--o{ Roles_Permisos : "IdPermiso"
    Usuarios ||--o{ Roles_Usuarios : "IdUsuario (inferido)"
    Roles ||--o{ Roles_Usuarios : "IdRol (inferido)"
    TipoComercio ||--o{ Productos : "IdComercio (inferido)"

    AtributosComercio {
        int IdRegistro PK
        int IdComercio
        nvarchar NombreSucursal
        int Aforo
        int NumerodeMesas
        int ReparticionPropina
        int EstadoenlaPlataforma
        int Delivery
        int TakeAway
        int EstacionamientoPropio
        int Terraza
        int PetFriendly
        int DietasEspeciales
        int MediosdePago
        nvarchar Imagen
        nvarchar ImagenxSucursal
        bit Estatus
        varchar Direccion
        varchar DepartamentoOficina
    }
    Horarios_Sucursal {
        int Id PK
        int IdSucursal FK
        varchar HoraInicio
        varchar HoraFin
        bit Lunes
        bit Martes
        bit Miercoles
        bit Jueves
        bit Viernes
        bit Sabado
        bit Domingo
        bit Estatus
    }
    Permisos {
        int IdPermiso PK
        varchar Nombre
        varchar Descripcion
        bit Estatus
    }
    Roles {
        int Id PK
        varchar Nombre
        bit Estatus
    }
    Roles_Permisos {
        int IdRolPermiso PK
        int IdRol FK
        int IdPermiso FK
        bit Create
        bit Read
        bit Update
        bit Delete
        bit Estatus
    }
    TabladeTablas {
        int IdRegistro PK
        int IdTabla
        varchar IdIdioma
        nvarchar Codigo
        nvarchar DescripcionCorta
        nvarchar DescripcionLarga
        int Valor1
        int Valor2
        bit Estatus
    }
    Usuarios {
        int Id PK
        varchar Nombre
        varchar APaterno
        varchar AMaterno
        varchar Correo
        varchar Contrasena
        bit Estatus
    }
    Roles_Usuarios {
        int Id PK
        int IdUsuario FK
        int IdRol FK
        bit Estatus
    }
    TipoComercio {
        int IdComercio PK
        varchar NombreComercio
    }
    Productos {
        int IdProducto PK
        int IdCategoria
        varchar Nombre
        int IdComercio FK
        bit Estatus
    }
```

Tablas inferidas sin relaciones explícitas (ver DDL en el [README](../README.md#scripts-para-crear-la-base-de-datos)): `TipoOfertaComercial`, `TipoCualidades`, `TipoSecciones`, `UnidadesMedida`, `Categorias`. `AtributosComercio.IdComercio` y `TabladeTablas.IdTabla` se usan como referencias lógicas, sin clave foránea declarada.
