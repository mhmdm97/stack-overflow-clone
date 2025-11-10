import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { MsalProvider } from '@azure/msal-react';
import { PublicClientApplication } from '@azure/msal-browser';
import { msalConfig, useMockAuth } from './config/msalConfig';
import { ThemeProvider } from './context/ThemeContext';
import { AuthProvider } from './context/AuthContext';
import Navbar from './components/Navbar';
import Home from './pages/Home';
import QuestionDetail from './pages/QuestionDetail';
import AskQuestion from './pages/AskQuestion';
import UserProfile from './pages/UserProfile';
import Login from './pages/Login';
import ProtectedRoute from './components/ProtectedRoute';

// Initialize MSAL instance (only if not using mock auth)
const msalInstance = !useMockAuth
  ? new PublicClientApplication(msalConfig)
  : null;

function AppContent() {
  return (
    <Router>
      <div className="min-h-screen flex flex-col">
        <Navbar />
        <main className="flex-1 container mx-auto px-4 py-8 max-w-7xl">
          <Routes>
            <Route path="/" element={<Home />} />
            <Route path="/questions/:id" element={<QuestionDetail />} />
            <Route
              path="/ask"
              element={
                <ProtectedRoute>
                  <AskQuestion />
                </ProtectedRoute>
              }
            />
            <Route path="/users/:id" element={<UserProfile />} />
            <Route path="/login" element={<Login />} />
          </Routes>
        </main>
      </div>
    </Router>
  );
}

function App() {
  if (useMockAuth) {
    // Mock auth mode - no MSAL provider needed
    return (
      <ThemeProvider>
        <AuthProvider>
          <AppContent />
        </AuthProvider>
      </ThemeProvider>
    );
  }

  // Azure AD mode - wrap with MSAL provider
  return (
    <MsalProvider instance={msalInstance!}>
      <ThemeProvider>
        <AuthProvider>
          <AppContent />
        </AuthProvider>
      </ThemeProvider>
    </MsalProvider>
  );
}

export default App;
