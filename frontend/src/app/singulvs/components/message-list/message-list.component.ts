import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, ElementRef, effect, input, output, viewChild } from '@angular/core';
import { ChatMessage } from '../../models/singulvs.models';
import { DataTableComponent } from '../data-table/data-table.component';

export type MessageAction = 'excel' | 'csv' | 'json' | 'speak' | 'copy';

export interface MessageActionEvent {
  action: MessageAction;
  message: ChatMessage;
}

@Component({
  selector: 'sg-message-list',
  standalone: true,
  imports: [DataTableComponent, DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './message-list.component.html',
  styleUrl: './message-list.component.scss'
})
export class MessageListComponent {
  readonly messages = input.required<ChatMessage[]>();
  readonly typing = input(false);
  readonly canSpeak = input(false);
  readonly action = output<MessageActionEvent>();

  private readonly scroller = viewChild.required<ElementRef<HTMLElement>>('scroller');

  constructor() {
    effect(() => {
      this.messages();
      this.typing();
      queueMicrotask(() => {
        const el = this.scroller().nativeElement;
        el.scrollTop = el.scrollHeight;
      });
    });
  }

  emit(action: MessageAction, message: ChatMessage): void {
    this.action.emit({ action, message });
  }
}
