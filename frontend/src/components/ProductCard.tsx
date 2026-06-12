import { Tag } from 'lucide-react';
import type { ProductDto } from '../types';

function scoreColor(pct: number): string {
  if (pct >= 60) return 'bg-emerald-100 text-emerald-700';
  if (pct >= 35) return 'bg-amber-100 text-amber-700';
  return 'bg-slate-100 text-slate-600';
}

export function ProductCard({ product }: { product: ProductDto }) {
  const pct = product.scorePercentage ?? null;

  return (
    <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm transition hover:shadow-md">
      <div className="flex items-start justify-between gap-2">
        <h4 className="font-semibold text-slate-800">{product.name}</h4>
        {pct !== null && (
          <span className={`shrink-0 rounded-full px-2 py-0.5 text-xs font-semibold ${scoreColor(pct)}`}>
            {pct.toFixed(1)}% match
          </span>
        )}
      </div>

      <p className="mt-1 line-clamp-2 text-sm text-slate-500">{product.description}</p>

      <div className="mt-3 flex flex-wrap items-center gap-2 text-xs text-slate-500">
        <span className="inline-flex items-center gap-1 rounded-md bg-brand-50 px-2 py-1 text-brand-700">
          <Tag size={12} /> {product.brand}
        </span>
        <span className="rounded-md bg-slate-100 px-2 py-1">{product.category}</span>
        {product.color && <span className="rounded-md bg-slate-100 px-2 py-1">{product.color}</span>}
      </div>

      <div className="mt-3 text-lg font-bold text-slate-900">${product.price.toFixed(2)}</div>
    </div>
  );
}
