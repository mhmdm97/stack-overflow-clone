import apiClient from './apiClient';
import { API_ENDPOINTS } from '../config/apiConfig';
import {
  QuestionListResponse,
  QuestionDetail,
  QuestionSummary,
  CreateQuestionDto,
  VoteDto,
  VoteResultDto,
} from '../types';

export const questionService = {
  getQuestions: async (params: {
    page?: number;
    pageSize?: number;
    sortBy?: string;
    searchTerm?: string;
    tags?: string;
  }): Promise<QuestionListResponse> => {
    const response = await apiClient.get<QuestionListResponse>(
      API_ENDPOINTS.QUESTIONS,
      { params }
    );
    return response.data;
  },

  getQuestion: async (id: string): Promise<QuestionDetail> => {
    const response = await apiClient.get<QuestionDetail>(
      API_ENDPOINTS.QUESTION_DETAIL(id)
    );
    return response.data;
  },

  createQuestion: async (data: CreateQuestionDto): Promise<QuestionDetail> => {
    const response = await apiClient.post<QuestionDetail>(
      API_ENDPOINTS.QUESTIONS,
      data
    );
    return response.data;
  },

  voteQuestion: async (id: string, voteType: number): Promise<VoteResultDto> => {
    const response = await apiClient.put<VoteResultDto>(
      API_ENDPOINTS.QUESTION_VOTE(id),
      { voteType }
    );
    return response.data;
  },

  searchQuestions: async (q?: string, tags?: string): Promise<QuestionSummary[]> => {
    const response = await apiClient.get<QuestionSummary[]>(
      API_ENDPOINTS.QUESTIONS_SEARCH,
      { params: { q, tags } }
    );
    return response.data;
  },
};
