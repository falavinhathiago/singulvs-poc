import { ChangeDetectionStrategy, Component, HostListener, computed, inject, viewChild } from '@angular/core';
import { ConversationStore } from '../../state/conversation.store';
import { WidgetStateStore } from '../../state/widget-state.store';
import { FileDownloadService } from '../../services/file-download.service';
import { SpeechService } from '../../services/speech.service';
import { ComposerComponent, ComposerSubmit } from '../composer/composer.component';
import { MessageActionEvent, MessageListComponent } from '../message-list/message-list.component';
import { SuggestionChipsComponent } from '../suggestion-chips/suggestion-chips.component';

/**
 * Widget flutuante do Singulvs. Fica fora do <router-outlet>, portanto não é destruído na
 * navegação: a conversa continua disponível enquanto o usuário opera o sistema normalmente.
 */
@Component({
  selector: 'sg-singulvs-widget',
  standalone: true,
  imports: [MessageListComponent, ComposerComponent, SuggestionChipsComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './singulvs-widget.component.html',
  styleUrl: './singulvs-widget.component.scss'
})
export class SingulvsWidgetComponent {
  protected readonly widget = inject(WidgetStateStore);
  protected readonly store = inject(ConversationStore);
  protected readonly speech = inject(SpeechService);
  private readonly files = inject(FileDownloadService);
  private readonly composer = viewChild(ComposerComponent);

  protected readonly title = computed(() => this.store.conversation()?.title ?? 'Singulvs');

  @HostListener('document:keydown', ['$event'])
  onDocumentKeydown(event: KeyboardEvent): void {
    if (event.altKey && event.key.toLowerCase() === 's') {
      event.preventDefault();
      this.widget.toggle();
      if (this.widget.isVisible()) {
        queueMicrotask(() => this.composer()?.focus());
      }
    }
  }

  onPanelKeydown(event: KeyboardEvent): void {
    if (event.key === 'Escape') {
      this.widget.minimize();
    }
  }

  openFromLauncher(): void {
    this.widget.open();
    queueMicrotask(() => this.composer()?.focus());
  }

  send({ text, inputMode }: ComposerSubmit): void {
    void this.store.send(text, inputMode);
  }

  ask(suggestion: string): void {
    void this.store.send(suggestion, 'Text');
  }

  handleAction({ action, message }: MessageActionEvent): void {
    switch (action) {
      case 'excel':
        void this.store.exportExcel(message);
        break;
      case 'csv':
        this.files.exportCsv(message.table!);
        break;
      case 'json':
        this.files.exportJson(message.table!);
        break;
      case 'speak':
        this.speech.speak(message.text);
        break;
      case 'copy':
        void navigator.clipboard?.writeText(message.text);
        break;
    }
  }

  newConversation(): void {
    this.speech.stopSpeaking();
    void this.store.newConversation();
  }
}
