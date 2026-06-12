import { useCallback, useRef, useState } from 'react';
import { api } from '../services/api';
import type { ChatMessage } from '../types';

function uid() {
  return Math.random().toString(36).slice(2) + Date.now().toString(36);
}

const WELCOME: ChatMessage = {
  id: 'welcome',
  role: 'assistant',
  content:
    "Hi! I'm your AI shopping assistant. Ask me for products in English, Spanish, French or German — e.g. \"black running shoes under $150\" or \"zapatos rojos baratos\".",
};

export function useChat() {
  const [messages, setMessages] = useState<ChatMessage[]>([WELCOME]);
  const [loading, setLoading] = useState(false);
  const conversationId = useRef<string | null>(null);
  const userId = useRef<string>(`web-${uid()}`);

  const send = useCallback(async (text: string, language?: string) => {
    const trimmed = text.trim();
    if (!trimmed || loading) return;

    const userMessage: ChatMessage = { id: uid(), role: 'user', content: trimmed };
    setMessages((prev) => [...prev, userMessage]);
    setLoading(true);

    try {
      const response = await api.sendMessage({
        message: trimmed,
        userIdentifier: userId.current,
        conversationId: conversationId.current,
        language: language && language !== 'auto' ? language : null,
      });

      conversationId.current = response.conversationId;

      setMessages((prev) => [
        ...prev,
        {
          id: response.messageId,
          role: 'assistant',
          content: response.reply,
          products: response.products,
          detectedLanguage: response.detectedLanguage,
          translatedQuery: response.translatedQuery,
          intent: response.intent,
          responseTimeMs: response.responseTimeMs,
        },
      ]);
    } catch (err) {
      setMessages((prev) => [
        ...prev,
        {
          id: uid(),
          role: 'assistant',
          content:
            'Sorry, I could not reach the server. Make sure the API is running on http://localhost:5000.',
          error: true,
        },
      ]);
    } finally {
      setLoading(false);
    }
  }, [loading]);

  return { messages, loading, send };
}
