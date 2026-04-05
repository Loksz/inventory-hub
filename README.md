# InventoryHub

Aplicación full-stack de gestión de inventario construida con ASP.NET Core (.NET 8) y JavaScript vanilla.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

## Cómo ejecutar

```bash
dotnet run
```

Luego abre `http://localhost:5000` en tu navegador.

## Endpoints de la API

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/products` | Obtener todos los productos (soporta `?search=` y `?categoryId=`) |
| GET | `/api/products/low-stock` | Productos con stock bajo el mínimo |
| GET | `/api/products/{id}` | Obtener producto por ID |
| POST | `/api/products` | Crear producto |
| PUT | `/api/products/{id}` | Actualizar producto |
| DELETE | `/api/products/{id}` | Eliminar producto |
| GET | `/api/categories` | Obtener todas las categorías |

## Estructura del proyecto

```
InventoryHub/
├── Controllers/        # Endpoints de la API REST
├── DTOs/               # Estructura JSON estandarizada (ApiResponse<T>)
├── Middleware/         # Logging y manejo global de errores
├── Models/             # Modelos de datos
├── Services/           # Lógica de negocio
└── wwwroot/            # Frontend (HTML, CSS, JS)
    ├── index.html
    ├── css/app.css
    └── js/
        ├── api.js      # Capa de comunicación con la API
        └── app.js      # Lógica de la interfaz
```
