# Base de datos local de Comunidad Conecta

Esta carpeta permite reconstruir una base de datos de desarrollo en la computadora de cada integrante del equipo. No contiene información de los usuarios reales ni registros creados durante las pruebas.

## Contenido

- `ComunidadConecta_Schema.sql`: crea `bd_comunidadconecta` si no existe y genera las 14 tablas, claves primarias, claves foráneas, índices y valores predeterminados exportados desde la base de desarrollo.
- `DatosIniciales_Categorias.sql`: agrega, sin duplicar, las cinco categorías y las cuatro habilidades confirmadas en la base original. También completa descripciones vacías de las categorías conocidas.
- `PromoverUsuarioAdministrador.sql`: permite convertir una cuenta local ya registrada en administrador, sin compartir contraseñas.

## Requisitos

- SQL Server 2019 o posterior (Express, Developer o LocalDB).
- SQL Server Management Studio (SSMS) para ejecutar los scripts visualmente.
- .NET 10 SDK para compilar y ejecutar la aplicación.

La base de origen fue consultada en SQL Server 2025 Express. El esquema portable no fija una ruta local para los archivos `.mdf`/`.ldf` ni fuerza un nivel de compatibilidad específico.

## Instalación desde cero

1. Abrir SSMS y conectarse a la instancia local de SQL Server.
2. Abrir y ejecutar `ComunidadConecta_Schema.sql`. El script crea `bd_comunidadconecta` si todavía no existe y crea sus tablas y relaciones.
3. Abrir y ejecutar `DatosIniciales_Categorias.sql`. El script agrega las categorías y habilidades de referencia.
4. En la aplicación, registrar dos cuentas desde la opción **Crear una cuenta**. Ambas se crearán inicialmente con rol `Ciudadano`.
5. Para probar el panel administrativo, editar `PromoverUsuarioAdministrador.sql`, escribir el correo de una de las cuentas recién creadas y ejecutar el script. La otra cuenta permanece como ciudadano.
6. Cerrar sesión e iniciar sesión de nuevo con la cuenta promovida para que la cookie de autenticación reciba el rol actualizado.

> **Advertencia:** los scripts están pensados para una instalación nueva. No ejecutes `ComunidadConecta_Schema.sql` sobre una base de desarrollo existente que ya tenga las tablas creadas. No elimina ni sobrescribe una base, pero las instrucciones `CREATE TABLE` fallarían si sus objetos ya existen.

## Cadena de conexión

El `appsettings.json` del proyecto usa SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "ComunidadConecta": "Server=(localdb)\\MSSQLLocalDB;Database=bd_comunidadconecta;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

Cada desarrollador debe adaptar únicamente el servidor si usa otra instancia. Ejemplo para una instalación de SQL Server Express llamada `SQLEXPRESS`:

```text
Server=localhost\SQLEXPRESS;Database=bd_comunidadconecta;Integrated Security=True;TrustServerCertificate=True;
```

No se deben almacenar contraseñas personales, tokens ni secretos en `appsettings.json`. Para valores privados de desarrollo, usar User Secrets o `appsettings.Development.json` local, que no debe subirse al repositorio.

## Cómo preparar las dos vistas para una demostración

- **Ciudadano:** registrar una cuenta desde la aplicación. No requiere cambios manuales de rol.
- **Administrador:** registrar otra cuenta y promoverla mediante `PromoverUsuarioAdministrador.sql`.
- Cerrar e iniciar sesión después de cambiar el rol, porque el rol forma parte de la cookie de autenticación.
- Abrir cada cuenta en una sesión separada del navegador o cerrar sesión entre pruebas.

## Catálogos incluidos

### Categorías

| Nombre | Descripción |
|---|---|
| Emergencias | Solicitudes de ayuda urgente por desastres o accidentes |
| Tecnología | Apoyo con equipos informáticos y herramientas digitales |
| Transporte | Traslado de personas o entrega de suministros |
| Alimentos | Donación y entrega de víveres |
| Comunitario | Actividades y mejoras para la comunidad |

### Habilidades

- Carpintería
- Electricidad
- Primeros auxilios
- Docencia

## Datos que intencionalmente no se incluyen

- Usuarios, correos, teléfonos y contraseñas.
- Publicaciones, solicitudes, donaciones, reportes o actividades reales.
- Mensajes e inscripciones.
- Fotografías y archivos cargados en `wwwroot/uploads`.
- Registros de `UBICACIONES`: no se incluyeron porque no se confirmó si todos representan ubicaciones públicas o domicilios particulares.

Cada equipo crea sus propios datos de prueba en su instancia local.
