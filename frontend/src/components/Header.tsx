import { Bot, Sparkles } from 'lucide-react';

export function Header() {
  return (
    <header className="flex items-center justify-between border-b border-slate-200 bg-white/70 px-5 py-4 backdrop-blur">
      <div className="flex items-center gap-3">
        <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-brand-600 text-white shadow">
          <Bot size={22} />
        </div>
        <div>
          <h1 className="text-base font-semibold text-slate-800">Product Search Assistant</h1>
          <p className="text-xs text-slate-500">Semantic vector search · multi-language</p>
        </div>
      </div>
      <div className="hidden items-center gap-1 rounded-full bg-brand-50 px-3 py-1 text-xs font-medium text-brand-700 sm:flex">
        <Sparkles size={14} /> pgvector + EF Core
      </div>
    </header>
  );
}
