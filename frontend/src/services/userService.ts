import apiClient from './apiClient';
import { API_ENDPOINTS } from '../config/apiConfig';
import { UserProfile, QuestionSummary, AnswerSummary } from '../types';

export const userService = {
  getUser: async (id: string): Promise<UserProfile> => {
    const response = await apiClient.get<UserProfile>(
      API_ENDPOINTS.USER_PROFILE(id)
    );
    return response.data;
  },

  getUserQuestions: async (id: string): Promise<QuestionSummary[]> => {
    const response = await apiClient.get<QuestionSummary[]>(
      API_ENDPOINTS.USER_QUESTIONS(id)
    );
    return response.data;
  },

  getUserAnswers: async (id: string): Promise<AnswerSummary[]> => {
    const response = await apiClient.get<AnswerSummary[]>(
      API_ENDPOINTS.USER_ANSWERS(id)
    );
    return response.data;
  },
};
