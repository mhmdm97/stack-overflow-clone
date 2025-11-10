import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useMockAuth } from '../config/msalConfig';

const Login = () => {
  const [email, setEmail] = useState('');
  const [displayName, setDisplayName] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      if (useMockAuth) {
        await login(email, displayName || undefined);
      } else {
        await login();
      }
      navigate('/');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Login failed');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="max-w-md mx-auto">
      <div className="card p-8">
        <h1 className="text-3xl font-bold mb-6 text-center">
          {useMockAuth ? 'Mock Login' : 'Sign In'}
        </h1>

        {useMockAuth ? (
          <>
            <p className="text-gray-600 dark:text-gray-400 mb-6 text-center text-sm">
              Development mode: Enter any email to create a test account
            </p>

            <form onSubmit={handleSubmit} className="space-y-4">
              <div>
                <label htmlFor="email" className="block text-sm font-medium mb-2">
                  Email Address
                </label>
                <input
                  id="email"
                  type="email"
                  required
                  className="input"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder="test@example.com"
                  aria-required="true"
                />
              </div>

              <div>
                <label htmlFor="displayName" className="block text-sm font-medium mb-2">
                  Display Name (Optional)
                </label>
                <input
                  id="displayName"
                  type="text"
                  className="input"
                  value={displayName}
                  onChange={(e) => setDisplayName(e.target.value)}
                  placeholder="Your Name"
                />
              </div>

              {error && (
                <div
                  className="p-3 bg-red-100 dark:bg-red-900 text-red-800 dark:text-red-200 rounded-lg text-sm"
                  role="alert"
                >
                  {error}
                </div>
              )}

              <button
                type="submit"
                disabled={isLoading}
                className="btn-primary w-full disabled:opacity-50 disabled:cursor-not-allowed"
                aria-busy={isLoading}
              >
                {isLoading ? 'Logging in...' : 'Login'}
              </button>
            </form>
          </>
        ) : (
          <>
            <p className="text-gray-600 dark:text-gray-400 mb-6 text-center">
              Sign in with your Microsoft account to continue
            </p>

            {error && (
              <div
                className="p-3 bg-red-100 dark:bg-red-900 text-red-800 dark:text-red-200 rounded-lg text-sm mb-4"
                role="alert"
              >
                {error}
              </div>
            )}

            <button
              onClick={handleSubmit}
              disabled={isLoading}
              className="btn-primary w-full disabled:opacity-50 disabled:cursor-not-allowed"
              aria-busy={isLoading}
            >
              {isLoading ? 'Signing in...' : 'Sign in with Microsoft'}
            </button>
          </>
        )}
      </div>
    </div>
  );
};

export default Login;
