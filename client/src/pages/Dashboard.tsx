import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../lib/api';
import { Layout } from '../components/Layout';
import type { TodayDashboard, DashboardSummary } from '../types';
import { CheckCircle2, Circle, TrendingUp, Target, Award } from 'lucide-react';

export function Dashboard() {
  const [todayData, setTodayData] = useState<TodayDashboard | null>(null);
  const [summary, setSummary] = useState<DashboardSummary | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [today, summaryData] = await Promise.all([
        api.getTodayDashboard(),
        api.getDashboardSummary(),
      ]);
      setTodayData(today);
      setSummary(summaryData);
    } catch (error) {
      console.error('Failed to load dashboard:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const handleToggleHabit = async (habitId: number, completed: boolean) => {
    try {
      const today = new Date().toISOString().split('T')[0];
      await api.createCheckin(habitId, {
        date: today,
        completed: !completed,
      });
      await loadData();
    } catch (error) {
      console.error('Failed to toggle habit:', error);
    }
  };

  if (isLoading) {
    return (
      <Layout>
        <div style={{ textAlign: 'center', padding: 'var(--spacing-16)' }}>
          <p style={{ color: 'var(--gray-500)' }}>Loading...</p>
        </div>
      </Layout>
    );
  }

  return (
    <Layout>
      <div style={{ maxWidth: '1200px', margin: '0 auto' }}>
        <div style={{ marginBottom: 'var(--spacing-8)' }}>
          <h1>Dashboard</h1>
          <p style={{ color: 'var(--gray-600)', marginTop: 'var(--spacing-2)' }}>
            Track your daily habits and progress
          </p>
        </div>

        <div
          style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(auto-fit, minmax(250px, 1fr))',
            gap: 'var(--spacing-6)',
            marginBottom: 'var(--spacing-8)',
          }}
        >
          <StatCard
            icon={<Target size={24} color="var(--primary-600)" />}
            label="Total Habits"
            value={summary?.totalHabits || 0}
            color="var(--primary-100)"
          />
          <StatCard
            icon={<CheckCircle2 size={24} color="var(--success-600)" />}
            label="Completed Today"
            value={summary?.completedToday || 0}
            color="var(--success-50)"
          />
          <StatCard
            icon={<TrendingUp size={24} color="var(--warning-500)" />}
            label="Remaining"
            value={summary?.remainingHabits || 0}
            color="var(--warning-50)"
          />
          <StatCard
            icon={<Award size={24} color="var(--primary-600)" />}
            label="Completion"
            value={`${summary?.completionPercentage || 0}%`}
            color="var(--primary-100)"
          />
        </div>

        <div className="card">
          <div
            style={{
              display: 'flex',
              justifyContent: 'space-between',
              alignItems: 'center',
              marginBottom: 'var(--spacing-6)',
            }}
          >
            <h2>Today's Habits</h2>
            <Link to="/habits" className="btn btn-primary btn-sm">
              Manage Habits
            </Link>
          </div>

          {!todayData?.habits || todayData.habits.length === 0 ? (
            <div
              style={{
                textAlign: 'center',
                padding: 'var(--spacing-12)',
                color: 'var(--gray-500)',
              }}
            >
              <Target size={48} style={{ margin: '0 auto var(--spacing-4)' }} />
              <p style={{ marginBottom: 'var(--spacing-4)' }}>No habits yet</p>
              <Link to="/habits" className="btn btn-primary">
                Create Your First Habit
              </Link>
            </div>
          ) : (
            <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--spacing-3)' }}>
              {todayData.habits.map((habit) => (
                <div
                  key={habit.habitId}
                  style={{
                    display: 'flex',
                    alignItems: 'center',
                    gap: 'var(--spacing-4)',
                    padding: 'var(--spacing-4)',
                    backgroundColor: habit.completedToday
                      ? 'var(--success-50)'
                      : 'var(--gray-50)',
                    borderRadius: 'var(--radius-md)',
                    border: '1px solid',
                    borderColor: habit.completedToday
                      ? 'var(--success-200)'
                      : 'var(--gray-200)',
                    transition: 'all 0.2s',
                  }}
                >
                  <button
                    onClick={() => handleToggleHabit(habit.habitId, habit.completedToday)}
                    style={{
                      background: 'transparent',
                      padding: 0,
                      display: 'flex',
                      alignItems: 'center',
                    }}
                  >
                    {habit.completedToday ? (
                      <CheckCircle2 size={32} color="var(--success-600)" />
                    ) : (
                      <Circle size={32} color="var(--gray-400)" />
                    )}
                  </button>

                  <div style={{ flex: 1 }}>
                    <h4
                      style={{
                        marginBottom: 'var(--spacing-1)',
                        textDecoration: habit.completedToday ? 'line-through' : 'none',
                        color: habit.completedToday ? 'var(--gray-600)' : 'var(--gray-900)',
                      }}
                    >
                      {habit.name}
                    </h4>
                    <span className="badge badge-gray">{habit.category}</span>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </Layout>
  );
}

interface StatCardProps {
  icon: React.ReactNode;
  label: string;
  value: string | number;
  color: string;
}

function StatCard({ icon, label, value, color }: StatCardProps) {
  return (
    <div className="card">
      <div
        style={{
          display: 'flex',
          alignItems: 'center',
          gap: 'var(--spacing-4)',
        }}
      >
        <div
          style={{
            width: '56px',
            height: '56px',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            backgroundColor: color,
            borderRadius: 'var(--radius-lg)',
          }}
        >
          {icon}
        </div>
        <div>
          <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)', marginBottom: 'var(--spacing-1)' }}>
            {label}
          </p>
          <p style={{ fontSize: '1.875rem', fontWeight: '600' }}>{value}</p>
        </div>
      </div>
    </div>
  );
}
