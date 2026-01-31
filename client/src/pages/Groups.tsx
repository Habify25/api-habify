import { useEffect, useState } from 'react';
import { Layout } from '../components/Layout';
import { api } from '../lib/api';
import type { Group, LeaderboardEntry } from '../types';
import { Plus, Users, Trophy, Calendar, X, Copy } from 'lucide-react';

export function Groups() {
  const [groups, setGroups] = useState<Group[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [showCreateModal, setShowCreateModal] = useState(false);
  const [showJoinModal, setShowJoinModal] = useState(false);
  const [selectedGroup, setSelectedGroup] = useState<Group | null>(null);

  useEffect(() => {
    loadGroups();
  }, []);

  const loadGroups = async () => {
    try {
      const data = await api.getGroups();
      setGroups(data);
    } catch (error) {
      console.error('Failed to load groups:', error);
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
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            marginBottom: 'var(--spacing-8)',
          }}
        >
          <div>
            <h1>Groups</h1>
            <p style={{ color: 'var(--gray-600)', marginTop: 'var(--spacing-2)' }}>
              Compete with friends and stay motivated
            </p>
          </div>
          <div style={{ display: 'flex', gap: 'var(--spacing-3)' }}>
            <button onClick={() => setShowJoinModal(true)} className="btn btn-secondary">
              Join Group
            </button>
            <button onClick={() => setShowCreateModal(true)} className="btn btn-primary">
              <Plus size={20} />
              Create Group
            </button>
          </div>
        </div>

        {groups.length === 0 ? (
          <div className="card" style={{ textAlign: 'center', padding: 'var(--spacing-12)' }}>
            <Users size={48} style={{ margin: '0 auto var(--spacing-4)', color: 'var(--gray-400)' }} />
            <p style={{ color: 'var(--gray-600)', marginBottom: 'var(--spacing-4)' }}>
              You're not in any groups yet
            </p>
            <div style={{ display: 'flex', gap: 'var(--spacing-3)', justifyContent: 'center' }}>
              <button onClick={() => setShowJoinModal(true)} className="btn btn-secondary">
                Join Group
              </button>
              <button onClick={() => setShowCreateModal(true)} className="btn btn-primary">
                Create Group
              </button>
            </div>
          </div>
        ) : (
          <div style={{ display: 'grid', gap: 'var(--spacing-4)' }}>
            {groups.map((group) => (
              <div
                key={group.groupId}
                className="card"
                style={{ cursor: 'pointer' }}
                onClick={() => setSelectedGroup(group)}
              >
                <div
                  style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                  }}
                >
                  <div>
                    <h3 style={{ marginBottom: 'var(--spacing-2)' }}>{group.name}</h3>
                    <div style={{ display: 'flex', gap: 'var(--spacing-2)', alignItems: 'center' }}>
                      <span className="badge badge-gray">Code: {group.inviteCode}</span>
                      <span style={{ fontSize: '0.875rem', color: 'var(--gray-600)' }}>
                        Created {new Date(group.createdAt).toLocaleDateString()}
                      </span>
                    </div>
                  </div>
                  <button
                    className="btn btn-primary"
                    onClick={(e) => {
                      e.stopPropagation();
                      setSelectedGroup(group);
                    }}
                  >
                    <Trophy size={16} />
                    View Leaderboard
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}

        {showCreateModal && (
          <CreateGroupModal
            onClose={() => setShowCreateModal(false)}
            onSuccess={loadGroups}
          />
        )}

        {showJoinModal && (
          <JoinGroupModal
            onClose={() => setShowJoinModal(false)}
            onSuccess={loadGroups}
          />
        )}

        {selectedGroup && (
          <LeaderboardModal
            group={selectedGroup}
            onClose={() => setSelectedGroup(null)}
          />
        )}
      </div>
    </Layout>
  );
}

interface CreateGroupModalProps {
  onClose: () => void;
  onSuccess: () => void;
}

function CreateGroupModal({ onClose, onSuccess }: CreateGroupModalProps) {
  const [name, setName] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);

    try {
      await api.createGroup({ name });
      onSuccess();
      onClose();
    } catch (error) {
      console.error('Failed to create group:', error);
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
        style={{ width: '100%', maxWidth: '500px' }}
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
          <h2>Create Group</h2>
          <button onClick={onClose} style={{ background: 'transparent', padding: 0 }}>
            <X size={24} color="var(--gray-500)" />
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          <div style={{ marginBottom: 'var(--spacing-6)' }}>
            <label className="label" htmlFor="groupName">
              Group Name
            </label>
            <input
              id="groupName"
              type="text"
              className="input"
              value={name}
              onChange={(e) => setName(e.target.value)}
              required
              placeholder="e.g., Morning Warriors"
            />
          </div>

          <div style={{ display: 'flex', gap: 'var(--spacing-3)', justifyContent: 'flex-end' }}>
            <button type="button" onClick={onClose} className="btn btn-secondary">
              Cancel
            </button>
            <button type="submit" className="btn btn-primary" disabled={isLoading}>
              {isLoading ? 'Creating...' : 'Create'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

interface JoinGroupModalProps {
  onClose: () => void;
  onSuccess: () => void;
}

function JoinGroupModal({ onClose, onSuccess }: JoinGroupModalProps) {
  const [inviteCode, setInviteCode] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);

    try {
      await api.joinGroup(inviteCode);
      onSuccess();
      onClose();
    } catch (error) {
      console.error('Failed to join group:', error);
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
        style={{ width: '100%', maxWidth: '500px' }}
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
          <h2>Join Group</h2>
          <button onClick={onClose} style={{ background: 'transparent', padding: 0 }}>
            <X size={24} color="var(--gray-500)" />
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          <div style={{ marginBottom: 'var(--spacing-6)' }}>
            <label className="label" htmlFor="inviteCode">
              Invite Code
            </label>
            <input
              id="inviteCode"
              type="text"
              className="input"
              value={inviteCode}
              onChange={(e) => setInviteCode(e.target.value.toUpperCase())}
              required
              placeholder="Enter invite code"
            />
          </div>

          <div style={{ display: 'flex', gap: 'var(--spacing-3)', justifyContent: 'flex-end' }}>
            <button type="button" onClick={onClose} className="btn btn-secondary">
              Cancel
            </button>
            <button type="submit" className="btn btn-primary" disabled={isLoading}>
              {isLoading ? 'Joining...' : 'Join'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

interface LeaderboardModalProps {
  group: Group;
  onClose: () => void;
}

function LeaderboardModal({ group, onClose }: LeaderboardModalProps) {
  const [period, setPeriod] = useState<'weekly' | 'monthly'>('weekly');
  const [leaderboard, setLeaderboard] = useState<LeaderboardEntry[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    loadLeaderboard();
  }, [period]);

  const loadLeaderboard = async () => {
    setIsLoading(true);
    try {
      const data =
        period === 'weekly'
          ? await api.getWeeklyLeaderboard(group.groupId)
          : await api.getMonthlyLeaderboard(group.groupId);
      setLeaderboard(data);
    } catch (error) {
      console.error('Failed to load leaderboard:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const copyInviteCode = () => {
    navigator.clipboard.writeText(group.inviteCode);
    alert('Invite code copied to clipboard!');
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
        style={{ width: '100%', maxWidth: '600px', maxHeight: '80vh', overflowY: 'auto' }}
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
          <div>
            <h2>{group.name}</h2>
            <div style={{ display: 'flex', gap: 'var(--spacing-2)', marginTop: 'var(--spacing-2)' }}>
              <button
                onClick={copyInviteCode}
                className="btn btn-secondary btn-sm"
                style={{ fontSize: '0.875rem' }}
              >
                <Copy size={14} />
                Code: {group.inviteCode}
              </button>
            </div>
          </div>
          <button onClick={onClose} style={{ background: 'transparent', padding: 0 }}>
            <X size={24} color="var(--gray-500)" />
          </button>
        </div>

        <div
          style={{
            display: 'flex',
            gap: 'var(--spacing-2)',
            marginBottom: 'var(--spacing-6)',
            borderBottom: '1px solid var(--gray-200)',
          }}
        >
          <button
            onClick={() => setPeriod('weekly')}
            style={{
              padding: 'var(--spacing-3) var(--spacing-4)',
              background: 'transparent',
              borderBottom: period === 'weekly' ? '2px solid var(--primary-600)' : 'none',
              color: period === 'weekly' ? 'var(--primary-600)' : 'var(--gray-600)',
              fontWeight: period === 'weekly' ? '600' : '400',
            }}
          >
            <Calendar size={16} style={{ display: 'inline', marginRight: 'var(--spacing-2)' }} />
            Weekly
          </button>
          <button
            onClick={() => setPeriod('monthly')}
            style={{
              padding: 'var(--spacing-3) var(--spacing-4)',
              background: 'transparent',
              borderBottom: period === 'monthly' ? '2px solid var(--primary-600)' : 'none',
              color: period === 'monthly' ? 'var(--primary-600)' : 'var(--gray-600)',
              fontWeight: period === 'monthly' ? '600' : '400',
            }}
          >
            <Calendar size={16} style={{ display: 'inline', marginRight: 'var(--spacing-2)' }} />
            Monthly
          </button>
        </div>

        {isLoading ? (
          <div style={{ textAlign: 'center', padding: 'var(--spacing-8)' }}>
            <p style={{ color: 'var(--gray-500)' }}>Loading...</p>
          </div>
        ) : leaderboard.length === 0 ? (
          <div style={{ textAlign: 'center', padding: 'var(--spacing-8)' }}>
            <p style={{ color: 'var(--gray-600)' }}>No data available yet</p>
          </div>
        ) : (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--spacing-3)' }}>
            {leaderboard.map((entry, index) => (
              <div
                key={entry.userId}
                style={{
                  display: 'flex',
                  alignItems: 'center',
                  gap: 'var(--spacing-4)',
                  padding: 'var(--spacing-4)',
                  backgroundColor:
                    index === 0
                      ? 'var(--warning-50)'
                      : index === 1
                      ? 'var(--gray-100)'
                      : index === 2
                      ? 'var(--primary-50)'
                      : 'var(--gray-50)',
                  borderRadius: 'var(--radius-md)',
                }}
              >
                <div
                  style={{
                    width: '32px',
                    height: '32px',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    fontWeight: '600',
                    fontSize: '1.25rem',
                  }}
                >
                  {index === 0 ? (
                    <Trophy size={24} color="var(--warning-500)" />
                  ) : (
                    `#${index + 1}`
                  )}
                </div>
                <div style={{ flex: 1 }}>
                  <p style={{ fontWeight: '500' }}>{entry.userId.substring(0, 8)}...</p>
                </div>
                <div style={{ textAlign: 'right' }}>
                  <p style={{ fontWeight: '600', fontSize: '1.25rem' }}>
                    {entry.checkinCount}
                  </p>
                  <p style={{ fontSize: '0.75rem', color: 'var(--gray-600)' }}>check-ins</p>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
