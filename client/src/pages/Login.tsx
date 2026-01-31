import { useState, FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { Target } from 'lucide-react';

export function Login() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      await login({ email, password });
      navigate('/');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Login failed');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div
      style={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: 'var(--spacing-4)',
      }}
    >
      <div style={{ width: '100%', maxWidth: '400px' }}>
        <div style={{ textAlign: 'center', marginBottom: 'var(--spacing-8)' }}>
          <div
            style={{
              display: 'inline-flex',
              alignItems: 'center',
              justifyContent: 'center',
              width: '64px',
              height: '64px',
              backgroundColor: 'var(--primary-100)',
              borderRadius: 'var(--radius-xl)',
              marginBottom: 'var(--spacing-4)',
            }}
          >
            <Target size={32} color="var(--primary-600)" />
          </div>
          <h1 style={{ marginBottom: 'var(--spacing-2)' }}>Welcome to Habify</h1>
          <p style={{ color: 'var(--gray-600)' }}>Sign in to track your habits</p>
        </div>

        <div className="card">
          <form onSubmit={handleSubmit}>
            {error && (
              <div
                style={{
                  padding: 'var(--spacing-3)',
                  backgroundColor: 'var(--error-50)',
                  color: 'var(--error-600)',
                  borderRadius: 'var(--radius-md)',
                  marginBottom: 'var(--spacing-4)',
                  fontSize: '0.875rem',
                }}
              >
                {error}
              </div>
            )}

            <div style={{ marginBottom: 'var(--spacing-4)' }}>
              <label className="label" htmlFor="email">
                Email
              </label>
              <input
                id="email"
                type="email"
                className="input"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                required
                placeholder="you@example.com"
              />
            </div>

            <div style={{ marginBottom: 'var(--spacing-6)' }}>
              <label className="label" htmlFor="password">
                Password
              </label>
              <input
                id="password"
                type="password"
                className="input"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
                placeholder="••••••••"
              />
            </div>

            <button
              type="submit"
              className="btn btn-primary btn-lg"
              disabled={isLoading}
              style={{ width: '100%' }}
            >
              {isLoading ? 'Signing in...' : 'Sign in'}
            </button>
          </form>

          <div
            style={{
              marginTop: 'var(--spacing-6)',
              textAlign: 'center',
              fontSize: '0.875rem',
            }}
          >
            <span style={{ color: 'var(--gray-600)' }}>Don't have an account? </span>
            <Link to="/register">Sign up</Link>
          </div>
        </div>
      </div>
    </div>
  );
}
