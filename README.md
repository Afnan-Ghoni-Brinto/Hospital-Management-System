# Hospital Management System

A Windows desktop application for managing day-to-day hospital work, built with C# Windows Forms and SQL Server as a project for an Object Oriented Programming 2 (OOP2) course.

## Features

| Role | What they can do |
|---|---|
| Admin | Manage users and user types, register patients, manage appointments and payments |
| Receptionist | Register patients, book appointments, record payments |
| Doctor | Manage tests, diagnoses and medicines, update appointment status |

## Built with

- C# and Windows Forms (.NET Framework 4.8)
- Microsoft SQL Server Express
- ADO.NET (`System.Data.SqlClient`)

## Getting started

### Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload (a version that opens `.slnx` files)
- SQL Server Express and SQL Server Management Studio (SSMS)

### Setup

1. Clone the repository:
   ```
   git clone https://github.com/Afnan-Ghoni-Brinto/Hospital-Management-System.git
   ```
2. In SSMS, open `database/schema.sql` and run it.
3. The app connects to `localhost\SQLEXPRESS`. If your server name is different, change the connection string in `testHMS/DBAccessHelper.cs`.
4. Open `testHMS.slnx` in Visual Studio and press **F5**.

### Demo accounts

| Role | Email | Password |
|---|---|---|
| Admin | admin@example.com | admin123 |
| Receptionist | reception@example.com | reception123 |
| Doctor | doctor@example.com | doctor123 |

## Database

Tables: `UserType`, `Users`, `Patient`, `Appointment`, `Test`, `Diagnosis`, `Medicine`, `Payment`.

## Known limitations

This is a learning project and is not meant for real patient data.

- SQL queries are built by joining strings, so the app is open to SQL injection.
- Passwords are stored as plain text.
- The doctor list on the appointment screen shows admin accounts instead of doctors.
- New tests and payments are not linked to an appointment.
- Test fees cannot be entered from the app.
