import apiClient from './apiClient';
import { API_ENDPOINTS } from '../config/apiConfig';
import { Tag } from '../types';

export const tagService = {
  getTags: async (count: number = 50): Promise<Tag[]> => {
    const response = await apiClient.get<Tag[]>(API_ENDPOINTS.TAGS, {
      params: { count },
    });
    return response.data;
  },

  searchTags: async (q: string): Promise<Tag[]> => {
    const response = await apiClient.get<Tag[]>(API_ENDPOINTS.TAGS_SEARCH, {
      params: { q },
    });
    return response.data;
  },
};
