# Development Environment Setup Guide

## Prerequisites

- **Visual Studio 2022** (Community or higher)
- **.NET 8.0 SDK** or later
- **SQL Server 2019** or higher
- **Node.js 18+** with npm
- **Git**

## Quick Setup

### Windows
Run the setup script:
```bash
.\setup.bat
```

### macOS/Linux
Run the setup script:
```bash
chmod +x setup.sh
./setup.sh
```

## Manual Setup

### 1. Backend Setup

Navigate to the Backend directory:
```bash
cd Backend
dotnet restore
```

Update the connection string in `ApiGateway/appsettings.json`:
```json
"ConnectionStrings": {
  "AutoDetectConnection": "Server=YOUR_SERVER;Database=AutoDetectDB;Trusted_Connection=true;"
}
```

Run database migrations:
```bash
cd ApiGateway
dotnet ef database update
cd ..
```

Start the API Gateway:
```bash
dotnet run --project ApiGateway
```

The API will be available at `http://localhost:5000`

### 2. Frontend Setup

#### Angular Dashboard
```bash
cd Frontend/AngularDashboard
npm install
npm start
```

Navigate to `http://localhost:4200`

#### Blazor Admin Dashboard
```bash
cd Frontend/BblazorAdmin
dotnet run
```

Navigate to `http://localhost:5002`

## Database Setup

1. Create the database:
```sql
CREATE DATABASE AutoDetectDB;
USE AutoDetectDB;
```

2. Run the schema script:
   - Open `Database/DbSchema.sql` in SQL Server Management Studio
   - Execute all scripts

3. Or use Entity Framework migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Project Structure

```
Auto-Detect/
├── Backend/
│   ├── ApiGateway/              # API Gateway service
│   ├── BugDetectionService/     # Bug detection microservice
│   ├── TicketManagementService/ # Ticket management microservice
│   ├── Shared/                  # Shared models and data context
│   └── Backend.sln              # Solution file
├── Frontend/
│   ├── AngularDashboard/        # Angular dashboard for engineers
│   └── BblazorAdmin/            # Blazor admin dashboard
├── Database/
│   └── DbSchema.sql             # Database schema
├── AIAgents/                    # AI agent services (to be implemented)
└── README.md                    # Project documentation
```

## Architecture Overview

### Microservices
- **API Gateway**: Central entry point for all requests
- **Bug Detection Service**: Analyzes and categorizes bug reports
- **Ticket Management Service**: Manages ticket lifecycle

### Data Layer
- Entity Framework Core with SQL Server
- Comprehensive database schema with relationships

### Frontend
- **Angular**: Responsive dashboard for bug reporting
- **Blazor**: Server-side admin dashboard

### AI Integration
- AI agents for automated bug analysis
- Intelligent ticket routing and prioritization

## Development Workflow

1. **Create a feature branch**:
   ```bash
   git checkout -b feature/your-feature-name
   ```

2. **Make changes and commit**:
   ```bash
   git add .
   git commit -m "Add your feature"
   ```

3. **Push and create a pull request**:
   ```bash
   git push origin feature/your-feature-name
   ```

## Common Commands

### Backend
```bash
# Build solution
dotnet build

# Run specific service
dotnet run --project ApiGateway

# Run tests
dotnet test

# Create migration
dotnet ef migrations add MigrationName --project ApiGateway

# Update database
dotnet ef database update --project ApiGateway
```

### Frontend (Angular)
```bash
# Install dependencies
npm install

# Start dev server
npm start

# Build for production
npm run build

# Run tests
npm test

# Run linting
npm run lint
```

## Troubleshooting

### Connection String Issues
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database exists or enable automatic creation

### Port Conflicts
- API Gateway: 5000
- Bug Detection Service: 5001
- Ticket Management Service: 5002
- Angular Dev Server: 4200
- Blazor Dashboard: 5003

Change ports in `launchSettings.json` if needed.

### npm Install Issues
- Delete `node_modules` and `package-lock.json`
- Clear npm cache: `npm cache clean --force`
- Reinstall: `npm install`

## Resources

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Angular Documentation](https://angular.io/docs)
- [Entity Framework Core](https://docs.microsoft.com/ef/)
- [Blazor Documentation](https://docs.microsoft.com/aspnet/core/blazor/)
