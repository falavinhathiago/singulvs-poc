import { ChangeDetectionStrategy, Component, ElementRef, effect, inject, input, output, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InputMode } from '../../models/singulvs.models';
import { SpeechService } from '../../services/speech.service';
import { WidgetStateStore } from '../../state/widget-state.store';

export interface ComposerSubmit {
  text: string;
  inputMode: InputMode;
}

@Component({
  selector: 'sg-composer',
  standalone: true,
  imports: [FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './composer.component.html',
  styleUrl: './composer.component.scss'
})
export class ComposerComponent {
  protected readonly speech = inject(SpeechService);

  readonly disabled = input(false);
  readonly submitted = output<ComposerSubmit>();

  protected readonly text = inject(WidgetStateStore).draft;
  private readonly textarea = viewChild.required<ElementRef<HTMLTextAreaElement>>('textarea');

  constructor() {
    effect(() => {
      const interim = this.speech.interimTranscript();
      if (interim) {
        this.text.set(interim);
      }
    }, { allowSignalWrites: true });
  }

  focus(): void {
    this.textarea().nativeElement.focus();
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey && !event.isComposing) {
      event.preventDefault();
      this.submit('Text');
    }
  }

  submit(inputMode: InputMode): void {
    const text = this.text().trim();
    if (!text || this.disabled()) {
      return;
    }
    this.submitted.emit({ text, inputMode });
    this.text.set('');
  }

  toggleVoice(): void {
    if (this.speech.listening()) {
      this.speech.stop();
      return;
    }
    this.speech.listen(transcript => {
      this.text.set(transcript);
      this.submit('Voice');
    });
  }
}
