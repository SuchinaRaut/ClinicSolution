# 🏥 Clinic Appointment Booking API

A RESTful API for managing clinic appointments built with ASP.NET Core 10 and clean layered architecture.

## Features
- Manage doctors and patients
- Book, update, and cancel appointments
- Validation on all inputs
- Clean layered architecture with interfaces

## Tech Stack
- C# / .NET 10
- ASP.NET Core Web API
- In-memory data storage (PostgreSQL + EF Core coming soon)
- Dependency Injection
- Swagger / OpenAPI

## Project Structure
ClinicSolution/
├── ClinicAPI/              → Controllers, Program.cs, DI setup
├── ClinicAPI.Models/       → Doctor, Patient, Appointment models
├── ClinicAPI.Data/         → Repository interfaces + implementations
└── ClinicAPI.Services/     → Business logic and validation

## API Endpoints

### Doctors
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/Doctor | Get all doctors |
| GET | /api/Doctor/{id} | Get doctor by id |
| POST | /api/Doctor | Add a new doctor |
| DELETE | /api/Doctor/{id} | Delete a doctor |

### Patients
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/Patient | Get all patients |
| GET | /api/Patient/{id} | Get patient by id |
| POST | /api/Patient | Add a new patient |
| DELETE | /api/Patient/{id} | Delete a patient |

### Appointments
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/Appointment | Get all appointments |
| GET | /api/Appointment/doctor/{doctorId} | Get appointments by doctor |
| GET | /api/Appointment/patient/{patientId} | Get appointments by patient |
| POST | /api/Appointment | Book an appointment |
| PUT | /api/Appointment | Update an appointment |
| DELETE | /api/Appointment/{id} | Cancel an appointment |

## How to Run
```bash
git clone https://github.com/YOURUSERNAME/ClinicAPI.git
cd ClinicSolution/ClinicAPI
dotnet run
```
Then open http://localhost:5000/swagger to explore the API.

## Resume Description
> Built a RESTful Clinic Appointment Booking API using ASP.NET Core 10 with clean layered architecture (Models, Data, Services, Controllers), repository pattern with interfaces, dependency injection, and input validation.