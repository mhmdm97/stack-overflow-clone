import { Configuration, PopupRequest } from '@azure/msal-browser';

// MSAL configuration for Azure AD authentication
export const msalConfig: Configuration = {
  auth: {
    clientId: import.meta.env.VITE_AZURE_CLIENT_ID || '',
    authority: `https://login.microsoftonline.com/${import.meta.env.VITE_AZURE_TENANT_ID || 'common'}`,
    redirectUri: import.meta.env.VITE_AZURE_REDIRECT_URI || window.location.origin,
  },
  cache: {
    cacheLocation: 'localStorage',
    storeAuthStateInCookie: false,
  },
};

// Scopes for API access
export const loginRequest: PopupRequest = {
  scopes: ['User.Read'],
};

// Check if mock auth is enabled
export const useMockAuth = import.meta.env.VITE_USE_MOCK_AUTH === 'true';
