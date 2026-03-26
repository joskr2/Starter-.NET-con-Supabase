# 🚀 StoreDemoApiSupabase: Documentación Técnica
**API REST Moderna con .NET 10, Clean Architecture y Supabase**

Este proyecto es una plantilla (*starter template*) diseñada para crear APIs escalables, testeables y fáciles de mantener, implementando las mejores prácticas de la industria.

---

## 1. Visión General y Características Clave
Sistema de gestión de productos (CRUD) con autenticación de usuarios.
- **Clean Architecture:** Separación estricta de responsabilidades (Dominio, Aplicación, Infraestructura, API).
- **.NET 10 Minimal APIs:** Endpoints de alto rendimiento con código mínimo.
- **Supabase:** Backend-as-a-Service (PostgreSQL + Autenticación + Seguridad RLS).
- **Patrones Modernos:** FluentValidation (filtros automáticos), Manejo global de excepciones (RFC 7807), C# Primary Constructors, Records inmutables.
- **Observabilidad:** Logging estructurado con Serilog.
- **Documentación Interactiva:** Integración con Scalar y OpenAPI.

---

## 2. Arquitectura Limpia (Clean Architecture) y Flujo

La regla de oro: **Las dependencias siempre apuntan hacia adentro.** La lógica de negocio no sabe nada de bases de datos ni de HTTP.

### Flujo de un Request:
1. **API (Endpoint):** Recibe la petición HTTP y el JSON.
2. **Validación (Filtro):** `FluentValidationFilter` intercepta. Si es inválido, devuelve `400 Bad Request`.
3. **Aplicación (Servicio):** Convierte el DTO (ej. `CreateProductRequest`) a Entidad de Dominio (`Product`) y ejecuta la lógica de negocio.
4. **Infraestructura (Repositorio):** Transforma la Entidad al modelo de base de datos (`ProductModel`) y usa Supabase SDK para guardar.
5. **Respuesta:** Viaja de vuelta transformándose de nuevo a DTO (`ProductResponse`).

---

## 3. Desglose del Código por Capas

### A. Capa de Dominio (`Domain/Entities/`)
El núcleo. **Objetos puros de C# (POCO)** sin atributos de framework ni dependencias externas.
*   **`Product.cs` / `User.cs`**: Representan las entidades del negocio (Id, Nombre, Precio, etc.).

### B. Capa de Aplicación (`Application/`)
Contiene los casos de uso, abstracciones (interfaces) y transferencia de datos.
*   **DTOs (`DTOs/`)**: Tipos `record` (inmutables) para mover datos. Ej: `RegisterRequest`, `LoginRequest`, `ProductResponse`. Permiten validación estricta de lo que entra/sale sin exponer la entidad real.
*   **Interfaces (`Interfaces/`)**: Contratos que definen *qué* debe hacerse. Ej: `IProductService`, `IProductRepository`. Permiten la inyección de dependencias y el testing (mocking).
*   **Servicios (`Services/ProductService.cs`)**: Orquestan la lógica. Inyectan interfaces (`IProductRepository`), mapean entre DTOs y Entidades, y registran logs.
*   **Validadores (`Validators/`)**: Clases de **FluentValidation** (ej. `CreateProductRequestValidator`). Separar las reglas del modelo facilita su reutilización y testing.

### C. Capa de Infraestructura (`Infrastructure/`)
Implementa las interfaces de Aplicación. Sabe *cómo* hablar con sistemas externos.
*   **`SupabaseProductRepository.cs`**:
    *   Define `ProductModel` con atributos específicos de Supabase (`[Table("products")]`, `[PrimaryKey]`).
    *   Usa un *Mapper* para convertir entre `ProductModel` (BD) y `Product` (Dominio).
    *   Ejecuta las operaciones reales usando `Supabase.Client`.

### D. Capa API (`Api/`)
Punto de entrada de la aplicación HTTP.
*   **`Program.cs`**: Configura la inyección de dependencias (DI), Serilog, Middlewares y arranca el servidor.
*   **Endpoints (`Endpoints/ProductEndpoints.cs`)**: Usa `MapGroup("/products")` de Minimal APIs. Vincula rutas con funciones delegadas y aplica filtros (`.AddFluentValidationFilter()`, `.RequireAuth()`).
*   **Filtro de Validación (`FluentValidationFilter.cs`)**: Un `IEndpointFilter` que valida automáticamente cualquier DTO entrante.
*   **`ExceptionMiddleware.cs`**: Atrapa errores globales no manejados, los registra con Serilog y devuelve un `ProblemDetails` estándar (ej. `KeyNotFoundException` se convierte en HTTP 404).

---

## 4. Tecnologías y Patrones de Diseño Avanzados

### Autenticación con Supabase (JWT)
1.  **Registro/Login**: El cliente llama a `/auth/login`. `AuthService` contacta a Supabase.
2.  **Respuesta**: Supabase genera un `AccessToken` (JWT) y un `RefreshToken`.
3.  **Autorización**: El cliente envía el JWT en el Header `Authorization: Bearer <token>`.
4.  **Protección de Endpoints**: Se utiliza el método `.RequireAuth()` en las rutas de mutación (POST, PUT, DELETE) que intercepta el request y valida la sesión activa con Supabase.

### Seguridad y Rendimiento (Mejoras aplicadas)
*   **Inicialización Asíncrona**: El cliente de Supabase se carga en un `IHostedService` en segundo plano para evitar bloqueos (deadlocks) en el arranque.
*   **Factory Pattern**: Se inyecta Supabase mediante una fábrica (`ISupabaseClientFactory`) para mejorar el testing.
*   **Configuración Tipada (IOptions)**: Las credenciales se leen desde variables de entorno a una clase fuertemente tipada en lugar de leer cadenas directamente.
*   **Paginación integrada**: Las listas devuelven objetos estructurados con `page`, `pageSize` e `items`.

