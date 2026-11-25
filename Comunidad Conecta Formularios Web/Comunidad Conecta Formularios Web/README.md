# Comunidad Conecta

Aplicación web para facilitar la participación comunitaria mediante la publicación y consulta de solicitudes de ayuda, ofertas de apoyo, donaciones, reportes de mascotas y actividades. El sistema cuenta con dos experiencias separadas: administración y ciudadanía.
## Funcionalidades

### Panel de administración

- Panel general y acceso a los módulos administrativos.
- Gestión de usuarios y roles.
- Gestión de solicitudes y ofertas de ayuda.
- Gestión de donaciones.
- Gestión de reportes de mascotas.
- Gestión de reportes comunitarios y actividades.
- Consulta y actualización del perfil.

### Portal ciudadano

- Panel ciudadano independiente.
- Publicación y seguimiento de solicitudes propias.
- Publicación y gestión de ofertas propias.
- Publicación y gestión de donaciones propias.
- Publicación y gestión de reportes propios de mascotas.
- Consulta de actividades e inscripción.
- Edición del perfil personal.

Las operaciones disponibles están sujetas a los permisos definidos en la aplicación. Los controladores administrativos y ciudadanos se mantienen separados para evitar que un ciudadano utilice operaciones de administración.

## Tecnologías

- C# y ASP.NET Core sobre .NET 10.
- Entity Framework Core 10.
- SQL Server y SQL Server LocalDB para desarrollo.
- HTML5, CSS3 y JavaScript.
- Autenticación mediante cookies.
- BCrypt para el hash de contraseñas.

## Estructura del proyecto

```text
Comunidad Conecta Formularios Web/
├── Controllers/              # Controladores MVC/API y autorización
├── Data/                     # Contextos de Entity Framework Core y DTOs
├── Models/
│   ├── DTOs/                 # Objetos de transferencia de datos
│   └── EntidadesBD/          # Entidades correspondientes a SQL Server
├── Properties/               # Configuración del proyecto
├── database/
│   ├── ComunidadConecta_Schema.sql
│   ├── DatosIniciales_Categorias.sql
│   └── PromoverUsuarioAdministrador.sql
├── wwwroot/
│   ├── Paginas/               # Páginas HTML de administración y ciudadanía
│   ├── css/                   # Hojas de estilo
│   ├── js/                    # Lógica del cliente
│   └── uploads/               # Archivos cargados localmente; no se versionan
├── README.md
├── README_DATABASE.md
├── appsettings.json
├── Program.cs
└── Comunidad Conecta Formularios Web.csproj
```

## Requisitos previos

1. Windows 10 u 11.
2. .NET 10 SDK.
3. SQL Server 2019 o posterior (Express, Developer o LocalDB).
4. SQL Server Management Studio (SSMS) para ejecutar los scripts SQL.
5. Git para clonar el repositorio.

La base de datos de desarrollo original se trabajó en SQL Server 2025 Express. El esquema se entrega como scripts SQL para que cada integrante cree una instancia local independiente.

## Obtener el proyecto

El proyecto se encuentra en la rama `ComunidadConectaFormulariosWeb` del repositorio:

```powershell
git clone --branch ComunidadConectaFormulariosWeb --single-branch https://github.com/EliseoSilva/Proyectos-de-programacion-computacional-I.git
```

Después del clonado, entra en la carpeta del proyecto web:

```powershell
cd "Comunidad Conecta Formularios Web/Comunidad Conecta Formularios Web"
```

## Crear la base de datos local

1. Abrir SSMS y conectar a su instancia local de SQL Server.
2. Abra y ejecute `database/ComunidadConecta_Schema.sql`. Este script crea la base `bd_comunidadconecta` y su estructura.
3. Abra y ejecute `database/DatosIniciales_Categorias.sql` para cargar los catálogos iniciales de categorías y habilidades.
4. Verificar que se haya creado `bd_comunidadconecta` y que las tablas estén disponibles.

**Importante:** ejecute el esquema en una instalación nueva. No lo ejecute sobre una base existente que ya contenga las tablas, ni sobre la base de datos con la que trabaja habitualmente. Los scripts no incluyen usuarios, contraseñas, publicaciones personales, mensajes, inscripciones ni fotografías reales.

Para conocer los detalles, consulte [`README_DATABASE.md`](README_DATABASE.md).

## Configurar la conexión

El `appsettings.json` incluido utiliza SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "ComunidadConecta": "Server=(localdb)\\MSSQLLocalDB;Database=bd_comunidadconecta;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

Si utiliza SQL Server Express en lugar de LocalDB, modifique localmente el nombre del servidor. Por ejemplo:

```text
Server=localhost\\SQLEXPRESS;Database=bd_comunidadconecta;Integrated Security=True;TrustServerCertificate=True;
```

El nombre de instancia depende de la instalación de cada computadora. No publique contraseñas, tokens ni cadenas de conexión con credenciales personales. Para secretos de desarrollo, utiliza User Secrets o un archivo local excluido de Git.

La página raíz `/` presenta el inicio de sesión. El registro está disponible desde esa pantalla.

## Probar las dos vistas

La aplicación registra las cuentas nuevas con rol `Ciudadano`. Para probar ambos perfiles:

1. Inicia la aplicación y registra dos cuentas con correos de prueba diferentes.
2. La primera cuenta puede utilizarse como ciudadano sin cambios adicionales.
3. Abra `database/PromoverUsuarioAdministrador.sql` y reemplace el correo de ejemplo por el correo de la segunda cuenta.
4. Ejecute ese script en `bd_comunidadconecta` para cambiar el rol de esa cuenta a `Administrador`.
5. Cierre la sesión de la segunda cuenta y vuelva a iniciar sesión. Es necesario renovar la cookie para que recoja el rol actualizado.
6. Pruebe el portal ciudadano y el panel administrativo en sesiones separadas del navegador, por ejemplo una ventana normal y otra privada.

No se incluyen credenciales predefinidas. Cada persona crea sus propias cuentas locales.

## Seguridad y datos locales

- Las páginas y las API aplican autorización por rol.
- Las operaciones ciudadanas deben asociar los registros al usuario autenticado en el servidor; no se debe confiar en un identificador de usuario enviado libremente por el navegador.
- Las contraseñas se almacenan mediante BCrypt, no en texto plano.
- Los archivos cargados por los usuarios se guardan en el almacenamiento local de la aplicación y no se incluyen en el repositorio.
- Cada desarrollador trabaja con su propia base de datos y sus propios datos de prueba.

## Qué se versiona y qué no

Se versionan el código fuente, los modelos, los controladores, las páginas, los estilos, los scripts SQL de estructura y los documentos de instalación.

No se deben versionar:

- `bin/`, `obj/` y `.vs/`.
- Archivos `.user` y `.suo` de Visual Studio.
- `appsettings.Development.json` y otros archivos locales con secretos.
- Bases de datos y respaldos locales (`.mdf`, `.ldf`, `.bak`, `.bacpac`).
- Archivos cargados por usuarios dentro de `wwwroot/uploads/`.

## Alcance de la entrega

Esta publicación permite a un revisor clonar la rama, reconstruir una base local mediante los scripts SQL, compilar la aplicación y probar ambos roles en su propia computadora. No incluye alojamiento público, base de datos remota ni sincronización de datos entre equipos.
