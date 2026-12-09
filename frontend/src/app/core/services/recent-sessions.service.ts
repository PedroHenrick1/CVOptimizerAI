import { Injectable, signal } from '@angular/core';
import { RecentSessionItem } from '../models/optimization.models';

const STORAGE_KEY = 'cvoptimizer_recent_sessions';
const MAX_ITEMS = 10;

@Injectable({
  providedIn: 'root',
})
export class RecentSessionsService {
  private readonly itemsSignal = signal<RecentSessionItem[]>(this.loadFromStorage());
  readonly items = this.itemsSignal.asReadonly();

  add(item: RecentSessionItem): void {
    const filtered = this.itemsSignal().filter((x) => x.sessionId !== item.sessionId);
    const updated = [item, ...filtered].slice(0, MAX_ITEMS);
    this.itemsSignal.set(updated);
    this.saveToStorage(updated);
  }

  clear(): void {
    this.itemsSignal.set([]);
    try {
      localStorage.removeItem(STORAGE_KEY);
    } catch {
      // Ignore storage errors in restricted environments.
    }
  }

  private loadFromStorage(): RecentSessionItem[] {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw) return [];
      const parsed = JSON.parse(raw);
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  private saveToStorage(items: RecentSessionItem[]): void {
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(items));
    } catch {
      // Ignore storage errors in restricted environments.
    }
  }
}
