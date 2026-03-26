# 🚀 StoreDemoApiSupabase: Documentación Técnica
**API REST Moderna con .NET 10, Clean Architecture y Supabase**

Este proyecto es una plantilla (*starter template*) diseñada para crear APIs escalables, testeables y fáciles de mantener, implementando las mejores prácticas de la industria de software.

---

## 1. Visión General y Características Clave
Sistema de gestión de productos (CRUD) con autenticación de usuarios.
- **Clean Architecture:** Separación estricta de responsabilidades (Dominio, Aplicación, Infraestructura, API).
- **.NET 10 Minimal APIs:** Endpoints de alto rendimiento con código mínimo.
- **Supabase:** Backend-as-a-Service (PostgreSQL + Autenticación + Seguridad RLS).
- **Patrones Modernos:** FluentValidation (filtros automáticos), Manejo global de excepciones (RFC 7807), C# 12/14 Primary Constructors, Records inmutables.
- **Observabilidad:** Logging estructurado con Serilog.
- **Documentación Interactiva:** Integración con Scalar y OpenAPI.

---

## 2. Arquitectura Limpia (Clean Architecture)

La regla de oro de esta arquitectura es: **Las dependencias siempre apuntan hacia adentro.** La lógica de negocio no sabe nada de bases de datos ni de HTTP.

### Flujo de una Petición (Request):
1. **API (Endpoint):** Recibe la petición HTTP y el JSON.
2. **Validación (Filtro):** `FluentValidationFilter` intercepta. Si los datos son inválidos, devuelve `400 Bad Request` automáticamente.
3. **Aplicación (Servicio):** Convierte el DTO (ej. `CreateProductRequest`) a Entidad de Dominio (`Product`) y ejecuta la lógica de negocio.
4. **Infraestructura (Repositorio):** Transforma la Entidad al modelo de base de datos (`ProductModel`) y usa Supabase SDK para guardar la información.
5. **Respuesta:** Viaja de vuelta transformándose de nuevo a DTO (`ProductResponse`).

### Desglose por Capas
* **A. Dominio (`Domain/`):** Objetos puros de C# (POCO). Entidades del negocio sin dependencias externas (`Product.cs`, `User.cs`).
* **B. Aplicación (`Application/`):** Contratos (Interfaces), DTOs (Records inmutables), Servicios (Lógica de orquestación) y Validadores (FluentValidation).
* **C. Infraestructura (`Infrastructure/`):** Implementaciones concretas. Aquí vive `SupabaseProductRepository.cs` y los *Mappers* de base de datos.
* **D. API (`Api/`):** Punto de entrada HTTP. Configuración de Inyección de Dependencias (DI), Middlewares de errores, y los Endpoints agrupados (`MapGroup`).

---

## 3. Tecnologías y Patrones de Diseño Avanzados

*   **Autenticación con Supabase (JWT):** El login devuelve un JWT (`AccessToken`). Los endpoints protegidos usan `.RequireAuth()` para interceptar y validar este token contra la sesión de Supabase.
*   **Inicialización Asíncrona:** El cliente de Supabase se carga en un `IHostedService` en segundo plano para evitar bloqueos (deadlocks) en el arranque de la API.
*   **Factory Pattern:** Se inyecta Supabase mediante una fábrica (`ISupabaseClientFactory`) para facilitar las pruebas unitarias (Mocking).
*   **Configuración Tipada (IOptions):** Las credenciales de Supabase se validan y mapean a clases fuertemente tipadas en lugar de leer cadenas sueltas del `appsettings`.
*   **Paginación integrada:** Los listados devuelven objetos estructurados con soporte para páginas.

---

## 4. Primeros Pasos (Getting Started)

### 4.1 Requisitos Previos
1. **.NET 10 SDK** (`dotnet --version` para verificar).
2. **Supabase CLI** (para desarrollo local) o una cuenta en Supabase Cloud.
3. Editor de código (VS Code recomendado con extensión **REST Client**).

### 4.2 Configuración de Variables de Entorno
Este proyecto usa variables de entorno para las credenciales de Supabase. **Nunca deben estar hardcodeadas.**

**Opción A: Archivo `.env` (Recomendado para desarrollo local)**
1. Crea un archivo `.env` en la raíz del proyecto (`cp .env.example .env`).
2. Edítalo con tus credenciales:
   ```env
   SUPABASE_URL=http://127.0.0.1:54321
   SUPABASE_KEY=tu-anon-key-aqui
   ```
*(Nota: El archivo `.env` está en el `.gitignore` para no subir secretos al repositorio).*

**Opción B: Variables del Sistema**
```bash
# macOS / Linux
export SUPABASE_URL="http://127.0.0.1:54321"
export SUPABASE_KEY="tu-anon-key-aqui"

# Windows (PowerShell)
$env:SUPABASE_URL="http://127.0.0.1:54321"
$env:SUPABASE_KEY="tu-anon-key-aqui"
```

### 4.3 Crear Tabla en Base de Datos
Ejecuta este SQL en el **SQL Editor** de Supabase (Local o Cloud):
```sql
CREATE TABLE IF NOT EXISTS public.products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    price DECIMAL(10, 2) NOT NULL DEFAULT 0,
    description TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- Para desarrollo: deshabilitar RLS temporalmente
ALTER TABLE public.products DISABLE ROW LEVEL SECURITY;
```

