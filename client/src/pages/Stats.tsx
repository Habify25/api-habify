import { useEffect, useState } from 'react';
import { Layout } from '../components/Layout';
import { api } from '../lib/api';
import type { UserStats } from '../types';
import { TrendingUp, Award, Calendar, Star } from 'lucide-react';

export function Stats() {
  const [stats, setStats] = useState<UserStats | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      const data = await api.getUserStats();
      setStats(data);
    } catch (error) {
      console.error('Failed to load stats:', error);
    } finally {
      setIsLoading(false);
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
          <h1>Statistics</h1>
          <p style={{ color: 'var(--gray-600)', marginTop: 'var(--spacing-2)' }}>
            Track your progress and achievements
          </p>
        </div>

        <div
          style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(auto-fit, minmax(280px, 1fr))',
            gap: 'var(--spacing-6)',
            marginBottom: 'var(--spacing-8)',
          }}
        >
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
                  width: '64px',
                  height: '64px',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  backgroundColor: 'var(--primary-100)',
                  borderRadius: 'var(--radius-lg)',
                }}
              >
                <Calendar size={32} color="var(--primary-600)" />
              </div>
              <div>
                <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)', marginBottom: 'var(--spacing-1)' }}>
                  Weekly Points
                </p>
                <p style={{ fontSize: '2rem', fontWeight: '600' }}>{stats?.weeklyPoints || 0}</p>
              </div>
            </div>
          </div>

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
                  width: '64px',
                  height: '64px',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  backgroundColor: 'var(--success-50)',
                  borderRadius: 'var(--radius-lg)',
                }}
              >
                <TrendingUp size={32} color="var(--success-600)" />
              </div>
              <div>
                <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)', marginBottom: 'var(--spacing-1)' }}>
                  Monthly Points
                </p>
                <p style={{ fontSize: '2rem', fontWeight: '600' }}>{stats?.monthlyPoints || 0}</p>
              </div>
            </div>
          </div>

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
                  width: '64px',
                  height: '64px',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  backgroundColor: 'var(--warning-50)',
                  borderRadius: 'var(--radius-lg)',
                }}
              >
                <Star size={32} color="var(--warning-500)" />
              </div>
              <div>
                <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)', marginBottom: 'var(--spacing-1)' }}>
                  Total Points
                </p>
                <p style={{ fontSize: '2rem', fontWeight: '600' }}>{stats?.totalPoints || 0}</p>
              </div>
            </div>
          </div>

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
                  width: '64px',
                  height: '64px',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  backgroundColor: 'var(--primary-100)',
                  borderRadius: 'var(--radius-lg)',
                }}
              >
                <Award size={32} color="var(--primary-600)" />
              </div>
              <div>
                <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)', marginBottom: 'var(--spacing-1)' }}>
                  Level
                </p>
                <p style={{ fontSize: '2rem', fontWeight: '600' }}>{stats?.level || 0}</p>
              </div>
            </div>
          </div>
        </div>

        <div className="card">
          <h2 style={{ marginBottom: 'var(--spacing-4)' }}>About Your Stats</h2>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--spacing-4)' }}>
            <div>
              <h4 style={{ marginBottom: 'var(--spacing-2)', color: 'var(--primary-700)' }}>
                Points System
              </h4>
              <p style={{ color: 'var(--gray-600)', lineHeight: 1.6 }}>
                Earn 1 point for each completed habit check-in. Track your weekly, monthly, and total points to see your progress over time.
              </p>
            </div>
            <div>
              <h4 style={{ marginBottom: 'var(--spacing-2)', color: 'var(--success-600)' }}>
                Levels
              </h4>
              <p style={{ color: 'var(--gray-600)', lineHeight: 1.6 }}>
                Level up every 100 points! The more consistent you are with your habits, the higher your level.
              </p>
            </div>
            <div>
              <h4 style={{ marginBottom: 'var(--spacing-2)', color: 'var(--warning-500)' }}>
                Keep Going!
              </h4>
              <p style={{ color: 'var(--gray-600)', lineHeight: 1.6 }}>
                Consistency is key. Complete your habits daily to maximize your points and reach new levels.
              </p>
            </div>
          </div>
        </div>
      </div>
    </Layout>
  );
}
