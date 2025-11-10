import { createContext, useContext, useEffect, useState, ReactNode } from 'react';
import { useMsal } from '@azure/msal-react';
import { User, AuthResponse, MockLoginRequest } from '../types';
import { authService } from '../services/authService';
import { useMockAuth } from '../config/msalConfig';

interface AuthContextType {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (email?: string, displayName?: string) => Promise<void>;
  logout: () => void;
  getAccessToken: () => Promise<string | null>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const { instance, accounts } = useMsal();
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    initializeAuth();
  }, [accounts]);

  const initializeAuth = async () => {
    try {
      setIsLoading(true);

      if (useMockAuth) {
        // Mock auth mode: check for stored token
        const token = localStorage.getItem('auth_token');
        if (token) {
          const userData = await authService.getCurrentUser();
          setUser(userData);
        }
      } else {
        // Azure AD mode: check MSAL accounts
        if (accounts.length > 0) {
          const userData = await authService.getCurrentUser();
          setUser(userData);
        }
      }
    } catch (error) {
      console.error('Auth initialization error:', error);
      if (useMockAuth) {
        localStorage.removeItem('auth_token');
      }
    } finally {
      setIsLoading(false);
    }
  };

  const login = async (email?: string, displayName?: string) => {
    try {
      setIsLoading(true);

      if (useMockAuth) {
        // Mock login
        if (!email) {
          throw new Error('Email is required for mock login');
        }

        const request: MockLoginRequest = {
          email,
          displayName,
        };

        const response: AuthResponse = await authService.mockLogin(request);
        localStorage.setItem('auth_token', response.token);
        setUser(response.user);
      } else {
        // Azure AD login
        await instance.loginPopup();
        const userData = await authService.getCurrentUser();
        setUser(userData);
      }
    } catch (error) {
      console.error('Login error:', error);
      throw error;
    } finally {
      setIsLoading(false);
    }
  };

  const logout = () => {
    if (useMockAuth) {
      localStorage.removeItem('auth_token');
    } else {
      instance.logoutPopup();
    }
    setUser(null);
  };

  const getAccessToken = async (): Promise<string | null> => {
    if (useMockAuth) {
      return localStorage.getItem('auth_token');
    } else {
      if (accounts.length === 0) return null;

      try {
        const response = await instance.acquireTokenSilent({
          scopes: ['User.Read'],
          account: accounts[0],
        });
        return response.accessToken;
      } catch (error) {
        console.error('Token acquisition error:', error);
        return null;
      }
    }
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: !!user,
        isLoading,
        login,
        logout,
        getAccessToken,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within AuthProvider');
  }
  return context;
};
