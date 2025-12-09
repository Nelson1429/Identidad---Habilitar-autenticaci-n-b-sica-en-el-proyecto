# Instrucciones para Configurar Identity

## Pasos para completar la configuración

### 1. Restaurar paquetes NuGet

Ejecuta el siguiente comando en la terminal desde la carpeta del proyecto:

```bash
dotnet restore
```

### 2. Crear la migración de Identity

Abre la **Package Manager Console** en Visual Studio o ejecuta desde la terminal:

```bash
dotnet ef migrations add CreateIdentitySchema --context ApplicationDbContext --project sabormasterclass
```

### 3. Aplicar la migración a la base de datos

Ejecuta el siguiente comando para crear las tablas de Identity en la base de datos:

```bash
dotnet ef database update --context ApplicationDbContext --project sabormasterclass
```

O desde Package Manager Console en Visual Studio:

```
Update-Database -Context ApplicationDbContext
```

### 4. Verificar las tablas creadas

Después de ejecutar la migración, deberías ver las siguientes tablas en tu base de datos:

- `AspNetUsers`
- `AspNetRoles`
- `AspNetUserRoles`
- `AspNetUserClaims`
- `AspNetRoleClaims`
- `AspNetUserLogins`
- `AspNetUserTokens`

### 5. Compilar y ejecutar el proyecto

```bash
dotnet build
dotnet run
```

## Funcionalidades implementadas

✅ **Autenticación de usuarios**: Login, Registro y Logout
✅ **Protección de controladores**: Todos los controladores principales están protegidos con `[Authorize]`
✅ **Menú condicional**: El menú de navegación solo se muestra a usuarios autenticados
✅ **Redirección automática**: Los usuarios no autenticados son redirigidos a la página de login
✅ **Páginas personalizadas**: Login y Register con diseño acorde al proyecto

## Notas importantes

- Las reglas de contraseña están relajadas para desarrollo (mínimo 6 caracteres, sin requisitos especiales)
- La confirmación de cuenta está deshabilitada (`RequireConfirmedAccount = false`)
- El sistema usa la misma base de datos para el contexto principal y Identity

## Próximos pasos (opcional)

- Configurar roles y permisos específicos
- Agregar campos personalizados a `ApplicationUser`
- Implementar recuperación de contraseña
- Agregar autenticación de dos factores

