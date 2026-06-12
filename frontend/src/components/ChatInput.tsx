import { useState } from 'react';
import { SendHorizontal } from 'lucide-react';

interface Props {
  onSend: (text: string, language: string) => void;
  disabled?: boolean;
}

const LANGUAGES = [
  { code: 'auto', label: 'Auto' },
  { code: 'en', label: 'EN' },
  { code: 'es', label: 'ES' },
  { code: 'fr', label: 'FR' },
  { code: 'de', label: 'DE' },
];

export function ChatInput({ onSend, disabled }: Props) {
  const [text, setText] = useState('');
  const [language, setLanguage] = useState('auto');

  const submit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!text.trim()) return;
    onSend(text, language);
    setText('');
  };

  return (
    <form onSubmit={submit} className="border-t border-slate-200 bg-white/70 p-3 backdrop-blur">
      <div className="flex items-center gap-2">
        <select
          value={language}
          onChange={(e) => setLanguage(e.target.value)}
          className="rounded-lg border border-slate-200 bg-white px-2 py-2 text-sm text-slate-600 focus:outline-none focus:ring-2 focus:ring-brand-500"
          aria-label="Language"
        >
          {LANGUAGES.map((l) => (
            <option key={l.code} value={l.code}>
              {l.label}
            </option>
          ))}
        </select>

        <input
          value={text}
          onChange={(e) => setText(e.target.value)}
          placeholder="Ask for a product..."
          className="flex-1 rounded-lg border border-slate-200 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-brand-500"
          disabled={disabled}
        />

        <button
          type="submit"
          disabled={disabled || !text.trim()}
          className="inline-flex items-center gap-1 rounded-lg bg-brand-600 px-4 py-2 text-sm font-medium text-white transition hover:bg-brand-700 disabled:cursor-not-allowed disabled:opacity-50"
        >
          <SendHorizontal size={16} />
          Send
        </button>
      </div>
    </form>
  );
}
