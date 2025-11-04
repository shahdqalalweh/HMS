
# 🏥 HMS - Hospital Management System

A simple **.NET 8 Web API** built using **Clean Architecture** and **Entity Framework Core (SQLite)**.  
This project demonstrates a minimal layered structure and dependency injection to manage **Patients**.

## 🧩 Project Layers
- **HMS.API** → Presentation layer (Controllers, Swagger)
- **HMS.Application** → Business logic & service layer
- **HMS.Domain** → Entities and core domain models
- **HMS.Infrastructure** → Database context and repository implementation

## ⚙️ Features
- CRUD operations for **Patients**
- SQLite local database (`hms.db`)
- Clean Architecture structure
- Swagger UI enabled

## 🚀 How to Run
From the **HMS.API** project folder:
```bash
dotnet restore
dotnet tool install --global dotnet-ef  # if not installed
dotnet add package Microsoft.AspNetCore.OpenApi --version 8.0.0
dotnet add package Swashbuckle.AspNetCore --version 6.5.0
# (EF packages already referenced in Infrastructure project)
dotnet ef migrations add Init
dotnet ef database update
dotnet run
```
Then open **Swagger UI** at the URL printed in the console (similar to):
```
https://localhost:xxxx/swagger
```

## 📁 Structure
```
HMS/
├── HMS.API/
│   └── Controllers/
├── HMS.Application/
│   ├── Interfaces/
│   └── Services/
├── HMS.Domain/
│   └── Entities/
└── HMS.Infrastructure/
    ├── Data/
    └── Repositories/
```

## ✅ Notes
- This is a minimal proof-of-concept; extend with Doctors, Appointments, and Billing later.
- If you prefer using an appsettings.json connection string, you can move the inline connection from `Program.cs` to configuration.
