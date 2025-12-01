# Auto-Detect: Bug Hunting & Ticket Automation System

A comprehensive microservices-based application for automating bug tracking and ticket creation workflow between Engineering and Development teams using AI agents.

## Quick Links

- [Setup Guide](SETUP_GUIDE.md)
- [Contributing Guidelines](CONTRIBUTING.md)
- [Code of Conduct](CODE_OF_CONDUCT.md)
- [Architecture Documentation](#architecture)

## Key Features

✅ Real-time bug detection and reporting
✅ Automated ticket creation with AI prioritization
✅ Role-based access control (Engineer, Manager, Admin)
✅ Workflow automation and escalation
✅ Real-time notifications
✅ Comprehensive analytics dashboard
✅ Microservices architecture for scalability
✅ RESTful API with Swagger documentation

## Architecture

### Backend Services (.NET 8.0)

- **API Gateway** - Central entry point for all requests
  - Bug report CRUD operations
  - Ticket management
  - User management
  - Endpoints at `http://localhost:5000`

- **Bug Detection Service** - AI-powered bug analysis
  - Bug analysis and categorization
  - Severity assessment
  - Pattern recognition
  - Endpoints at `http://localhost:5001`

- **Ticket Management Service** - Intelligent ticket routing
  - Ticket routing and assignment
  - Workflow management
  - Status tracking
  - Endpoints at `http://localhost:5002`

- **Shared Library** - Common models and data context
  - Entity models
  - Database context
  - Validation rules

### Frontend Applications

- **Angular Dashboard** - For engineers to report bugs and view tickets
  - Bug reporting interface
  - Ticket dashboard
  - Real-time notifications
  - Runs on `http://localhost:4200`

- **Blazor Admin Dashboard** - For managers to oversee workflow
  - Management console
  - Analytics and reporting
  - User management
  - Runs on `http://localhost:5003`

### Database

- SQL Server 2019+
- Entity Framework Core for data access
- Comprehensive schema with relationships
- Automated migrations support

## Technologies

- **.NET 8.0** - Backend framework
- **Entity Framework Core** - ORM
- **ASP.NET Core** - Web API
- **Angular 17+** - Frontend framework
- **Blazor** - Server-side UI
- **SQL Server 2019+** - Database
- **Docker** - Containerization
- **Swagger/OpenAPI** - API documentation
- **Serilog** - Structured logging
- **AutoMapper** - Object mapping

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [SQL Server 2019+](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Node.js 18+](https://nodejs.org/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Quick Setup

#### Windows
```bash
.\setup.bat
```

#### macOS/Linux
```bash
chmod +x setup.sh
./setup.sh
```

### Manual Setup

#### 1. Backend
```bash
cd Backend
dotnet restore
dotnet build
dotnet run --project ApiGateway
```

#### 2. Frontend - Angular
```bash
cd Frontend/AngularDashboard
npm install
npm start
```

#### 3. Frontend - Blazor
```bash
cd Frontend/BblazorAdmin
dotnet run
```

#### 4. Database
```bash
# Create database
sqlcmd -S . -U sa -P YourPassword -Q "CREATE DATABASE AutoDetectDB"

# Run migrations
cd Backend/ApiGateway
dotnet ef database update
```

## Project Structure

```
Auto-Detect/
├── Backend/
│   ├── ApiGateway/                    # Main API service
│   │   ├── Controllers/
│   │   ├── appsettings.json
│   │   ├── Program.cs
│   │   └── Dockerfile
│   ├── BugDetectionService/           # Bug analysis service
│   ├── TicketManagementService/       # Ticket management service
│   ├── Shared/                        # Shared models and data
│   │   ├── Models.cs
│   │   ├── DbContext.cs
│   │   └── AutoDetect.Shared.csproj
│   └── Backend.sln
├── Frontend/
│   ├── AngularDashboard/              # Engineer dashboard
│   │   ├── src/
│   │   ├── package.json
│   │   └── angular.json
│   └── BblazorAdmin/                  # Admin dashboard
│       └── Pages/
├── Database/
│   └── DbSchema.sql                   # Database schema
├── AIAgents/                          # AI agent services
├── .vscode/                           # VS Code configuration
├── .github/                           # GitHub workflows
├── docker-compose.yml                 # Docker composition
├── .gitignore
├── .editorconfig
├── SETUP_GUIDE.md
├── CONTRIBUTING.md
├── CODE_OF_CONDUCT.md
├── LICENSE
└── README.md
```

## API Endpoints

### Bugs API
- `GET /api/bugs` - Get all bugs
- `GET /api/bugs/{id}` - Get bug by ID
- `POST /api/bugs` - Create bug
- `PUT /api/bugs/{id}` - Update bug
- `DELETE /api/bugs/{id}` - Delete bug

### Tickets API
- `GET /api/tickets` - Get all tickets
- `GET /api/tickets/{id}` - Get ticket by ID
- `POST /api/tickets` - Create ticket
- `PUT /api/tickets/{id}/assign` - Assign ticket
- `POST /api/tickets/{id}/comments` - Add comment
- `PUT /api/tickets/{id}/close` - Close ticket

### Users API
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID

### Health Check
- `GET /health` - Service health status

See `/swagger` for interactive API documentation.

## Docker Deployment

```bash
# Build and run with Docker Compose
docker-compose up -d

# View logs
docker-compose logs -f

# Stop services
docker-compose down
```

## Development Workflow

1. Create feature branch: `git checkout -b feature/your-feature`
2. Make changes and commit: `git commit -m "feat: your feature"`
3. Push: `git push origin feature/your-feature`
4. Create Pull Request

See [CONTRIBUTING.md](CONTRIBUTING.md) for detailed guidelines.

## Troubleshooting

### Connection String Issues
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database exists

### Port Conflicts
- API Gateway: 5000
- Bug Detection: 5001
- Ticket Management: 5002
- Angular: 4200
- Blazor: 5003

Modify port in `launchSettings.json` if needed.

### npm Install Issues
```bash
npm cache clean --force
rm -rf node_modules package-lock.json
npm install
```

## Performance & Monitoring

- Structured logging with Serilog
- Database query optimization with indexes
- API rate limiting (configurable)
- Real-time monitoring dashboard
- Performance metrics tracking

## Security

- SQL injection prevention with parameterized queries
- CORS configuration
- Input validation
- Role-based authorization
- Password hashing with secure algorithms

## Testing

```bash
# Backend tests
dotnet test Backend/Backend.sln

# Frontend tests
cd Frontend/AngularDashboard
npm test
```

## CI/CD

GitHub Actions workflow automatically runs tests on push/PR to main and develop branches.

## License

This project is licensed under the MIT License - see [LICENSE](LICENSE) file for details.

## Support

- 📖 [Documentation](SETUP_GUIDE.md)
- 🐛 [Report Issues](https://github.com/your-repo/issues)
- 💬 [Discussions](https://github.com/your-repo/discussions)

## Authors

- **Development Team** - Initial work

## Roadmap

- [ ] AI-powered bug analysis enhancement
- [ ] Mobile app for on-the-go notifications
- [ ] Advanced analytics and reporting
- [ ] Integration with popular project management tools
- [ ] Webhook support for external systems
- [ ] Custom workflow templates
- [ ] Multi-tenancy support
- [ ] Performance optimization

## Contributing

Contributions are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) for details on our code of conduct and the process for submitting pull requests.

---

**Last Updated:** November 2024
**Status:** Active Development
