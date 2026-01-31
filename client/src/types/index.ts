export interface AuthResponse {
  accessToken: string;
  expiresAtUtc: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface Habit {
  habitId: number;
  name: string;
  category: string;
  frequencyType: string;
  targetValue?: number;
  reminderTime?: string;
  isActive: boolean;
  createdAt: string;
}

export interface HabitCreate {
  name: string;
  category?: string;
  frequencyType?: string;
  targetValue?: number;
  reminderTime?: string;
}

export interface DailyCheckin {
  checkinId: number;
  habitId: number;
  date: string;
  completed: boolean;
  notes?: string;
  photoPath?: string;
  createdAt: string;
}

export interface CheckinCreate {
  date: string;
  completed: boolean;
  notes?: string;
}

export interface HabitStats {
  totalCompleted: number;
  completedThisMonth: number;
  currentStreak: number;
  longestStreak: number;
}

export interface Group {
  groupId: number;
  name: string;
  inviteCode: string;
  createdAt: string;
}

export interface GroupCreate {
  name: string;
}

export interface LeaderboardEntry {
  userId: string;
  checkinCount: number;
}

export interface TodayHabit {
  habitId: number;
  name: string;
  category: string;
  completedToday: boolean;
}

export interface TodayDashboard {
  totalHabits: number;
  completedHabits: number;
  leftHabits: number;
  habits: TodayHabit[];
}

export interface DashboardSummary {
  totalHabits: number;
  completedToday: number;
  remainingHabits: number;
  completionPercentage: number;
}

export interface UserStats {
  weeklyPoints: number;
  monthlyPoints: number;
  totalPoints: number;
  level: number;
}
