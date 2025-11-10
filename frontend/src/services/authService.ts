import apiClient from './apiClient';
import { API_ENDPOINTS } from '../config/apiConfig';
import { User, AuthResponse, MockLoginRequest } from '../types';

export const authService = {
  getCurrentUser: async (): Promise<User> => {
    const response = await apiClient.get<User>(API_ENDPOINTS.AUTH_ME);
    return response.data;
  },

  mockLogin: async (request: MockLoginRequest): Promise<AuthResponse> => {
    const response = await apiClient.post<AuthResponse>(
      API_ENDPOINTS.AUTH_MOCK_LOGIN,
      request
    );
    return response.data;
  },
};
