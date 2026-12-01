# ManVehiculo

Aplicación ASP.NET Core MVC para administrar vehículos y el CRUD de sus mantenimientos, con arquitectura de tres capas y SQL Server mediante ADO.NET.

## Requisitos

- .NET SDK 10.0
- SQL Server
- SQL Server Management Studio o Azure Data Studio

## Preparar la base de datos

Ejecuta `Vehiculo3capasBM/Database/AD02_Mantenimientos.sql`. El script crea la base `vehiculodb` si no existe, las tablas `Vehiculos`, `TiposMantenimiento` y `Mantenimientos`, sus claves foráneas y restricciones, y agrega cinco vehículos y cinco tipos de mantenimiento de ejemplo. Puede volver a ejecutarse sin eliminar los registros existentes.

La conexión se configura en `Vehiculo3capasBM/appsettings.json` bajo `ConnectionStrings:VehiculoConnection`. El valor incluido usa `localhost` y autenticación integrada de Windows; ajústalo si tu instancia es distinta. No agregues credenciales personales al repositorio.

## Ejecutar

Desde la carpeta del repositorio:

```powershell
dotnet restore .\Vehiculo.slnx
dotnet run --project .\Vehiculo3capasBM\Vehiculo3capasBM.csproj
```

La ruta inicial abre el CRUD de mantenimientos. Desde la navegación también se puede administrar el catálogo de vehículos.

## Funciones

- Registrar, consultar, editar, eliminar y cambiar el estado de mantenimientos.
- Seleccionar vehículo y tipo de mantenimiento desde catálogos SQL Server.
- Ver placa y nombre del servicio en el listado.
- Validar campos obligatorios, kilometraje no negativo y claves foráneas en el servidor.
- Confirmar antes de eliminar y conservar datos en SQL Server al reiniciar la aplicación.

Consulta `Vehiculo3capasBM/README.md` para instrucciones adicionales y `Vehiculo3capasBM/AI_USAGE.md` para el registro de asistencia de IA.
