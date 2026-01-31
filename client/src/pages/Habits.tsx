import { useEffect, useState } from 'react';
import { Layout } from '../components/Layout';
import { api } from '../lib/api';
import type { Habit, HabitCreate, HabitStats } from '../types';
import { Plus, Edit2, Trash2, Pause, Play, TrendingUp, X } from 'lucide-react';

export function Habits() {
  const [habits, setHabits] = useState<Habit[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingHabit, setEditingHabit] = useState<Habit | null>(null);
  const [selectedHabitStats, setSelectedHabitStats] = useState<{ habitId: number; stats: HabitStats } | null>(null);

  useEffect(() => {
    loadHabits();
  }, []);

  const loadHabits = async () => {
    try {
      const data = await api.getHabits();
      setHabits(data);
    } catch (error) {
      console.error('Failed to load habits:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Are you sure you want to delete this habit?')) return;

    try {
      await api.deleteHabit(id);
      await loadHabits();
    } catch (error) {
      console.error('Failed to delete habit:', error);
    }
  };

  const handleToggleActive = async (habit: Habit) => {
    try {
      if (habit.isActive) {
        await api.pauseHabit(habit.habitId);
      } else {
        await api.resumeHabit(habit.habitId);
      }
      await loadHabits();
    } catch (error) {
      console.error('Failed to toggle habit:', error);
    }
  };

  const handleShowStats = async (habitId: number) => {
    try {
      const stats = await api.getHabitStats(habitId);
      setSelectedHabitStats({ habitId, stats });
    } catch (error) {
      console.error('Failed to load stats:', error);
    }
  };

  const openCreateModal = () => {
    setEditingHabit(null);
    setShowModal(true);
  };

  const openEditModal = (habit: Habit) => {
    setEditingHabit(habit);
    setShowModal(true);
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
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            marginBottom: 'var(--spacing-8)',
          }}
        >
          <div>
            <h1>My Habits</h1>
            <p style={{ color: 'var(--gray-600)', marginTop: 'var(--spacing-2)' }}>
              Manage your daily habits
            </p>
          </div>
          <button onClick={openCreateModal} className="btn btn-primary">
            <Plus size={20} />
            Add Habit
          </button>
        </div>

        {habits.length === 0 ? (
          <div className="card" style={{ textAlign: 'center', padding: 'var(--spacing-12)' }}>
            <p style={{ color: 'var(--gray-600)', marginBottom: 'var(--spacing-4)' }}>
              You haven't created any habits yet
            </p>
            <button onClick={openCreateModal} className="btn btn-primary">
              Create Your First Habit
            </button>
          </div>
        ) : (
          <div style={{ display: 'grid', gap: 'var(--spacing-4)' }}>
            {habits.map((habit) => (
              <div
                key={habit.habitId}
                className="card"
                style={{
                  opacity: habit.isActive ? 1 : 0.6,
                }}
              >
                <div
                  style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'flex-start',
                    gap: 'var(--spacing-4)',
                  }}
                >
                  <div style={{ flex: 1 }}>
                    <div
                      style={{
                        display: 'flex',
                        alignItems: 'center',
                        gap: 'var(--spacing-3)',
                        marginBottom: 'var(--spacing-2)',
                      }}
                    >
                      <h3>{habit.name}</h3>
                      {!habit.isActive && (
                        <span className="badge badge-gray">Paused</span>
                      )}
                    </div>
                    <div
                      style={{
                        display: 'flex',
                        gap: 'var(--spacing-2)',
                        marginBottom: 'var(--spacing-3)',
                      }}
                    >
                      <span className="badge badge-primary">{habit.category}</span>
                      <span className="badge badge-gray">{habit.frequencyType}</span>
                      {habit.targetValue && (
                        <span className="badge badge-gray">Target: {habit.targetValue}</span>
                      )}
                    </div>
                    <button
                      onClick={() => handleShowStats(habit.habitId)}
                      className="btn btn-secondary btn-sm"
                    >
                      <TrendingUp size={16} />
                      View Stats
                    </button>
                  </div>

                  <div style={{ display: 'flex', gap: 'var(--spacing-2)' }}>
                    <button
                      onClick={() => handleToggleActive(habit)}
                      className="btn btn-secondary btn-sm"
                      title={habit.isActive ? 'Pause habit' : 'Resume habit'}
                    >
                      {habit.isActive ? <Pause size={16} /> : <Play size={16} />}
                    </button>
                    <button
                      onClick={() => openEditModal(habit)}
                      className="btn btn-secondary btn-sm"
                    >
                      <Edit2 size={16} />
                    </button>
                    <button
                      onClick={() => handleDelete(habit.habitId)}
                      className="btn btn-danger btn-sm"
                    >
                      <Trash2 size={16} />
                    </button>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}

        {showModal && (
          <HabitModal
            habit={editingHabit}
            onClose={() => setShowModal(false)}
            onSave={loadHabits}
          />
        )}

        {selectedHabitStats && (
          <StatsModal
            habitId={selectedHabitStats.habitId}
            stats={selectedHabitStats.stats}
            onClose={() => setSelectedHabitStats(null)}
          />
        )}
      </div>
    </Layout>
  );
}

interface HabitModalProps {
  habit: Habit | null;
  onClose: () => void;
  onSave: () => void;
}

