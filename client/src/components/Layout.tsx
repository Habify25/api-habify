import { ReactNode } from 'react';
import { Link, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { Home, Target, Users, User, LogOut, BarChart3 } from 'lucide-react';

interface LayoutProps {
  children: ReactNode;
}

export function Layout({ children }: LayoutProps) {
  const { logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const isActive = (path: string) => location.pathname === path;

  return (
    <div style={{ display: 'flex', minHeight: '100vh' }}>
      <nav
        style={{
          width: '250px',
          backgroundColor: 'white',
          borderRight: '1px solid var(--gray-200)',
          padding: 'var(--spacing-6)',
          display: 'flex',
          flexDirection: 'column',
        }}
      >
        <div style={{ marginBottom: 'var(--spacing-8)' }}>
          <h2 style={{ color: 'var(--primary-600)', marginBottom: 'var(--spacing-2)' }}>
            Habify
          </h2>
          <p style={{ fontSize: '0.875rem', color: 'var(--gray-500)' }}>
            Track Your Habits
          </p>
        </div>

        <div style={{ flex: 1, display: 'flex', flexDirection: 'column', gap: 'var(--spacing-2)' }}>
          <NavLink to="/" icon={<Home size={20} />} active={isActive('/')}>
            Dashboard
          </NavLink>
          <NavLink to="/habits" icon={<Target size={20} />} active={isActive('/habits')}>
            My Habits
          </NavLink>
          <NavLink to="/groups" icon={<Users size={20} />} active={isActive('/groups')}>
            Groups
          </NavLink>
          <NavLink to="/stats" icon={<BarChart3 size={20} />} active={isActive('/stats')}>
            Statistics
          </NavLink>
          <NavLink to="/profile" icon={<User size={20} />} active={isActive('/profile')}>
            Profile
          </NavLink>
        </div>

        <button
          onClick={handleLogout}
          style={{
            display: 'flex',
            alignItems: 'center',
            gap: 'var(--spacing-2)',
            padding: 'var(--spacing-3) var(--spacing-4)',
            backgroundColor: 'transparent',
            color: 'var(--error-600)',
            borderRadius: 'var(--radius-md)',
            fontWeight: '500',
            width: '100%',
            justifyContent: 'flex-start',
          }}
        >
          <LogOut size={20} />
          Logout
        </button>
      </nav>

      <main style={{ flex: 1, padding: 'var(--spacing-8)', overflowY: 'auto' }}>
        {children}
      </main>
    </div>
  );
}

interface NavLinkProps {
  to: string;
  icon: ReactNode;
  children: ReactNode;
  active: boolean;
}

function NavLink({ to, icon, children, active }: NavLinkProps) {
  return (
    <Link
      to={to}
      style={{
        display: 'flex',
        alignItems: 'center',
        gap: 'var(--spacing-3)',
        padding: 'var(--spacing-3) var(--spacing-4)',
        borderRadius: 'var(--radius-md)',
        fontWeight: '500',
        backgroundColor: active ? 'var(--primary-50)' : 'transparent',
        color: active ? 'var(--primary-700)' : 'var(--gray-700)',
        transition: 'all 0.2s',
      }}
    >
      {icon}
      {children}
    </Link>
  );
}
