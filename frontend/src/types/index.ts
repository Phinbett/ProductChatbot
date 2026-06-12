export interface ProductDto {
  id: string;
  name: string;
  description: string;
  category: string;
  brand: string;
  color: string;
  material: string;
  price: number;
  similarity?: number | null;
  scorePercentage?: number | null;
}

export interface ChatResponse {
  conversationId: string;
  messageId: string;
  reply: string;
  detectedLanguage: string;
  translatedQuery?: string | null;
  intent: string;
  products: ProductDto[];
  responseTimeMs: number;
}

export interface ChatRequest {
  message: string;
  userIdentifier?: string;
  conversationId?: string | null;
  language?: string | null;
  limit?: number | null;
}

export type Role = 'user' | 'assistant';

export interface ChatMessage {
  id: string;
  role: Role;
  content: string;
  products?: ProductDto[];
  detectedLanguage?: string;
  translatedQuery?: string | null;
  intent?: string;
  responseTimeMs?: number;
  error?: boolean;
}

export interface FeedbackDto {
  messageId?: string | null;
  productId?: string | null;
  rating: number;
  comment?: string | null;
  query?: string | null;
  wasHelpful: boolean;
}
