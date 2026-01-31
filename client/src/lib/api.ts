import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  Habit,
  HabitCreate,
  DailyCheckin,
  CheckinCreate,
  HabitStats,
  Group,
  GroupCreate,
  LeaderboardEntry,
  TodayDashboard,
  DashboardSummary,
  UserStats,
} from '../types';

const API_BASE = '/api/v1';

class ApiClient {
  private token: string | null = null;

  setToken(token: string | null) {
    this.token = token;
    if (token) {
      localStorage.setItem('token', token);
    } else {
      localStorage.removeItem('token');
    }
  }

  getToken() {
    if (!this.token) {
      this.token = localStorage.getItem('token');
    }
    return this.token;
  }

  private async request<T>(
    url: string,
    options: RequestInit = {}
  ): Promise<T> {
    const token = this.getToken();
    const headers: Record<string, string> = {
      'Content-Type': 'application/json',
      ...(options.headers as Record<string, string>),
    };

    if (token) {
      headers['Authorization'] = `Bearer ${token}`;
    }

    const response = await fetch(url, {
      ...options,
      headers,
    });

    if (!response.ok) {
      const error = await response.text();
      throw new Error(error || 'Request failed');
    }

    return response.json();
  }

  async register(data: RegisterRequest): Promise<AuthResponse> {
    return this.request<AuthResponse>('/api/auth/register', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async login(data: LoginRequest): Promise<AuthResponse> {
    return this.request<AuthResponse>('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async getHabits(): Promise<Habit[]> {
    return this.request<Habit[]>(`${API_BASE}/habits`);
  }

  async getHabit(id: number): Promise<Habit> {
    return this.request<Habit>(`${API_BASE}/habits/${id}`);
  }

  async createHabit(data: HabitCreate): Promise<Habit> {
    return this.request<Habit>(`${API_BASE}/habits`, {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async updateHabit(id: number, data: Partial<HabitCreate>): Promise<Habit> {
    return this.request<Habit>(`${API_BASE}/habits/${id}`, {
      method: 'PUT',
      body: JSON.stringify(data),
    });
  }

  async deleteHabit(id: number): Promise<void> {
    await this.request<void>(`${API_BASE}/habits/${id}`, {
      method: 'DELETE',
    });
  }

  async pauseHabit(id: number): Promise<Habit> {
    return this.request<Habit>(`${API_BASE}/habits/${id}/pause`, {
      method: 'PATCH',
    });
  }

  async resumeHabit(id: number): Promise<Habit> {
    return this.request<Habit>(`${API_BASE}/habits/${id}/resume`, {
      method: 'PATCH',
    });
  }

  async getHabitStats(id: number): Promise<HabitStats> {
    return this.request<HabitStats>(`${API_BASE}/habits/${id}/stats`);
  }

  async createCheckin(habitId: number, data: CheckinCreate): Promise<DailyCheckin> {
    return this.request<DailyCheckin>(`${API_BASE}/habits/${habitId}/checkins`, {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async getCheckins(
    habitId: number,
    from?: string,
    to?: string
  ): Promise<DailyCheckin[]> {
    const params = new URLSearchParams();
    if (from) params.append('from', from);
    if (to) params.append('to', to);
    const query = params.toString() ? `?${params}` : '';
    return this.request<DailyCheckin[]>(`${API_BASE}/habits/${habitId}/checkins${query}`);
  }

  async uploadCheckinPhoto(habitId: number, checkinId: number, file: File): Promise<DailyCheckin> {
    const formData = new FormData();
    formData.append('File', file);

    const token = this.getToken();
    const headers: Record<string, string> = {};
    if (token) {
      headers['Authorization'] = `Bearer ${token}`;
    }

    const response = await fetch(`${API_BASE}/habits/${habitId}/checkins/${checkinId}/photo`, {
      method: 'POST',
      headers,
      body: formData,
    });

    if (!response.ok) {
      throw new Error('Photo upload failed');
    }

    return response.json();
  }

  async getTodayDashboard(): Promise<TodayDashboard> {
    return this.request<TodayDashboard>(`${API_BASE}/dashboard/today`);
  }

  async getDashboardSummary(): Promise<DashboardSummary> {
    return this.request<DashboardSummary>(`${API_BASE}/dashboard/summary`);
  }

  async getUserStats(): Promise<UserStats> {
    return this.request<UserStats>(`${API_BASE}/users/me/stats`);
  }

  async getGroups(): Promise<Group[]> {
    return this.request<Group[]>(`${API_BASE}/groups`);
  }

  async createGroup(data: GroupCreate): Promise<Group> {
    return this.request<Group>(`${API_BASE}/groups`, {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async joinGroup(inviteCode: string): Promise<void> {
    await this.request<void>(`${API_BASE}/groups/join`, {
      method: 'POST',
      body: JSON.stringify({ inviteCode }),
    });
  }

  async getWeeklyLeaderboard(groupId: number): Promise<LeaderboardEntry[]> {
    return this.request<LeaderboardEntry[]>(`${API_BASE}/groups/${groupId}/leaderboard/weekly`);
  }

  async getMonthlyLeaderboard(groupId: number): Promise<LeaderboardEntry[]> {
    return this.request<LeaderboardEntry[]>(`${API_BASE}/groups/${groupId}/leaderboard/monthly`);
  }
}

export const api = new ApiClient();
