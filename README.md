# Bug Hunting & Ticket Automation System

A comprehensive microservices-based application for automating bug tracking and ticket creation workflow between Engineering and Development teams using AI agents.

## Architecture

### Backend Services
- **API Gateway**: Central entry point for all requests
- **Bug Detection Service**: Analyzes bugs and creates incidents
- **Ticket Management Service**: Manages ticket creation and workflow
- **Shared Models**: Common data structures and interfaces

### Frontend Applications
- **Angular Dashboard**: For engineers to report bugs and view tickets
- **Blazor Admin Dashboard**: For managers to oversee and manage workflow

### AI Agents
- Automated bug analysis and prioritization
- Intelligent ticket routing
- Workflow automation

### Database
- SQL Server with Entity Framework Core
- Normalized schema for bug tracking and ticket management

## Technologies
- .NET Framework 4.8+
- Entity Framework
- ASP.NET Core Web API
- Angular 16+
- Blazor Server
- SQL Server 2019+
- OpenAI/AI Agents for automation

## Setup Instructions

### Prerequisites
- .NET Framework 4.8 or higher
- SQL Server 2019+
- Node.js 18+ (for Angular)
- Visual Studio 2022

### Database Setup
1. Update connection strings in appsettings.json
2. Run migrations: `dotnet ef database update`

### Backend Setup
1. Open Backend solution in Visual Studio
2. Restore NuGet packages
3. Run API Gateway service
4. Run microservices

### Frontend Setup
#### Angular
```bash
cd Frontend/AngularDashboard
npm install
ng serve
```

#### Blazor
```bash
cd Frontend/BblazorAdmin
dotnet run
```

## Key Features
- Real-time bug detection and reporting
- Automated ticket creation with AI prioritization
- Role-based access control (Engineer, Manager, Admin)
- Workflow automation and escalation
- Real-time notifications
- Comprehensive analytics dashboard
