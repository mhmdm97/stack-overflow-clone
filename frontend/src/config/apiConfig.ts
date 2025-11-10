export const API_BASE_URL = import.meta.env.VITE_API_URL || 'https://localhost:5001/api';

export const API_ENDPOINTS = {
  // Auth
  AUTH_ME: '/auth/me',
  AUTH_MOCK_LOGIN: '/auth/mock-login',

  // Questions
  QUESTIONS: '/questions',
  QUESTION_DETAIL: (id: string) => `/questions/${id}`,
  QUESTION_VOTE: (id: string) => `/questions/${id}/vote`,
  QUESTIONS_SEARCH: '/questions/search',

  // Answers
  ANSWERS: (questionId: string) => `/questions/${questionId}/answers`,
  ANSWER_VOTE: (id: string) => `/answervotes/${id}/vote`,
  ANSWER_ACCEPT: (id: string) => `/answervotes/${id}/accept`,

  // Users
  USER_PROFILE: (id: string) => `/users/${id}`,
  USER_QUESTIONS: (id: string) => `/users/${id}/questions`,
  USER_ANSWERS: (id: string) => `/users/${id}/answers`,

  // Tags
  TAGS: '/tags',
  TAGS_SEARCH: '/tags/search',
};
