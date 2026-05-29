# MiniJira

Sistema de gestión de proyectos desarrollado en ASP.NET Core MVC.

## Tecnologías
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Bootstrap

## Requisitos
- .NET 8
- SQL Server
- Visual Studio Code

## Ejecutar Proyecto

dotnet restore

dotnet ef database update

dotnet run

## Cadena de conexión

Server=localhost;
Database=MiniJiraDB;
Trusted_Connection=True;
TrustServerCertificate=True

## Funcionalidades
- CRUD de proyectos
- Login y registro
- Endpoint JSON
- Patrón Repositorio
- Async/Await