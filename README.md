# Stack Overflow Clone

A full-stack Stack Overflow clone with .NET 8 Web API backend and React TypeScript frontend, featuring Azure AD authentication with development mode fallback.

## Features

### Backend (.NET 8 Web API)
- ✅ Clean Architecture (API, Application, Core, Infrastructure)
- ✅ Entity Framework Core with PostgreSQL
- ✅ Azure AD authentication with Microsoft.Identity.Web
- ✅ Development mock authentication mode (no Azure AD required)
- ✅ RESTful API with Swagger/OpenAPI documentation
- ✅ CORS configured for React frontend
- ✅ Repository pattern and Unit of Work
- ✅ Comprehensive API endpoints for questions, answers, users, tags, and votes

### Frontend (React + TypeScript)
- ✅ React 18 with TypeScript
- ✅ Vite for fast development and building
- ✅ MSAL for Azure AD authentication
- ✅ Mock authentication mode for development
- ✅ Tailwind CSS with dark/light theme support
- ✅ React Router for navigation
- ✅ Axios for API calls
- ✅ Fully responsive and accessible (WCAG AA)
- ✅ Markdown support with syntax highlighting

## Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (v18+)
- [Docker](https://www.docker.com/) (for PostgreSQL)

### 1. Start PostgreSQL

```bash
cd backend
docker-compose up -d
```

### 2. Start Backend API

```bash
cd backend/src/API
dotnet run
```

The API will be available at `https://localhost:5001` with Swagger at `https://localhost:5001/swagger`

### 3. Start Frontend

```bash
cd frontend
npm install
npm run dev
```

The frontend will be available at `http://localhost:5173`

### 4. Login (Development Mode)

1. Open `http://localhost:5173`
2. Click "Login"
3. Enter any email (e.g., `test@example.com`)
4. Start asking and answering questions!

## Project Structure

```
stack-overflow-clone/
├── backend/
│   ├── src/
│   │   ├── API/              # Web API controllers, Program.cs
│   │   ├── Application/      # DTOs, business logic
│   │   ├── Core/             # Domain entities, interfaces
│   │   └── Infrastructure/   # EF Core, repositories
│   ├── docker-compose.yml    # PostgreSQL setup
│   └── README.md
├── frontend/
│   ├── src/
│   │   ├── components/       # Reusable components
│   │   ├── pages/            # Page components
│   │   ├── context/          # React contexts
│   │   ├── services/         # API service layer
│   │   ├── types/            # TypeScript interfaces
│   │   └── config/           # Configuration
│   └── README.md
└── README.md
```

## Development vs Production

### Development Mode (Default)

**No Azure AD required!** The application uses mock JWT authentication for easy local development.

- Backend: `Development:UseMockAuth = true` in `appsettings.json`
- Frontend: `VITE_USE_MOCK_AUTH = true` in `.env`

### Production Mode (Azure AD)

See detailed setup instructions in:
- [Backend README](backend/README.md)
- [Frontend README](frontend/README.md)

## API Endpoints

### Authentication
- `GET /api/auth/me` - Get current user
- `POST /api/auth/mock-login` - Mock login (dev only)

### Questions
- `GET /api/questions` - List questions (pagination, sorting, filtering)
- `GET /api/questions/{id}` - Get question with answers
- `POST /api/questions` - Create question (auth required)
- `PUT /api/questions/{id}/vote` - Vote on question (auth required)
- `GET /api/questions/search` - Search questions

### Answers
- `POST /api/questions/{questionId}/answers` - Post answer (auth required)
- `PUT /api/answervotes/{id}/vote` - Vote on answer (auth required)
- `PUT /api/answervotes/{id}/accept` - Accept answer (author only)

### Users
- `GET /api/users/{id}` - Get user profile
- `GET /api/users/{id}/questions` - Get user's questions
- `GET /api/users/{id}/answers` - Get user's answers

### Tags
- `GET /api/tags` - Get all tags
- `GET /api/tags/search` - Search/autocomplete tags

## Features Implemented

- ✅ User authentication (Azure AD + mock mode)
- ✅ Ask questions with markdown support
- ✅ Answer questions
- ✅ Upvote/downvote questions and answers
- ✅ Accept answers (question author only)
- ✅ Tag system with autocomplete
- ✅ Search questions by keywords and tags
- ✅ User profiles with reputation
- ✅ Dark/light theme with system preference detection
- ✅ Fully responsive mobile-first design
- ✅ Accessibility features (WCAG AA compliant)
- ✅ Pagination, sorting, and filtering
- ✅ View counts
- ✅ Markdown rendering with syntax highlighting

## Tech Stack

### Backend
- .NET 8
- Entity Framework Core
- PostgreSQL
- Microsoft.Identity.Web (Azure AD)
- Swagger/OpenAPI

### Frontend
- React 18
- TypeScript
- Vite
- Tailwind CSS
- React Router
- Axios
- MSAL (@azure/msal-react)
- react-markdown
- react-syntax-highlighter

## Database Schema

- **Users**: Id, Email, DisplayName, Reputation, CreatedAt
- **Questions**: Id, Title, Body, AuthorId, Votes, ViewCount, CreatedAt, UpdatedAt
- **Answers**: Id, QuestionId, Body, AuthorId, Votes, IsAccepted, CreatedAt, UpdatedAt
- **Tags**: Id, Name, Count
- **QuestionTags**: QuestionId, TagId (junction table)
- **Votes**: Id, UserId, TargetId, TargetType, VoteType, CreatedAt

## Documentation

- [Backend Documentation](backend/README.md) - Detailed backend setup and API documentation
- [Frontend Documentation](frontend/README.md) - Detailed frontend setup and usage

## Troubleshooting

### Backend won't start
- Ensure PostgreSQL is running: `docker ps`
- Check database connection string in `appsettings.json`
- Run migrations: `dotnet ef database update`

### Frontend won't connect to API
- Ensure backend is running at `https://localhost:5001`
- Check `VITE_API_URL` in `.env`
- Verify CORS configuration in backend

### Authentication issues
- Development: Ensure mock auth is enabled in both backend and frontend
- Production: Verify Azure AD credentials are correct
- Clear browser localStorage and try again

## License

MIT

## Contributing

Contributions are welcome! This is a learning project demonstrating full-stack development with .NET and React.
