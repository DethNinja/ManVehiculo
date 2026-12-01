# Registro de uso de IA

## Herramienta

OpenAI Codex se utilizó como apoyo de programación y revisión dentro del entorno de desarrollo.

## Solicitud y cambios asistidos

- Solicitud resumida: adaptar el CRUD MVC existente para cumplir la especificación AD02 de mantenimiento automotriz, manteniendo la arquitectura de tres capas y SQL Server.
- Se implementaron el modelo y las validaciones de mantenimiento, el repositorio ADO.NET con consultas parametrizadas, el servicio de negocio, el controlador MVC y la vista de alta/listado/edición/eliminación.
- Se añadieron catálogos de vehículos y tipos de servicio cargados desde SQL Server, estados seleccionables, validación de claves foráneas, confirmación de eliminación y mensajes de resultado.
- Se preparó un script SQL idempotente con las tres tablas relacionadas y cinco registros iniciales para vehículos y tipos de mantenimiento, además de esta guía y el README.
- Durante la depuración previa se corrigió la búsqueda por ID al editar, agregando el parámetro SQL que faltaba, y se hicieron visibles los errores de validación.

## Recursos externos

No se incorporaron código, imágenes, prompts ni citas de recursos externos. La especificación utilizada fue el PDF proporcionado por el usuario.

## Verificación

- Se compiló la solución con `dotnet build` después de implementar los cambios: compilación correcta, sin errores.
- La primera compilación reportó una referencia redundante a `Microsoft.AspNetCore.Mvc.DataAnnotations`; se eliminó esa referencia y otra referencia de opciones no utilizada.
- La compilación final de la solución terminó correctamente: cero advertencias y cero errores.
- No se ejecutaron pruebas contra SQL Server; la conexión y los escenarios CRUD deben verificarse en el equipo donde se ejecute la base de datos.