function HabitModal({ habit, onClose, onSave }: HabitModalProps) {
  const [formData, setFormData] = useState<HabitCreate>({
    name: habit?.name || '',
    category: habit?.category || 'General',
    frequencyType: habit?.frequencyType || 'Daily',
    targetValue: habit?.targetValue,
  });
  const [isLoading, setIsLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);

    try {
      if (habit) {
        await api.updateHabit(habit.habitId, formData);
      } else {
        await api.createHabit(formData);
      }
      onSave();
      onClose();
    } catch (error) {
      console.error('Failed to save habit:', error);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div
      style={{
        position: 'fixed',
        top: 0,
        left: 0,
        right: 0,
        bottom: 0,
        backgroundColor: 'rgba(0, 0, 0, 0.5)',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: 'var(--spacing-4)',
        zIndex: 1000,
      }}
      onClick={onClose}
    >
      <div
        className="card"
        style={{
          width: '100%',
          maxWidth: '500px',
        }}
        onClick={(e) => e.stopPropagation()}
      >
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            marginBottom: 'var(--spacing-6)',
          }}
        >
          <h2>{habit ? 'Edit Habit' : 'Create Habit'}</h2>
          <button onClick={onClose} style={{ background: 'transparent', padding: 0 }}>
            <X size={24} color="var(--gray-500)" />
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          <div style={{ marginBottom: 'var(--spacing-4)' }}>
            <label className="label" htmlFor="name">
              Habit Name
            </label>
            <input
              id="name"
              type="text"
              className="input"
              value={formData.name}
              onChange={(e) => setFormData({ ...formData, name: e.target.value })}
              required
              placeholder="e.g., Morning Meditation"
            />
          </div>

          <div style={{ marginBottom: 'var(--spacing-4)' }}>
            <label className="label" htmlFor="category">
              Category
            </label>
            <input
              id="category"
              type="text"
              className="input"
              value={formData.category}
              onChange={(e) => setFormData({ ...formData, category: e.target.value })}
              placeholder="e.g., Health, Productivity"
            />
          </div>

          <div style={{ marginBottom: 'var(--spacing-4)' }}>
            <label className="label" htmlFor="frequencyType">
              Frequency
            </label>
            <input
              id="frequencyType"
              type="text"
              className="input"
              value={formData.frequencyType}
              onChange={(e) => setFormData({ ...formData, frequencyType: e.target.value })}
              placeholder="e.g., Daily, Weekly"
            />
          </div>

          <div style={{ marginBottom: 'var(--spacing-6)' }}>
            <label className="label" htmlFor="targetValue">
              Target Value (optional)
            </label>
            <input
              id="targetValue"
              type="number"
              className="input"
              value={formData.targetValue || ''}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  targetValue: e.target.value ? parseInt(e.target.value) : undefined,
                })
              }
              placeholder="e.g., 30 minutes, 8 glasses"
            />
          </div>

          <div style={{ display: 'flex', gap: 'var(--spacing-3)', justifyContent: 'flex-end' }}>
            <button type="button" onClick={onClose} className="btn btn-secondary">
              Cancel
            </button>
            <button type="submit" className="btn btn-primary" disabled={isLoading}>
              {isLoading ? 'Saving...' : habit ? 'Update' : 'Create'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

interface StatsModalProps {
  habitId: number;
  stats: HabitStats;
  onClose: () => void;
}

function StatsModal({ stats, onClose }: StatsModalProps) {
  return (
    <div
      style={{
        position: 'fixed',
        top: 0,
        left: 0,
        right: 0,
        bottom: 0,
        backgroundColor: 'rgba(0, 0, 0, 0.5)',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: 'var(--spacing-4)',
        zIndex: 1000,
      }}
      onClick={onClose}
    >
      <div
        className="card"
        style={{
          width: '100%',
          maxWidth: '500px',
        }}
        onClick={(e) => e.stopPropagation()}
      >
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            marginBottom: 'var(--spacing-6)',
          }}
        >
          <h2>Habit Statistics</h2>
          <button onClick={onClose} style={{ background: 'transparent', padding: 0 }}>
            <X size={24} color="var(--gray-500)" />
          </button>
        </div>

        <div style={{ display: 'grid', gap: 'var(--spacing-4)' }}>
          <div
            style={{
              padding: 'var(--spacing-4)',
              backgroundColor: 'var(--primary-50)',
              borderRadius: 'var(--radius-md)',
            }}
          >
            <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)' }}>Current Streak</p>
            <p style={{ fontSize: '2rem', fontWeight: '600', color: 'var(--primary-700)' }}>
              {stats.currentStreak} days
            </p>
          </div>

          <div
            style={{
              padding: 'var(--spacing-4)',
              backgroundColor: 'var(--success-50)',
              borderRadius: 'var(--radius-md)',
            }}
          >
            <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)' }}>Longest Streak</p>
            <p style={{ fontSize: '2rem', fontWeight: '600', color: 'var(--success-700)' }}>
              {stats.longestStreak} days
            </p>
          </div>

          <div
            style={{
              padding: 'var(--spacing-4)',
              backgroundColor: 'var(--gray-100)',
              borderRadius: 'var(--radius-md)',
            }}
          >
            <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)' }}>Total Completed</p>
            <p style={{ fontSize: '2rem', fontWeight: '600' }}>
              {stats.totalCompleted} times
            </p>
          </div>

          <div
            style={{
              padding: 'var(--spacing-4)',
              backgroundColor: 'var(--gray-100)',
              borderRadius: 'var(--radius-md)',
            }}
          >
            <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)' }}>
              Completed This Month
            </p>
            <p style={{ fontSize: '2rem', fontWeight: '600' }}>
              {stats.completedThisMonth} times
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}
