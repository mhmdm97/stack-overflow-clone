import apiClient from './apiClient';
import { API_ENDPOINTS } from '../config/apiConfig';
import { Answer, CreateAnswerDto, VoteResultDto } from '../types';

export const answerService = {
  createAnswer: async (questionId: string, data: CreateAnswerDto): Promise<Answer> => {
    const response = await apiClient.post<Answer>(
      API_ENDPOINTS.ANSWERS(questionId),
      data
    );
    return response.data;
  },

  voteAnswer: async (id: string, voteType: number): Promise<VoteResultDto> => {
    const response = await apiClient.put<VoteResultDto>(
      API_ENDPOINTS.ANSWER_VOTE(id),
      { voteType }
    );
    return response.data;
  },

  acceptAnswer: async (id: string): Promise<Answer> => {
    const response = await apiClient.put<Answer>(
      API_ENDPOINTS.ANSWER_ACCEPT(id)
    );
    return response.data;
  },
};
