# 🎓 Student Support & Complaint Management CRM

> BL3004 – Database Systems in Business Lab | FAST-NUCES | Spring 2026

## 📌 Overview
A web-based CRM system to manage student records and complaints.
Built with ASP.NET Core Razor Pages, C#, SQL Server, and ADO.NET.

## 👨‍💻 Developer
- **Name:** Muhammad Hassan Ubaid
- **University:** FAST-NUCES Faisalabad
- **Course:** BL3004 – Database Systems in Business Lab
- **Semester:** Spring 2026
- **Class:** BSBA-6A
- **Lab Instructor:** Muzaffar Abbas

## 🛠️ Technologies
- ASP.NET Core Razor Pages (.NET 8)
- C# / ADO.NET (Microsoft.Data.SqlClient)
- SQL Server
- Bootstrap 5
- VS Code

## 🗃️ Database Schema
- **Departments** – stores university departments
- **Students** – stores students, linked to a department
- **ComplaintCategories** – stores complaint types
- **Complaints** – stores complaints, linked to student & category

## 📋 Modules
### 👨‍🎓 Students Module
- Add Student
- List Students
- Edit Student
- Delete Student

### 📋 Complaints Module
- Add Complaint
- List Complaints
- Edit Complaint
- Delete Complaint

## 🚀 How to Run

### 1. Database Setup
- Open SQL Server Management Studio (SSMS)
- Run the SQL script to create database and tables
- Run the sample data script

### 2. Project Setup
```bash
# Clone the repository
git clone https://github.com/hh3538962/StudentCRM.git
cd StudentCRM

# Install dependencies
dotnet add package Microsoft.Data.SqlClient

# Update connection string in appsettings.json
# Change Server name to your SQL Server instance

# Run the project
dotnet run
```

### 3. Open Browser
http://localhost:5072/

## 📁 Folder Structure
StudentCRM/
├── Pages/
│   ├── Students/       ← Students CRUD (8 files)
│   ├── Complaints/     ← Complaints CRUD (8 files)
│   └── Shared/         ← Layout & navbar
├── Models/             ← Data model classes
├── Data/               ← DatabaseHelper (ADO.NET)
├── appsettings.json    ← Connection string
└── Program.cs          ← App startup

## 🗄️ Database Tables
| Table | Description |
|---|---|
| Departments | Stores department info |
| Students | Stores student records |
| ComplaintCategories | Stores complaint types |
| Complaints | Stores all complaints |

## 🔗 Relationships
- One Department → Many Students
- One Student → Many Complaints
- One ComplaintCategory → Many Complaints
