import { Injectable, computed, signal } from '@angular/core';
import { WidgetState } from '../models/singulvs.models';
import { BrowserStorage } from './browser-storage';

const STORAGE_KEY = 'singulvs.widget-state';
const VALID_STATES: WidgetState[] = ['closed', 'open', 'expanded', 'minimized', 'hidden'];

/** Estado visual do widget, persistido na sessão para sobreviver a navegações e recarregamentos. */
@Injectable({ providedIn: 'root' })
export class WidgetStateStore {
  private readonly storage = new BrowserStorage(() => sessionStorage);
  private readonly _state = signal<WidgetState>(this.restore());
  private readonly _unread = signal(0);

  /** Rascunho do campo de mensagem; sobrevive à destruição do painel ao minimizar/ocultar. */
  readonly draft = signal('');

  readonly state = this._state.asReadonly();
  readonly unread = this._unread.asReadonly();
  readonly isVisible = computed(() => this._state() === 'open' || this._state() === 'expanded');

  open(): void {
    this.set('open');
  }

  expand(): void {
    this.set('expanded');
  }

  toggleExpand(): void {
    this.set(this._state() === 'expanded' ? 'open' : 'expanded');
  }

  minimize(): void {
    this.set('minimized');
  }

  close(): void {
    this.set('closed');
  }

  hide(): void {
    this.set('hidden');
  }

  toggle(): void {
    this.set(this.isVisible() ? 'minimized' : 'open');
  }

  notifyAssistantMessage(): void {
    if (!this.isVisible()) {
      this._unread.update(count => count + 1);
    }
  }

  private set(state: WidgetState): void {
    this._state.set(state);
    this.storage.set(STORAGE_KEY, state);
    if (this.isVisible()) {
      this._unread.set(0);
    }
  }

  private restore(): WidgetState {
    const saved = this.storage.get(STORAGE_KEY) as WidgetState | null;
    return saved && VALID_STATES.includes(saved) ? saved : 'closed';
  }
}
