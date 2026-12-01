# Gym Hub – Pruebas automatizadas con Selenium (C#)

Proyecto de la **Tarea 4: Pruebas Automatizadas con Selenium** (Programación III).

Aplicación web de gestión de socios de un gimnasio (ASP.NET Core 9) con **login** y un **CRUD** de socios,
más un proyecto de pruebas de interfaz hecho con **Selenium WebDriver + NUnit** en **C#**.
No se usa Selenium IDE.

## Qué se automatiza

| Historia | Descripción | Camino feliz | Negativa | Límites |
| --- | --- | :-: | :-: | :-: |
| HU-01 | Iniciar sesión | ✔ | ✔ | ✔ |
| HU-02 | Cerrar sesión y proteger el panel | ✔ | ✔ | ✔ |
| HU-03 | Registrar un socio | ✔ | ✔ | ✔ |
| HU-04 | Consultar y buscar socios | ✔ | ✔ | ✔ |
| HU-05 | Editar un socio | ✔ | ✔ | ✔ |
| HU-06 | Eliminar un socio | ✔ | ✔ | ✔ |

Son 29 escenarios. Las historias de usuario con sus criterios de aceptación y rechazo están en el tablero
de Jira / Azure DevOps entregado en la plataforma.

## Requisitos

- [.NET SDK 9](https://dotnet.microsoft.com/download)
- Google Chrome (Selenium Manager descarga el chromedriver correspondiente automáticamente)

## Ejecutar

Con ventana visible y pausas (modo demostración, ideal para grabar el video):

```powershell
.\scripts\ejecutar-pruebas.ps1
```

Rápido, sin ventana:

```powershell
.\scripts\ejecutar-pruebas.ps1 -Rapido
```

O directamente:

```powershell
dotnet test tests/GymHub.E2E/GymHub.E2E.csproj
```

Las pruebas levantan la aplicación solas en un puerto libre y con datos temporales; no hay que arrancarla.

## Resultados

Al terminar se genera:

- `reports/reporte.html`: reporte con el resultado de cada escenario, su historia, su tipo y su captura.
- `reports/capturas/*.png`: captura de pantalla automática de cada escenario.

## Estructura

```
src/GymHub.Api/              Aplicación (API + página), con login por cookie
tests/GymHub.E2E/            Pruebas Selenium
  Pages/                     Page Objects (LoginPage, SociosPage)
  Tests/                     Un archivo por historia de usuario
  Infrastructure/            Base de las pruebas, esperas, datos de partida y reporte HTML
tests/GymHub.Tests/          Pruebas de la API (xUnit)
scripts/                     Script para ejecutar las pruebas
reports/                     Reporte HTML y capturas de la última ejecución
```

## Aplicación

El usuario de prueba está configurado en `src/GymHub.Api/appsettings.json` (sección `Auth`).
Para usar la aplicación a mano: `dotnet run --project src/GymHub.Api`.
