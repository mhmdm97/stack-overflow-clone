# Stack Overflow Clone - Backend API

A minimal Stack Overflow clone backend API built with .NET 8, Entity Framework Core, and PostgreSQL, featuring Azure AD authentication with a development mode fallback.

## Features

- **Clean Architecture**: Organized into API, Application, Core, and Infrastructure layers
- **Authentication**: Azure AD (Microsoft Identity) with JWT bearer tokens + development mock mode
- **Database**: PostgreSQL with Entity Framework Core
- **API Documentation**: Swagger/OpenAPI
- **CORS**: Configured for React frontend
- **RESTful API**: Complete CRUD operations for questions, answers, users, tags, and votes

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/download/) or [Docker](https://www.docker.com/)
- (Optional) Azure AD tenant for production authentication

## Getting Started

### 1. Clone and Setup

```bash
cd backend
```

### 2. Start PostgreSQL with Docker

```bash
docker-compose up -d
```

This will start PostgreSQL on `localhost:5432` with:
- Database: `stackoverflow_clone`
- Username: `postgres`
- Password: `postgres`

### 3. Configure Application Settings

The application is pre-configured to run in **development mode** with mock authentication.

**Option A: Development Mode (Default - No Azure AD Required)**

No configuration needed! The application will use mock JWT authentication.

**Option B: Azure AD Authentication (Production)**

1. Register your application in [Azure Portal](https://portal.azure.com):
   - Go to Azure Active Directory > App registrations > New registration
   - Set Redirect URI to: `https://yourdomain.com/signin-oidc`
   - Create a client secret in **Certificates & secrets**

2. Update `appsettings.json` or set environment variables:

```bash
# Using environment variables (recommended for production)
export AzureAd__TenantId="your-tenant-id"
export AzureAd__ClientId="your-client-id"
export AzureAd__ClientSecret="your-client-secret"
export Development__UseMockAuth="false"
```

Or update `backend/src/API/appsettings.json`:

```json
{
  "AzureAd": {
    "TenantId": "your-tenant-id-here",
    "ClientId": "your-client-id-here",
    "ClientSecret": "your-client-secret-here"
  },
  "Development": {
    "UseMockAuth": false
  }
}
```

### 4. Apply Database Migrations

```bash
cd src/API
dotnet ef migrations add InitialCreate --project ../Infrastructure
dotnet ef database update
```

Or migrations will be applied automatically on startup!

### 5. Run the Application

```bash
cd src/API
dotnet run
```

The API will be available at:
- **HTTPS**: `https://localhost:5001`
- **Swagger UI**: `https://localhost:5001/swagger`

## API Endpoints

### Authentication
- `GET /api/auth/me` - Get current user info (requires auth)
- `POST /api/auth/mock-login` - Mock login (development only)

### Questions
- `GET /api/questions` - List all questions (pagination, sorting, filtering)
- `GET /api/questions/{id}` - Get question with answers
- `POST /api/questions` - Create new question (requires auth)
- `PUT /api/questions/{id}/vote` - Upvote/downvote question (requires auth)
- `GET /api/questions/search` - Search by keywords/tags

### Answers
- `POST /api/questions/{questionId}/answers` - Post answer (requires auth)
- `PUT /api/answervotes/{id}/vote` - Upvote/downvote answer (requires auth)
- `PUT /api/answervotes/{id}/accept` - Mark as accepted (author only, requires auth)

### Users
- `GET /api/users/{id}` - Get user profile
- `GET /api/users/{id}/questions` - Get user's questions
- `GET /api/users/{id}/answers` - Get user's answers

### Tags
- `GET /api/tags` - Get all tags with counts
- `GET /api/tags/search?q=keyword` - Autocomplete tags

## Development Mode - Mock Authentication

When `Development:UseMockAuth` is `true`, you can test the API without Azure AD:

### Mock Login Request

```bash
POST https://localhost:5001/api/auth/mock-login
Content-Type: application/json

{
  "email": "test@example.com",
  "displayName": "Test User"
}
```

Response:
```json
{
  "token": "eyJhbGci...",
  "user": {
    "id": "...",
    "email": "test@example.com",
    "displayName": "Test User",
    "reputation": 0
  },
  "expiresIn": 3600
}
```

Use the returned token in subsequent requests:
```bash
Authorization: Bearer <token>
```

## Project Structure

```
backend/
├── src/
│   ├── API/              # Web API controllers, Program.cs
│   ├── Application/      # DTOs, business logic
│   ├── Core/             # Domain entities, interfaces
│   └── Infrastructure/   # EF Core, repositories
├── docker-compose.yml    # PostgreSQL setup
└── README.md
```

## Database Schema

- **Users**: Id, Email, DisplayName, Reputation, CreatedAt
- **Questions**: Id, Title, Body, AuthorId, Votes, ViewCount, CreatedAt, UpdatedAt
- **Answers**: Id, QuestionId, Body, AuthorId, Votes, IsAccepted, CreatedAt, UpdatedAt
- **Tags**: Id, Name, Count
- **QuestionTags**: QuestionId, TagId (many-to-many)
- **Votes**: Id, UserId, TargetId, TargetType, VoteType, CreatedAt

## Switching from Development to Production

1. Set `Development:UseMockAuth` to `false` in `appsettings.json`
2. Configure Azure AD credentials
3. Update CORS allowed origins for your production frontend URL
4. Use a secure JWT secret for production (if still using mock mode)
5. Update database connection string for production PostgreSQL

## Environment Variables

See `.env.example` for all available environment variables.

## Troubleshooting

### Database connection fails
- Ensure PostgreSQL is running: `docker ps`
- Check connection string in `appsettings.json`
- Verify database exists: `docker exec -it stackoverflow_clone_db psql -U postgres -l`

### Migrations fail
- Ensure you're in the `src/API` directory
- Run: `dotnet ef database drop` then `dotnet ef database update`

### Authentication issues
- Development mode: Ensure `Development:UseMockAuth` is `true`
- Production mode: Verify Azure AD credentials are correct
- Check token expiration (default: 60 minutes)

## License

MIT
