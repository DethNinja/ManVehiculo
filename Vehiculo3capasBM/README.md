# AD02 - CRUD de mantenimientos de vehículos

Aplicación ASP.NET Core MVC con arquitectura de tres capas y acceso a SQL Server mediante ADO.NET (`Microsoft.Data.SqlClient`).

## Requisitos

- .NET SDK 10.0
- SQL Server local
- SQL Server Management Studio o Azure Data Studio para ejecutar el script

## Preparar la base de datos

1. Abre `Database/AD02_Mantenimientos.sql` en SSMS o Azure Data Studio y ejecútalo con un usuario que pueda crear bases y tablas.
2. El script crea `vehiculodb`, las tablas `Vehiculos`, `TiposMantenimiento` y `Mantenimientos`, sus claves foráneas, una restricción única para las placas y cinco vehículos y cinco tipos de servicio de ejemplo. Puede ejecutarse de nuevo: conserva registros existentes y agrega solo los datos de ejemplo que falten.
3. La conexión se configura en `appsettings.json`, bajo `ConnectionStrings:VehiculoConnection`. El valor inicial apunta a `localhost` y usa autenticación integrada de Windows; cámbialo si tu instancia requiere otro servidor o autenticación.

## Ejecutar

Desde la carpeta que contiene `Vehiculo.slnx`:

```powershell
dotnet restore .\Vehiculo.slnx
dotnet run --project .\Vehiculo3capasBM\Vehiculo3capasBM.csproj
```

Abre la URL que muestra `dotnet run`. La ruta inicial presenta el CRUD de mantenimientos. El enlace de navegación lleva al CRUD de vehículos existente.

## Alcance implementado

- CRUD de mantenimientos: registrar, listar, editar, eliminar y cambiar estado.
- Combobox de vehículo y tipo de servicio cargados desde SQL Server.
- Listado con placa y nombre del servicio, además de fecha, hora, kilometraje, estado y observaciones.
- Validación en el servidor de campos obligatorios, kilometraje no negativo, estado permitido y existencia de las claves foráneas.
- Confirmación antes de eliminar y mensajes de resultado.
- CRUD de vehículos existente conservado.

## Estructura

- `Controllers`: controladores MVC.
- `Models`: modelos y validaciones.
- `Negocio`: reglas de negocio.
- `Datos`: repositorios ADO.NET con consultas parametrizadas.
- `Views`: vistas Razor.
- `Database`: script de creación y datos iniciales.
- `AI_USAGE.md`: registro de asistencia de IA y verificación.
