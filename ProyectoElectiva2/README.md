# ProyectoElectiva2

API simple para gestión de tareas (CRUD) desarrollada en .NET 10.

Resumen
- Servicio REST que permite crear, listar, obtener, editar, eliminar y marcar tareas como completadas.
- Endpoint base: `api/tareas`.

Requisitos
- .NET 10 SDK instalado (dotnet --version debe mostrar 10.x).
- Visual Studio, VS Code o un editor de su preferencia.
- Postman (opcional) para probar las peticiones.

Cómo ejecutar la API
1. Abrir una terminal y situarse en la carpeta del proyecto:

   `cd ProyectoElectiva2`

   (si está en la carpeta raíz del repositorio, entrar en la subcarpeta `ProyectoElectiva2` donde está el `.csproj`).

2. Restaurar y ejecutar:

   `dotnet restore`

   `dotnet run`

3. Al ejecutar, la aplicación mostrará en consola la(s) URL(s) donde está escuchando (por ejemplo `https://localhost:7xxx` ó `http://localhost:5xxx`).

4. Si la aplicación se ejecuta en modo Development, OpenAPI/Swagger está habilitado. La URL exacta de Swagger aparece también en la consola al iniciar la app.

Endpoints
- POST `/api/tareas`
  - Crea una nueva tarea.
  - Body (JSON):
    {
      "title": "Título de la tarea",
      "description": "Descripción opcional",
      "isCompleted": false
    }
  - Respuestas: `201 Created` con el objeto creado.

- GET `/api/tareas`
  - Obtiene la lista de todas las tareas.
  - Respuestas: `200 OK` con un array de tareas.

- GET `/api/tareas/{id}`
  - Obtiene una tarea por su id.
  - Respuestas: `200 OK` con el objeto o `404 Not Found` si no existe.

- PUT `/api/tareas/{id}`
  - Actualiza los campos de una tarea existente (title, description, isCompleted).
  - Body (JSON):
    {
      "id": 1,
      "title": "Título actualizado",
      "description": "Nueva descripción",
      "isCompleted": false
    }
  - Respuestas: `204 No Content` si se actualiza correctamente, `404 Not Found` si no existe.

- DELETE `/api/tareas/{id}`
  - Elimina la tarea con el id indicado.
  - Respuestas: `204 No Content` o `404 Not Found`.

- PATCH `/api/tareas/{id}/completar`
  - Marca la tarea como completada.
  - Respuestas: `204 No Content` o `404 Not Found`.

Probar con Postman (paso a paso)
1. Abrir Postman.
2. Crear una nueva petición y seleccionar el método (GET/POST/PUT/DELETE/PATCH).
3. Pegar la URL completa: por ejemplo `https://localhost:7194/api/tareas` (ajustar puerto según la salida de `dotnet run`).
4. En la pestaña "Headers" añadir si es necesario:
   - `Content-Type: application/json` (para POST, PUT y PATCH cuando envíe cuerpo JSON).
5. Para POST o PUT seleccionar Body -> raw -> JSON y pegar el JSON de ejemplo.
6. Pulsar "Send".

Ejemplos de peticiones en Postman
- Crear tarea (POST `https://localhost:7194/api/tareas`)
  - Headers: `Content-Type: application/json`
  - Body raw JSON:
    {
      "title": "Comprar leche",
      "description": "Ir al supermercado",
      "isCompleted": false
    }

- Listar tareas (GET `https://localhost:7194/api/tareas`)
  - No requiere body.

- Obtener tarea (GET `https://localhost:7194/api/tareas/1`)

- Editar tarea (PUT `https://localhost:7194/api/tareas/1`)
  - Body raw JSON:
    {
      "id": 1,
      "title": "Comprar leche y pan",
      "description": "Añadir pan a la lista",
      "isCompleted": false
    }

- Eliminar tarea (DELETE `https://localhost:7194/api/tareas/1`)

- Marcar como completada (PATCH `https://localhost:7194/api/tareas/1/completar`)

Notas y recomendaciones
- El servicio usa un almacenamiento en memoria (lista en `TaskService`). Los datos se pierden al reiniciar la aplicación.
- Asegúrese de usar el puerto correcto que muestra `dotnet run`.
- Si tiene dificultades con certificados HTTPS en localhost, puede usar la URL HTTP que aparece en la consola o deshabilitar temporalmente la redirección HTTPS en `Program.cs` (solo en desarrollo y con precaución).

Problemas comunes
- Error de certificado en Postman: importar el certificado de desarrollo o usar la URL HTTP.
- 404 al usar Swagger: comprobar que la app está en modo Development o abrir la URL que aparece en la consola.

Contacto
- Este README fue generado para el proyecto local `ProyectoElectiva2`. Para dudas sobre el código, revisar los controladores en `Controllers/TareasController.cs` y la implementación en `Services/TaskService.cs`.
