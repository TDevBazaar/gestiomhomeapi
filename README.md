# Documentación de la API de GestionHome

Esta API permite gestionar negocios, casas, gastos y observaciones con un sistema de roles: **Creadores** (propietarios de negocios) y **Trabajadores** (usuarios asignados con permisos específicos por casa).

## Autenticación
La mayoría de los endpoints requieren un token JWT. Obtén el token mediante el endpoint de login y pásalo en el header: `Authorization: Bearer <token>`.

## Modelos de Datos

### RegisterModel
```json
{
  "nombre": "string",
  "email": "string",
  "password": "string"
}
```

### LoginModel
```json
{
  "email": "string",
  "password": "string"
}
```

### Negocio
```json
{
  "id": "int",
  "nombre": "string",
  "descripcion": "string",
  "creadorId": "string"
}
```

### Casa
```json
{
  "id": "int",
  "nombre": "string",
  "direccion": "string",
  "monedaPrincipal": "string",
  "fotoUrl": "string?",
  "negocioId": "int"
}
```

### Gasto
```json
{
  "id": "int",
  "monto": "decimal",
  "moneda": "string",
  "categoria": "string",
  "subcategoria": "string",
  "fechaOcurrida": "datetime",
  "fechaRegistrada": "datetime",
  "estado": "int", // 0=Pendiente, 1=Completado, 2=Cancelado
  "metodoPago": "string",
  "etiquetas": "string?",
  "repetirCron": "string?",
  "casaId": "int"
}
```

### Observacion
```json
{
  "id": "int",
  "titulo": "string",
  "cuerpo": "string",
  "autor": "string",
  "fecha": "datetime",
  "etiquetas": "string?",
  "casaId": "int"
}
```

### AddTrabajadorRequest
```json
{
  "email": "string",
  "casaIds": "int[]",
  "permisos": "int" // Valor de PermisoCasaTipo (1=Ver, 2=Editar, 4=GestionarGastos, 8=GestionarObservaciones, 16=Eliminar)
}
```

### AssignPermisoRequest
```json
{
  "trabajadorId": "string",
  "permisos": "int"
}
```

### PermisoCasaTipo (Flags)
- 1: Ver
- 2: Editar
- 4: GestionarGastos
- 8: GestionarObservaciones
- 16: Eliminar

## Endpoints

### Autenticación

#### POST /api/auth/register
Registra un nuevo usuario.
- **Auth**: No requerida
- **Body**: RegisterModel
- **Respuesta**: 200 OK con mensaje

#### POST /api/auth/login
Inicia sesión y obtiene token JWT.
- **Auth**: No requerida
- **Body**: LoginModel
- **Respuesta**: 200 OK con token y datos del usuario

### Negocios

#### GET /api/negocios
Lista los negocios del usuario (creados o asignados).
- **Auth**: Requerida
- **Respuesta**: 200 OK con lista de Negocio

#### GET /api/negocios/{id}
Obtiene detalles de un negocio.
- **Auth**: Requerida (acceso al negocio)
- **Respuesta**: 200 OK con Negocio

#### POST /api/negocios
Crea un nuevo negocio.
- **Auth**: Requerida (solo creadores)
- **Body**: Negocio (sin id)
- **Respuesta**: 201 Created con Negocio

#### PUT /api/negocios/{id}
Actualiza un negocio.
- **Auth**: Requerida (solo creador del negocio)
- **Body**: Negocio
- **Respuesta**: 204 No Content

#### DELETE /api/negocios/{id}
Elimina un negocio.
- **Auth**: Requerida (solo creador del negocio)
- **Respuesta**: 204 No Content

#### POST /api/negocios/{id}/trabajadores
Agrega un trabajador a un negocio y asigna permisos a casas.
- **Auth**: Requerida (solo creador del negocio)
- **Body**: AddTrabajadorRequest
- **Respuesta**: 200 OK

#### DELETE /api/negocios/{id}/trabajadores/{trabajadorId}
Remueve un trabajador del negocio.
- **Auth**: Requerida (solo creador del negocio)
- **Respuesta**: 204 No Content

### Casas

