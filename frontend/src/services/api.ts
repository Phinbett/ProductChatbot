import axios from 'axios';
import type { ChatRequest, ChatResponse, FeedbackDto, ProductDto } from '../types';

const baseURL = import.meta.env.VITE_API_URL ?? 'http://localhost:5000/api';

const client = axios.create({
  baseURL,
  headers: { 'Content-Type': 'application/json' },
});

export const api = {
  async sendMessage(request: ChatRequest): Promise<ChatResponse> {
    const { data } = await client.post<ChatResponse>('/chat', request);
    return data;
  },

  async getProducts(): Promise<ProductDto[]> {
    const { data } = await client.get<ProductDto[]>('/products');
    return data;
  },

  async getCategories(): Promise<string[]> {
    const { data } = await client.get<string[]>('/products/categories');
    return data;
  },

  async submitFeedback(feedback: FeedbackDto): Promise<void> {
    await client.post('/training/feedback', feedback);
  },
};
