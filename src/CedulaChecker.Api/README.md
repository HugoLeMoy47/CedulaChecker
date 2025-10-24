# CedulaChecker.Api (scaffold)

Proyecto scaffold para el backend en ASP.NET Core 8. Objetivo: subir PDFs, procesar OCR, extraer campos y verificar con proveedor externo. Incluye Hangfire (jobs) y Redis (conexión registrada).

Requisitos para development:
- .NET 8 SDK
- SQL Server (o LocalDB)
- Redis (opcional para caching)

Instrucciones rápidas (PowerShell):

1) Restaurar paquetes y compilar

```powershell
dotnet restore src/CedulaChecker.Api
dotnet build src/CedulaChecker.Api
```

2) Migraciones (usar EF tools) - ejemplo usando LocalDB

```powershell
cd src/CedulaChecker.Api
dotnet ef migrations add InitialCreate --project . --startup-project .
dotnet ef database update --project . --startup-project .
```

3) Ejecutar la API

```powershell
dotnet run --project src/CedulaChecker.Api
```

Notas:
- El adaptador OCR (`TesseractOcrAdapter`) es un stub y devuelve texto de ejemplo. Reemplazar por integración real (Tesseract o Azure/Google) en `Services`.
- Hangfire usa SQL Server storage; el dashboard está expuesto en `/hangfire`.
- Configurar `appsettings.json` para el `DefaultConnection`, `ExternalProvider` endpoint y `Redis` según entorno.
