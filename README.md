## First git clone to the project 
### https://github.com/Habify25/api.git

## Then its important to create a branch when working on a branch and then merge to the main branch 
## Create a branch
### git checkout -b <new-branch-name>

## Push the new branch 
### git push -u origin <new-branch-name>

## Packages to install (Habify, PostgreSQL, Identity + JWT)
### Required NuGet packages
#### Infrastructure / Data (EF Core + PostgreSQL)
    Microsoft.EntityFrameworkCore
    Microsoft.EntityFrameworkCore.Design
    Microsoft.EntityFrameworkCore.Tools
    Npgsql.EntityFrameworkCore.PostgreSQL
#### JWT Authentication
    Microsoft.AspNetCore.Authentication.JwtBearer
    System.IdentityModel.Tokens.Jwt
#### Swagger 
    Swashbuckle.AspNetCore

#### Test swagger
localhost.../swagger/route

## How to run

```bash
cd src/Habify.Api
dotnet build
dotnet run

# Habify - Full Stack Setup

Complete guide for running the Habify application with both backend and frontend.

## Project Structure

```
project/
├── src/Habify.Api/          # ASP.NET Core backend
│   ├── Controllers/         # API endpoints
│   ├── Models/              # Data models
│   ├── Services/            # Business logic
│   ├── Repositories/        # Data access
│   ├── Auth/                # Authentication
│   └── Program.cs           # Backend entry point
└── client/                  # React frontend
    ├── src/                 # Frontend source
    │   ├── pages/           # Page components
    │   ├── components/      # Reusable components
    │   ├── contexts/        # React contexts
    │   └── lib/             # Utilities & API client
    └── package.json
```

## Prerequisites

- .NET 10 SDK
- Node.js 18+
- PostgreSQL database

## Quick Start

### 1. Start the Backend API

```bash
cd src/Habify.Api
dotnet restore
dotnet run
```

The API will run on `http://localhost:5286`

### 2. Start the Frontend

Open a new terminal:

```bash
cd client
npm install
npm run dev
```

The frontend will run on `http://localhost:3000`

### 3. Access the Application

Open your browser to `http://localhost:3000` and create an account!

## API Documentation

The backend API is running at `http://localhost:5286`

### Key Endpoints

#### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token

#### Habits
- `GET /api/v1/habits` - Get all user's habits
- `POST /api/v1/habits` - Create new habit
- `PUT /api/v1/habits/{id}` - Update habit
- `DELETE /api/v1/habits/{id}` - Delete habit
- `PATCH /api/v1/habits/{id}/pause` - Pause habit
- `PATCH /api/v1/habits/{id}/resume` - Resume habit

#### Check-ins
- `POST /api/v1/habits/{habitId}/checkins` - Create/update check-in
- `GET /api/v1/habits/{habitId}/checkins` - Get check-ins for date range
- `POST /api/v1/habits/{habitId}/checkins/{checkinId}/photo` - Upload photo

#### Dashboard
- `GET /api/v1/dashboard/today` - Get today's habits
- `GET /api/v1/dashboard/summary` - Get dashboard summary

#### Groups
- `GET /api/v1/groups` - Get user's groups
- `POST /api/v1/groups` - Create group
- `POST /api/v1/groups/join` - Join group by invite code
- `GET /api/v1/groups/{groupId}/leaderboard/weekly` - Weekly leaderboard
- `GET /api/v1/groups/{groupId}/leaderboard/monthly` - Monthly leaderboard

#### Statistics
- `GET /api/v1/users/me/stats` - Get user statistics

## Database

The application uses PostgreSQL with Entity Framework Core. The database connection string is configured in `appsettings.json`.

### Migrations

Migrations are already created. The database will be created automatically when you run the API for the first time.

## Authentication

The application uses JWT (JSON Web Tokens) for authentication:

1. User registers or logs in
2. API returns a JWT token
3. Frontend stores token in localStorage
4. Token is included in all subsequent API requests
5. Token expires after a configured time (see `appsettings.json`)

## Development Workflow

### Backend Development

1. Make changes to the backend code
2. The application will auto-reload with dotnet watch
3. Test endpoints using a REST client or the frontend

### Frontend Development

1. Make changes to React components
2. Changes are hot-reloaded instantly
3. API calls are proxied to the backend automatically

## Production Deployment

### Backend

```bash
cd src/Habify.Api
dotnet publish -c Release -o ./publish
```

### Frontend

```bash
cd client
npm run build
```

The built files will be in `client/dist/` and can be served by any static file server.

## Troubleshooting

### Port Already in Use

If ports 5286 or 3000 are in use, you can change them:

- Backend: Edit `launchSettings.json` in `Properties/`
- Frontend: Edit `vite.config.ts` server port

### CORS Issues

CORS is configured in the backend `Program.cs`. If you change the frontend URL, update the CORS policy.

### Database Connection

Make sure PostgreSQL is running and the connection string in `appsettings.json` is correct.

## Features

### Implemented
- User authentication (register/login)
- Habit CRUD operations
- Daily check-ins
- Habit statistics and streaks
- Groups with invite codes
- Weekly/monthly leaderboards
- User stats and leveling system
- Dashboard with today's habits

### Ready for Enhancement
- Photo uploads for check-ins (backend ready)
- Email verification
- Password reset
- User profiles with avatars
- Social features
- Habit templates
- Notifications

## Contributing

1. Create a feature branch from `main`
2. Make your changes
3. Test both backend and frontend
4. Submit a pull request

## License

This project is for educational purposes.

