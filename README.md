# IdentityHub

`IdentityHub.Api` → `IdentityHub.Business` → `IdentityHub.Membership`

La API referencia a Business, donde van las reglas de negocio. Business referencia a Membership, que contiene los modelos y el contexto de Entity Framework Core para SQL Server. La API registra ese contexto al iniciar.

## Mapeo de la base de datos

Desde la raíz de la solución, ejecuta este comando para generar los modelos y el contexto en Membership a partir de la base de datos local.

```powershell
dotnet ef dbcontext scaffold "Data Source=(local); Initial Catalog=IdentityHub; Connection Timeout=30;Integrated Security=true;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o Models --context-dir .\Contexts --context Context --project IdentityHub.Membership --no-onconfiguring --no-pluralize
```
