# Gestión de Eventos
Aplicación web desarollada en ASP.NET Core MVC (.NET 10) para la administración de eventos. Permite gestionar participantes, controlar capacidad maxima de los eventos y pasar asistencia en tiempo real.

## Características principales
- Dashboard interactivo
- Gestión de eventos y participantes
- Motor de inscripciones
- Control de capacidad de eventos
- Gestión de conflictos
- Asistencia en tiempo real

## Tecnologías utilizadas
- Backend: C#, ASP.NET Core MVC (.NET 10)
- ORM: Entity Framework Core (Enfoque Database First vía Scaffold)
- Base de datos: SQL Server Developer Edition
- Frontend: HTML5, Razor Views (.cshtml), Bootstrap 5
- Librerias adicionales: FullCallendar v6

### Requisitos previos
- .NET10 SDK
	```PowerShell
	winget install Microsoft.DotNet.SDK.10
	```
- SQL Server
- Visual Studio 2022 o superior
- SQL Server Management Studio (SSMS) (opcional)

### Instrucciones de Instalacion y Ejecución
1. Clonar el repositorio (o descargar el proyecto):
	- `git clone`

2. Crear la base de datos:
	- Ejectuar en SSMS el script proporcionado para la creación de la base de datos y tablas

3. Ejecutar la aplicación:
	- Abrir la solución del proyecto en Visual Studio
	- Restaurar paquetes NuGet si es necesario usando el comando `dotnet restore` en la terminal del proyecto
	- Correr proyecto desde Visual Studio o con `dotnet watch` desde la terminal en carpeta del proyecto

## Imagenes
<img width="100%" alt="Vista de Inicio" src="https://github.com/user-attachments/assets/4e2f80fe-5491-4616-aa27-28598f86c35b" />
<img width="100%" alt="Vista de lista de participantes" src="https://github.com/user-attachments/assets/90104db8-8c43-4757-87a6-1a24ff5964e5" />
<img width="100%" alt="Vista de lista de eventos" src="https://github.com/user-attachments/assets/96772a7b-9d56-4394-ab36-768b894fac77" />
<img width="100%" alt="Vista de inscripciones" src="https://github.com/user-attachments/assets/983f07ad-3473-43d4-ba15-b1c90079d2e6" />