---

## 5. Guía de Instalación y Configuración

### Prerrequisitos
1.  **.NET 10 SDK** instalado.
2.  Un proyecto en **Supabase** (Local vía CLI o en la Nube).

### Paso 1: Configurar Base de Datos y RLS en Supabase
Ejecuta el siguiente SQL en el editor de Supabase para crear la tabla y configurar las Políticas de Seguridad a Nivel de Fila (RLS):

```sql
-- 1. Crear Tabla
CREATE TABLE public.products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    description TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- 2. Habilitar Seguridad (RLS)
ALTER TABLE public.products ENABLE ROW LEVEL SECURITY;

-- 3. Políticas de Acceso
-- Lectura: Todos pueden leer
CREATE POLICY "Lectura publica" ON public.products FOR SELECT USING (true);
-- Escritura/Edición/Borrado: Solo usuarios con token JWT válido
CREATE POLICY "Insertar autenticados" ON public.products FOR INSERT WITH CHECK (auth.role() = 'authenticated');
CREATE POLICY "Actualizar autenticados" ON public.products FOR UPDATE USING (auth.role() = 'authenticated');
CREATE POLICY "Borrar autenticados" ON public.products FOR DELETE USING (auth.role() = 'authenticated');
```
*Nota: Asegúrate de habilitar "Email" en Authentication -> Providers en tu panel de Supabase.*

### Paso 2: Variables de Entorno y `appsettings.json`
Por seguridad, configura variables de entorno en tu SO:
```bash
export SUPABASE_URL="https://tu-proyecto.supabase.co"
export SUPABASE_KEY="tu-anon-key"
```
El `appsettings.json` referenciará estas variables (o puedes pegarlas directamente para pruebas locales):
```json
{
  "Supabase": {
    "Url": "${SUPABASE_URL}",
    "Key": "${SUPABASE_KEY}"
  }
}
```

### Paso 3: Ejecutar y Probar
```bash
dotnet run --project src/StoreDemoApiSupabase
```
1.  **Scalar (Documentación UI):** Navega a `http://localhost:5000/scalar` para ver y probar la API desde el navegador.
2.  **VS Code `.http`:** Usa el archivo `StoreDemoApiSupabase.http` incluido para enviar peticiones directamente desde tu editor (requiere extensión REST Client).

---

## 6. Referencia de Endpoints

### 🔐 Autenticación (`/auth`)
*   `POST /auth/register` - Recibe `{ email, password, name }`. Devuelve JWT.
*   `POST /auth/login` - Recibe `{ email, password }`. Devuelve JWT.
*   `POST /auth/logout` - Requiere Auth. Cierra la sesión.
*   `GET /auth/me` - Requiere Auth. Devuelve información del usuario actual.

### 📦 Productos (`/products`)
*   `GET /products` - Lista todos (Paginado). No requiere auth.
*   `GET /products/{id:int}` - Obtiene uno. No requiere auth.
*   `POST /products` - Crea producto. **Requiere Auth**. Recibe `{ name, price, description }`.
*   `PUT /products/{id:int}` - Actualiza producto. **Requiere Auth**.
*   `DELETE /products/{id:int}` - Borra producto. **Requiere Auth**.

---

## 7. Cómo Extender el Proyecto (Ej. Crear Entidad "Order")

Sigue siempre este orden (de adentro hacia afuera) para no romper la Arquitectura Limpia:

1.  **Dominio:** Crea `Entities/Order.cs`.
2.  **Infraestructura:** Crea el modelo de BD `OrderModel.cs` y los métodos de mapeo (`ToDomain`/`ToModel`).
3.  **Aplicación (Contratos):** Crea `IOrderRepository.cs` e `IOrderService.cs`.
4.  **Infraestructura (Datos):** Crea `SupabaseOrderRepository.cs` implementando la interfaz.
5.  **Aplicación (Lógica):** Crea los DTOs (`CreateOrderRequest.cs`), el validador (`CreateOrderRequestValidator.cs`) y el servicio (`OrderService.cs`).
6.  **API (Configuración):** Registra el repositorio, servicio y validador en `ServiceCollectionExtensions.cs`.
7.  **API (Rutas):** Crea `OrderEndpoints.cs`, define el grupo `MapGroup("/orders")` y mapea en `Program.cs`.

---

## 8. Solución de Problemas (Troubleshooting)

| Error | Causa y Solución |
| :--- | :--- |
| **`Address already in use (Puerto 5000)`** | En macOS, AirPlay ocupa el puerto 5000. Desactiva AirPlay en Preferencias o usa `dotnet run --urls "http://localhost:5001"`. |
| **`RLS permission denied (403/500)`** | Supabase bloqueó la acción. Asegúrate de enviar el header `Authorization: Bearer <token>` y que creaste las políticas RLS correctamente. |
| **`Failed to initialize Supabase`** | Revisa que la URL y la llave en `appsettings.json` son correctas. Usa siempre la **Anon/Public Key**, NO la Service Role Key. |
| **No se muestran errores de validación** | Verifica que registraste el validador en la DI y que pusiste `.AddFluentValidationFilter<T>()` en el Endpoint. |
| **`Table 'products' not found`** | No has creado la tabla en el SQL Editor de Supabase. Vuelve al Paso 1. |
