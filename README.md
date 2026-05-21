# 🏥 Hospital Management API

ASP.NET Core Web API for hospital management with JWT authentication and role-based access control.

## 🚀 Features

- JWT Authentication
- Role-based Authorization (Doctor / Patient)
- Appointment Management
- User Registration & Login
- Secure access via JWT claims
- Entity relationships (Doctor / Patient / Appointment)
- Clean Architecture (Controller / Service / Repository)
- Entity Framework Core (Code First)


## 🧱 Architecture
HospitalManagementApi
├── Domain
├── Application
├── Infrastructure
├── Api


## 🔐 Roles

### 👨‍⚕️ Doctor
- View own appointments

### 🧑‍🦱 Patient
- Create appointments
- View own appointments


## 📦 Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger / OpenAPI
- LINQ
- Repository Pattern
- Unit of Work Pattern


## 📌 Main Endpoints

### Auth
POST /api/auth/register
POST /api/auth/login


### Appointments
POST /api/appointments
GET /api/appointments/doctor/my

## 🔑 Authentication

Use Swagger Authorize button: Bearer YOUR_JWT_TOKEN

## ⚙️ Run Project
dotnet run
Swagger UI: https://localhost:{port}/swagger

This project demonstrates secure backend development with authentication, role-based authorization, and relational database design using modern ASP.NET Core practices.