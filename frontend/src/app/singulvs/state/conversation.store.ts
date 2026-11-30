import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, computed, effect, inject, signal, untracked } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { ChatMessage, Conversation, InputMode, Platform } from '../models/singulvs.models';
import { FileDownloadService } from '../services/file-download.service';
import { SingulvsApiService } from '../services/singulvs-api.service';
import { SINGULVS_CONFIG } from '../singulvs.config';
import { BrowserStorage } from './browser-storage';
import { WidgetStateStore } from './widget-state.store';

const DEFAULT_SUGGESTIONS = ['Qual o faturamento por mês?', 'Mostrar estoque crítico', 'Ordens de produção em andamento'];

/**
 * Estado da conversa (signals). O id da conversa é persistido por plataforma e o histórico
 * é recarregado da API, preservando o contexto ao navegar, minimizar ou recarregar a página.
 */
@Injectable({ providedIn: 'root' })
export class ConversationStore {
  private readonly api = inject(SingulvsApiService);
  private readonly config = inject(SINGULVS_CONFIG);
  private readonly widget = inject(WidgetStateStore);
  private readonly files = inject(FileDownloadService);
  private readonly storage = new BrowserStorage(() => localStorage);

  private readonly _conversation = signal<Conversation | null>(null);
  readonly conversation = this._conversation.asReadonly();
  readonly messages = computed(() => this._conversation()?.messages ?? []);
  readonly sending = signal(false);
  readonly error = signal<string | null>(null);
  readonly suggestions = computed(() => {
    const lastAssistant = [...this.messages()].reverse().find(m => m.role === 'Assistant');
    return lastAssistant?.suggestions.length ? lastAssistant.suggestions : DEFAULT_SUGGESTIONS;
  });

  constructor() {
    effect(() => {
      const platform = this.config.platform();
      untracked(() => void this.restore(platform));
    });
  }

  async send(text: string, inputMode: InputMode = 'Text'): Promise<void> {
    const trimmed = text.trim();
    if (!trimmed || this.sending()) {
      return;
    }

    this.sending.set(true);
    this.error.set(null);
    const pending = this.pendingMessage(trimmed, inputMode);

    try {
      const conversation = await this.ensureConversation();
      this.appendMessages([pending]);
      const result = await firstValueFrom(this.api.send(conversation.id, trimmed, inputMode));
      this.replacePending(pending.id, [result.userMessage, result.assistantMessage]);
      this.widget.notifyAssistantMessage();
    } catch (error) {
      this.replacePending(pending.id, []);
      this.error.set(this.describe(error));
    } finally {
      this.sending.set(false);
    }
  }

  async newConversation(): Promise<void> {
    this.storage.remove(this.storageKey(this.config.platform()));
    this._conversation.set(null);
    this.error.set(null);
  }

  async exportExcel(message: ChatMessage): Promise<void> {
    const conversation = this._conversation();
    if (!conversation || !message.table) {
      return;
    }

    try {
      const response = await firstValueFrom(this.api.exportExcel(conversation.id, message.id));
      const fileName = this.files.fileNameFrom(response.headers.get('Content-Disposition'), 'singulvs.xlsx');
      this.files.download(response.body!, fileName);
    } catch (error) {
      this.error.set(this.describe(error));
    }
  }

  private async restore(platform: Platform): Promise<void> {
    this._conversation.set(null);
    this.widget.draft.set('');
    const savedId = this.storage.get(this.storageKey(platform));
    if (!savedId) {
      return;
    }

    try {
      this._conversation.set(await firstValueFrom(this.api.get(savedId)));
    } catch (error) {
      if (error instanceof HttpErrorResponse && (error.status === 404 || error.status === 403)) {
        this.storage.remove(this.storageKey(platform));
      } else {
        this.error.set(this.describe(error));
      }
    }
  }

  private async ensureConversation(): Promise<Conversation> {
    const current = this._conversation();
    if (current) {
      return current;
    }

    const created = await firstValueFrom(this.api.start());
    this.storage.set(this.storageKey(created.platform), created.id);
    this._conversation.set(created);
    return created;
  }

  private appendMessages(messages: ChatMessage[]): void {
    this._conversation.update(c => (c ? { ...c, messages: [...c.messages, ...messages] } : c));
  }

  private replacePending(pendingId: string, messages: ChatMessage[]): void {
    this._conversation.update(c => {
      if (!c) {
        return c;
      }
      const withoutPending = c.messages.filter(m => m.id !== pendingId);
      const title = c.title === 'Nova conversa' && messages.length ? messages[0].text.slice(0, 60) : c.title;
      return { ...c, title, messages: [...withoutPending, ...messages] };
    });
  }

  private pendingMessage(text: string, inputMode: InputMode): ChatMessage {
    return {
      id: `pending-${Date.now()}`,
      role: 'User',
      text,
      inputMode,
      table: null,
      suggestions: [],
      createdAt: new Date().toISOString(),
      pending: true
    };
  }

  private storageKey(platform: Platform): string {
    return `singulvs.conversation.${platform}`;
  }

  private describe(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 0) {
        return 'Não foi possível conectar à API do Singulvs. Verifique se o backend está em execução.';
      }
      return error.error?.detail ?? error.error?.title ?? 'Erro ao comunicar com o assistente.';
    }
    return 'Erro inesperado.';
  }
}
