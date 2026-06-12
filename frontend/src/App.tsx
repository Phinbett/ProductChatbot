import { Header } from './components/Header';
import { ChatWindow } from './components/ChatWindow';
import { ChatInput } from './components/ChatInput';
import { useChat } from './hooks/useChat';

const SUGGESTIONS = [
  'black running shoes under $150',
  'wireless noise canceling headphones',
  'zapatos rojos baratos',
  'je cherche des chaussures de course',
];

export default function App() {
  const { messages, loading, send } = useChat();

  return (
    <div className="mx-auto flex h-full max-w-3xl flex-col">
      <div className="m-0 flex h-full flex-col overflow-hidden bg-white/40 shadow-xl sm:my-6 sm:rounded-2xl">
        <Header />

        <ChatWindow messages={messages} loading={loading} />

        {messages.length <= 1 && (
          <div className="flex flex-wrap gap-2 px-4 pb-2 sm:px-6">
            {SUGGESTIONS.map((s) => (
              <button
                key={s}
                onClick={() => send(s, 'auto')}
                className="rounded-full border border-brand-200 bg-white px-3 py-1.5 text-xs text-brand-700 transition hover:bg-brand-50"
              >
                {s}
              </button>
            ))}
          </div>
        )}

        <ChatInput onSend={send} disabled={loading} />
      </div>
    </div>
  );
}
