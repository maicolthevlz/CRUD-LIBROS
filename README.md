# 🚀 Sistema de Gestión de Empleados

Aplicación web desarrollada para la gestión de empleados mediante operaciones CRUD (Crear, Consultar, Actualizar y Eliminar).

---

# 📋 Descripción

El sistema está compuesto por dos aplicaciones independientes que se comunican de forma transparente:

- **Backend:** ASP.NET Framework 4.8 Web API
- **Frontend:** Angular (Standalone Components)

La aplicación permite:
- Consultar el listado completo de empleados.
- Registrar nuevos empleados con validaciones en tiempo real.
- Editar empleados existentes cargando su información de forma dinámica.
- Eliminar empleados con confirmación de seguridad previa.
- Persistir la información de manera segura en SQL Server.

---

# 🛠️ Tecnologías utilizadas

## Frontend
- **Angular (Standalone Components):** Arquitectura moderna sin NgModules.
- **TypeScript:** Tipado seguro para robustez del código.
- **HTML5 & CSS3:** Estructura y diseño visual limpio.
- **HttpClient:** Consumo ágil de la API REST del backend.
- **Reactive Forms:** Manejo de formularios y validaciones estrictas.

## Backend
- **ASP.NET Framework 4.8:** Entorno robusto y empresarial.
- **C#:** Lenguaje de programación del backend.
- **ASP.NET Web API 2:** Creación de los endpoints del servicio.
- **Entity Framework 6:** ORM para el mapeo y acceso a la base de datos.
- **CORS:** Configurado para permitir la comunicación segura con el frontend.

## Base de datos
- **SQL Server:** Motor de base de datos relacional.
- **SQL Server Management Studio (SSMS):** Administración del entorno de datos.

---

# 📂 Estructura del proyecto


# ⚙️ Requisitos previos

Antes de ejecutar el proyecto, asegúrate de tener instaladas las siguientes herramientas:

- Visual Studio 2022
- .NET Framework 4.8
- SQL Server & SQL Server Management Studio (SSMS)
- Node.js (versión LTS recomendada)
- Angular CLI

---

# 🗄️ Configuración de la base de datos

1. Abre **SQL Server Management Studio** y conéctate a tu instancia local.
2. Crea una nueva base de datos vacía llamada: `EmpleadosDB`.
3. Abre y ejecuta el script **`EmpleadosDB.sql`** ubicado en la carpeta `Base de Datos/` de este repositorio. Esto creará automáticamente la tabla `Empleados` e insertará registros iniciales de prueba.
4. Configura la cadena de conexión en el archivo **`Backend/Web.config`**:

```xml
<connectionStrings>
    <add
        name="DefaultConnection"
        connectionString="Data Source=SERVIDOR_SQL;Initial Catalog=EmpleadosDB;Integrated Security=True;MultipleActiveResultSets=True"
        providerName="System.Data.SqlClient"/>
</connectionStrings>