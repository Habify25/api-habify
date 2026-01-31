# Habify Frontend

Modern React frontend for the Habify habit tracking application.

## Features

- **Authentication**: Secure login and registration with JWT tokens
- **Dashboard**: View today's habits and track completion status
- **Habit Management**: Create, edit, pause, and delete habits
- **Statistics**: Track streaks, completion rates, and achievements
- **Groups**: Create groups, compete with friends on leaderboards
- **Responsive Design**: Clean, modern UI that works on all devices

## Tech Stack

- React 18
- TypeScript
- Vite
- React Router
- Lucide React (icons)

## Getting Started

### Prerequisites

- Node.js 18+ installed
- Habify API running on `http://localhost:5286`

### Installation

```bash
cd client
npm install
```

### Development

Start the development server:

```bash
npm run dev
```

The app will be available at `http://localhost:3000`

### Production Build

Build the application:

```bash
npm run build
```

Preview the production build:

```bash
npm run preview
```

## API Integration

The frontend is configured to proxy API requests to `http://localhost:5286`. This is set in `vite.config.ts`:

```typescript
proxy: {
  '/api': {
    target: 'http://localhost:5286',
    changeOrigin: true,
  }
}
```

## Project Structure

```
client/
├── src/
│   ├── components/        # Reusable components
│   │   └── Layout.tsx     # Main layout with navigation
│   ├── contexts/          # React contexts
│   │   └── AuthContext.tsx
│   ├── lib/               # Utilities
│   │   └── api.ts         # API client
│   ├── pages/             # Page components
│   │   ├── Dashboard.tsx
│   │   ├── Habits.tsx
│   │   ├── Groups.tsx
│   │   ├── Stats.tsx
│   │   ├── Profile.tsx
│   │   ├── Login.tsx
│   │   └── Register.tsx
│   ├── types/             # TypeScript types
│   │   └── index.ts
│   ├── App.tsx            # Main app with routing
│   ├── main.tsx           # Entry point
│   └── index.css          # Global styles
├── index.html
├── package.json
├── tsconfig.json
├── vite.config.ts
└── README.md
```

## Key Features

### Dashboard
- View all habits for today
- Quick check-in/check-out with a single click
- Visual indicators for completed habits
- Summary statistics (total habits, completed, remaining, completion %)

### Habits Management
- Create new habits with custom categories and frequencies
- Edit existing habits
- Pause/resume habits without deleting them
- View detailed statistics (current streak, longest streak, total completions)
- Delete habits

### Groups & Leaderboards
- Create groups and invite friends with unique codes
- Join existing groups using invite codes
- View weekly and monthly leaderboards
- Track your ranking within the group

### Statistics
- Weekly, monthly, and total points
- Level progression (1 level per 100 points)
- Visual progress indicators

### Profile
- View account information
- Sign out

## Design System

The app uses a consistent design system with:
- Color palette based on CSS custom properties
- Spacing scale (0.25rem increments)
- Typography scale
- Reusable button and form styles
- Card-based layouts
- Smooth transitions and hover effects

## Authentication Flow

1. User registers or logs in
2. JWT token is stored in localStorage
3. Token is included in all API requests via Authorization header
4. Token persists across page refreshes
5. User can log out to clear the token

## Development Tips

- Hot module replacement is enabled for fast development
- TypeScript strict mode is enabled for type safety
- Use the browser console to debug API calls
- Check the Network tab for API response details

## Future Enhancements

Potential features to add:
- Photo upload for habit check-ins
- Calendar view of habit completions
- Custom themes and color schemes
- Push notifications for reminders
- Social features (following users, public profiles)
- Habit templates and suggestions
- Export data to CSV/JSON
- Dark mode
