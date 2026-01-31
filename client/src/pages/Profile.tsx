import { Layout } from '../components/Layout';
import { useAuth } from '../contexts/AuthContext';
import { User, Mail, Shield } from 'lucide-react';

export function Profile() {
  const { logout } = useAuth();

  return (
    <Layout>
      <div style={{ maxWidth: '800px', margin: '0 auto' }}>
        <div style={{ marginBottom: 'var(--spacing-8)' }}>
          <h1>Profile</h1>
          <p style={{ color: 'var(--gray-600)', marginTop: 'var(--spacing-2)' }}>
            Manage your account settings
          </p>
        </div>

        <div className="card" style={{ marginBottom: 'var(--spacing-6)' }}>
          <div
            style={{
              display: 'flex',
              alignItems: 'center',
              gap: 'var(--spacing-4)',
              paddingBottom: 'var(--spacing-6)',
              borderBottom: '1px solid var(--gray-200)',
            }}
          >
            <div
              style={{
                width: '80px',
                height: '80px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                backgroundColor: 'var(--primary-100)',
                borderRadius: '50%',
              }}
            >
              <User size={40} color="var(--primary-600)" />
            </div>
            <div>
              <h2 style={{ marginBottom: 'var(--spacing-1)' }}>Your Account</h2>
              <p style={{ color: 'var(--gray-600)' }}>
                Manage your personal information
              </p>
            </div>
          </div>

          <div style={{ paddingTop: 'var(--spacing-6)', display: 'flex', flexDirection: 'column', gap: 'var(--spacing-4)' }}>
            <div
              style={{
                display: 'flex',
                alignItems: 'center',
                gap: 'var(--spacing-3)',
                padding: 'var(--spacing-4)',
                backgroundColor: 'var(--gray-50)',
                borderRadius: 'var(--radius-md)',
              }}
            >
              <Mail size={20} color="var(--gray-600)" />
              <div>
                <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)' }}>Email</p>
                <p style={{ fontWeight: '500' }}>Connected via JWT authentication</p>
              </div>
            </div>

            <div
              style={{
                display: 'flex',
                alignItems: 'center',
                gap: 'var(--spacing-3)',
                padding: 'var(--spacing-4)',
                backgroundColor: 'var(--gray-50)',
                borderRadius: 'var(--radius-md)',
              }}
            >
              <Shield size={20} color="var(--gray-600)" />
              <div>
                <p style={{ fontSize: '0.875rem', color: 'var(--gray-600)' }}>Account Type</p>
                <p style={{ fontWeight: '500' }}>Standard User</p>
              </div>
            </div>
          </div>
        </div>

        <div className="card">
          <h3 style={{ marginBottom: 'var(--spacing-4)' }}>Account Actions</h3>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--spacing-3)' }}>
            <button
              onClick={logout}
              className="btn btn-danger"
              style={{ width: '100%', justifyContent: 'center' }}
            >
              Sign Out
            </button>
          </div>
        </div>

        <div
          style={{
            marginTop: 'var(--spacing-8)',
            padding: 'var(--spacing-6)',
            backgroundColor: 'var(--primary-50)',
            borderRadius: 'var(--radius-lg)',
            border: '1px solid var(--primary-200)',
          }}
        >
          <h4 style={{ marginBottom: 'var(--spacing-2)', color: 'var(--primary-700)' }}>
            About Habify
          </h4>
          <p style={{ color: 'var(--gray-700)', lineHeight: 1.6 }}>
            Habify helps you build and maintain positive habits through daily tracking, social accountability, and gamification.
            Stay consistent, compete with friends, and watch your progress grow.
          </p>
        </div>
      </div>
    </Layout>
  );
}