### 4.4 Restaurar, Probar y Ejecutar
Abre la terminal en la raíz del proyecto:
```bash
# 1. Instalar dependencias
cd src/StoreDemoApiSupabase
dotnet restore

# 2. (Opcional) Ejecutar pruebas unitarias
cd ../../tests/StoreDemoApiSupabase.Tests
dotnet restore
dotnet test

# 3. Ejecutar la API
cd ../../src/StoreDemoApiSupabase
dotnet run
```
Si todo es correcto, verás en consola que el servidor está escuchando en `http://localhost:5000` y el Health Check responde 200 OK.

---

## 5. Referencia de Endpoints y Pruebas

Puedes probar la API usando la interfaz interactiva en **`http://localhost:5000/scalar`**, usando el archivo `StoreDemoApiSupabase.http` incluido, o vía `curl`.

### 🔐 Autenticación (`/auth`)
| Método | Endpoint | Requiere Auth | Descripción |
| :--- | :--- | :---: | :--- |
| `POST` | `/auth/register` | No | Recibe `{ email, password, name }`. Devuelve JWT. |
| `POST` | `/auth/login` | No | Recibe `{ email, password }`. Devuelve JWT. |
| `POST` | `/auth/logout` | **Sí** | Invalida la sesión actual. |
| `GET` | `/auth/me` | **Sí** | Devuelve información del usuario autenticado. |

### 📦 Productos (`/products`)
| Método | Endpoint | Requiere Auth | Descripción |
| :--- | :--- | :---: | :--- |
| `GET` | `/products` | No | Lista todos los productos (Paginado). |
| `GET` | `/products/{id}` | No | Obtiene un producto por ID. |
| `POST` | `/products` | **Sí** | Crea producto. Recibe `{ name, price, description }`. |
| `PUT` | `/products/{id}` | **Sí** | Actualiza un producto existente. |
| `DELETE`| `/products/{id}` | **Sí** | Elimina un producto. |

---

## 6. Configuración para Producción (Despliegue)

Para subir esta API a un entorno productivo, sigue estos pasos críticos de seguridad:

1. **Variables de Entorno Productivas:** Configura `SUPABASE_URL` y `SUPABASE_KEY` (tu *production-anon-key*) en tu proveedor de hosting (Azure, AWS, Render, etc.).
2. **CORS:** Restringe los orígenes permitidos en `ServiceCollectionExtensions.cs`:
   ```csharp
   policy.WithOrigins("https://tu-dominio-frontend.com").AllowAnyMethod().AllowAnyHeader();
   ```
3. **Habilitar Políticas RLS en Supabase:**
   Protege tu base de datos ejecutando esto en Supabase:
   ```sql
   ALTER TABLE public.products ENABLE ROW LEVEL SECURITY;

   -- Lectura pública
   CREATE POLICY "read_products" ON products FOR SELECT USING (true);

   -- Mutaciones solo para usuarios autenticados con JWT válido
   CREATE POLICY "auth_insert" ON products FOR INSERT WITH CHECK (auth.role() = 'authenticated');
   CREATE POLICY "auth_update" ON products FOR UPDATE USING (auth.role() = 'authenticated');
   CREATE POLICY "auth_delete" ON products FOR DELETE USING (auth.role() = 'authenticated');
   ```

---

## 7. Guía: Cómo Extender el Proyecto (Ej. Entidad "Order")

Sigue siempre este orden (de adentro hacia afuera) para mantener la limpieza arquitectónica:

1.  **Dominio:** Crea `Entities/Order.cs`.
2.  **Infraestructura (Model):** Crea el modelo de BD `OrderModel.cs` y los extension methods de mapeo (`ToDomain` / `ToModel`).
3.  **Aplicación (Contratos):** Crea las interfaces `IOrderRepository.cs` e `IOrderService.cs`.
4.  **Infraestructura (Datos):** Crea `SupabaseOrderRepository.cs` implementando su interfaz.
5.  **Aplicación (Lógica):** Crea los DTOs (`CreateOrderRequest.cs`), el validador (`CreateOrderRequestValidator.cs`) y el servicio real (`OrderService.cs`).
6.  **API (Configuración):** Registra el repositorio, servicio y validador en la Inyección de Dependencias (`ServiceCollectionExtensions.cs`).
7.  **API (Rutas):** Crea `OrderEndpoints.cs`, define `MapGroup("/orders")` y mapea el endpoint en `Program.cs`.

---

## 8. Solución de Problemas (Troubleshooting)

| Error / Problema | Causa y Solución |
| :--- | :--- |
| **`Address already in use (Puerto 5000)`** | En macOS, AirPlay ocupa el puerto 5000. Desactívalo en *Preferencias > AirDrop y Handoff* o ejecuta con: `dotnet run --urls "http://localhost:5001"`. |
| **`RLS permission denied (403/500)`** | Supabase bloqueó la acción. Asegúrate de estar enviando el header `Authorization: Bearer <token>` y de haber creado las políticas RLS. |
| **`Failed to initialize Supabase`** | Revisa que la URL y la llave cargaron bien. Asegúrate de usar la **Anon/Public Key**, NUNCA la Service Role Key en el cliente. |
| **No se muestran errores de validación** | Verifica que registraste el validador en la Inyección de Dependencias y que agregaste `.AddFluentValidationFilter<T>()` en el Endpoint. |
| **`Table 'products' not found`** | No has creado la tabla en Supabase. Regresa al paso 4.3 de esta guía. |
