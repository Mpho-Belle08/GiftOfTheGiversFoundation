🌍 Gift of the Givers Foundation - Disaster Relief Management System

A comprehensive web application for managing disaster relief operations, built with ASP.NET Core MVC, Azure SQL, and Azure DevOps.

📋 Table of Contents
- [Features](features)
- [Technology Stack](technology-stack)
- [Project Structure](project-structure)
- [Prerequisites](prerequisites)
- [Setup & Installation](setup--installation)
- [Database Configuration](database-configuration)
- [Running the Application](running-the-application)
- [Azure DevOps Pipeline](azure-devops-pipeline)
- [API Endpoints](api-endpoints)
- [User Roles](user-roles)
- [Contributing](contributing)
- [Deployment](deployment)

✨ Features

🔐 Authentication & Authorization
- User registration and login system
- Role-based access control (Admin, Volunteer, Donor)
- Secure password hashing
- Profile management

🚨 Disaster Incident Reporting
- Report natural disasters and emergencies
- Geographic location tracking
- Incident status management (Reported, Investigating, Resolved)
- Real-time incident dashboard

💰 Resource Donation Management
- Donate resources (food, clothing, medical supplies)
- Donation tracking and status updates
- Inventory management
- Distribution coordination

👥 Volunteer Management
- Volunteer registration and profile management
- Skills and availability tracking
- Task assignment system
- Volunteer contribution tracking

🛠 Technology Stack

Backend
- Framework: ASP.NET Core 6.0 MVC
- Authentication: ASP.NET Core Identity
- ORM: Entity Framework Core
- Database: Azure SQL Server
- Logging: Serilog

Frontend
- UI Framework: Razor Pages with Bootstrap 5
- Styling: CSS3, Bootstrap Icons
- JavaScript: jQuery, AJAX for dynamic content

DevOps & Infrastructure
- Version Control: Azure Repos (Git)
- CI/CD: Azure Pipelines
- Hosting: Azure App Service
- Database: Azure SQL
- Monitoring: Application Insights

 📁 Project Structure
GiftOfTheGivers/
├── Controllers/ # MVC Controllers
│ ├── HomeController.cs
│ ├── AccountController.cs
│ ├── IncidentController.cs
│ ├── DonationController.cs
│ └── VolunteerController.cs
├── Models/ # Data Models
│ ├── ApplicationUser.cs
│ ├── DisasterIncident.cs
│ ├── Donation.cs
│ ├── Volunteer.cs
│ └── ViewModels/
├── Views/ # Razor Views
│ ├── Home/
│ ├── Account/
│ ├── Incident/
│ ├── Donation/
│ └── Volunteer/
├── Services/ # Business Logic
│ ├── IIncidentService.cs
│ ├── IDonationService.cs
│ └── IVolunteerService.cs
├── Data/ # Data Access
│ └── ApplicationDbContext.cs
├── Migrations/ # EF Core Migrations
├── wwwroot/ # Static Files
└── Program.cs # Application Entry Point
