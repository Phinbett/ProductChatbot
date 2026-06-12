import { Bot, User, Languages } from 'lucide-react';
import type { ChatMessage } from '../types';
import { ProductCard } from './ProductCard';

const LANG_LABEL: Record<string, string> = {
  en: 'English',
  es: 'Spanish',
  fr: 'French',
  de: 'German',
};

export function MessageBubble({ message }: { message: ChatMessage }) {
  const isUser = message.role === 'user';

  return (
    <div className={`flex animate-fade-in gap-3 ${isUser ? 'flex-row-reverse' : ''}`}>
      <div
        className={`flex h-9 w-9 shrink-0 items-center justify-center rounded-full ${
          isUser ? 'bg-brand-600 text-white' : 'bg-white text-brand-600 shadow'
        }`}
      >
        {isUser ? <User size={18} /> : <Bot size={18} />}
      </div>

      <div className={`max-w-[78%] ${isUser ? 'items-end' : 'items-start'} flex flex-col`}>
        <div
          className={`rounded-2xl px-4 py-2.5 text-sm leading-relaxed ${
            isUser
              ? 'rounded-tr-sm bg-brand-600 text-white'
              : message.error
              ? 'rounded-tl-sm bg-red-50 text-red-700'
              : 'rounded-tl-sm bg-white text-slate-700 shadow'
          }`}
        >
          {message.content}
        </div>

        {!isUser && message.detectedLanguage && message.detectedLanguage !== 'en' && (
          <div className="mt-1 inline-flex items-center gap-1 text-xs text-slate-400">
            <Languages size={12} />
            Detected {LANG_LABEL[message.detectedLanguage] ?? message.detectedLanguage}
            {message.translatedQuery ? ` · searched "${message.translatedQuery}"` : ''}
          </div>
        )}

        {message.products && message.products.length > 0 && (
          <div className="mt-3 grid w-full grid-cols-1 gap-3 sm:grid-cols-2">
            {message.products.map((p) => (
              <ProductCard key={p.id} product={p} />
            ))}
          </div>
        )}

        {!isUser && typeof message.responseTimeMs === 'number' && (
          <div className="mt-1 text-[11px] text-slate-400">{message.responseTimeMs} ms</div>
        )}
      </div>
    </div>
  );
}