#### GET /api/negocios/{negocioId}/casas
Lista las casas permitidas en un negocio.
- **Auth**: Requerida (acceso al negocio)
- **Respuesta**: 200 OK con lista de Casa

#### GET /api/negocios/{negocioId}/casas/{id}
Obtiene detalles de una casa.
- **Auth**: Requerida (permisos de Ver)
- **Respuesta**: 200 OK con Casa

#### POST /api/negocios/{negocioId}/casas
Crea una casa en un negocio.
- **Auth**: Requerida (creador o permisos)
- **Body**: Casa (sin id)
- **Respuesta**: 201 Created con Casa

#### PUT /api/negocios/{negocioId}/casas/{id}
Actualiza una casa.
- **Auth**: Requerida (permisos de Editar)
- **Respuesta**: 204 No Content

#### DELETE /api/negocios/{negocioId}/casas/{id}
Elimina una casa.
- **Auth**: Requerida (creador)
- **Respuesta**: 204 No Content

#### POST /api/negocios/{negocioId}/casas/{id}/permisos
Asigna permisos a un trabajador para una casa.
- **Auth**: Requerida (solo creador)
- **Body**: AssignPermisoRequest
- **Respuesta**: 200 OK

### Gastos

#### GET /api/negocios/{negocioId}/casas/{casaId}/gastos
Lista los gastos de una casa.
- **Auth**: Requerida (permisos de Ver)
- **Query Params**: Opcional filtros (fecha, categoria, etc.)
- **Respuesta**: 200 OK con lista de Gasto

#### GET /api/negocios/{negocioId}/casas/{casaId}/gastos/{id}
Obtiene detalles de un gasto.
- **Auth**: Requerida (permisos de Ver)
- **Respuesta**: 200 OK con Gasto

#### POST /api/negocios/{negocioId}/casas/{casaId}/gastos
Crea un gasto en una casa.
- **Auth**: Requerida (permisos de GestionarGastos)
- **Body**: Gasto (sin id)
- **Respuesta**: 201 Created con Gasto

#### PUT /api/negocios/{negocioId}/casas/{casaId}/gastos/{id}
Actualiza un gasto.
- **Auth**: Requerida (permisos de GestionarGastos)
- **Body**: Gasto
- **Respuesta**: 204 No Content

#### DELETE /api/negocios/{negocioId}/casas/{casaId}/gastos/{id}
Elimina un gasto.
- **Auth**: Requerida (permisos de GestionarGastos)
- **Respuesta**: 204 No Content

### Observaciones

#### GET /api/negocios/{negocioId}/casas/{casaId}/observaciones
Lista las observaciones de una casa.
- **Auth**: Requerida (permisos de Ver)
- **Respuesta**: 200 OK con lista de Observacion

#### GET /api/negocios/{negocioId}/casas/{casaId}/observaciones/{id}
Obtiene detalles de una observación.
- **Auth**: Requerida (permisos de Ver)
- **Respuesta**: 200 OK con Observacion

#### POST /api/negocios/{negocioId}/casas/{casaId}/observaciones
Crea una observación en una casa.
- **Auth**: Requerida (permisos de GestionarObservaciones)
- **Body**: Observacion (sin id)
- **Respuesta**: 201 Created con Observacion

#### PUT /api/negocios/{negocioId}/casas/{casaId}/observaciones/{id}
Actualiza una observación.
- **Auth**: Requerida (permisos de GestionarObservaciones)
- **Body**: Observacion
- **Respuesta**: 204 No Content

#### DELETE /api/negocios/{negocioId}/casas/{casaId}/observaciones/{id}
Elimina una observación.
- **Auth**: Requerida (permisos de GestionarObservaciones)
- **Respuesta**: 204 No Content

## Notas Generales
- **Errores comunes**: 401 Unauthorized (token inválido), 403 Forbidden (sin permisos), 404 Not Found (recurso no existe).
- **Entorno de Producción**: La API usa SQL Server. Para desarrollo local, usa SQLite.
- **Swagger**: Accede a `/swagger` para probar los endpoints interactivamente.
- **Roles**: Los permisos se combinan (ej. 3 = Ver + Editar).</content>
<parameter name="filePath">D:\Embudo de Ventas\Apps\GestionHome3\ApiGestionhome\API-Documentation.md