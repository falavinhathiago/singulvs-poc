import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

@Component({
  selector: 'sg-suggestion-chips',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="chips" role="group" aria-label="Sugestões de perguntas">
      @for (suggestion of suggestions(); track suggestion) {
        <button type="button" class="chip" [disabled]="disabled()" (click)="selected.emit(suggestion)">
          {{ suggestion }}
        </button>
      }
    </div>
  `,
  styles: `
    .chips { display: flex; gap: .4rem; overflow-x: auto; padding: .5rem .75rem; scrollbar-width: thin; }
    .chip {
      flex: 0 0 auto; border: 1px solid var(--sg-primary); color: var(--sg-primary); background: var(--sg-surface);
      border-radius: 999px; padding: .3rem .75rem; font-size: .8rem; cursor: pointer; white-space: nowrap;
    }
    .chip:hover:not(:disabled), .chip:focus-visible { background: var(--sg-primary); color: #fff; }
    .chip:disabled { opacity: .5; cursor: not-allowed; }
  `
})
export class SuggestionChipsComponent {
  readonly suggestions = input.required<string[]>();
  readonly disabled = input(false);
  readonly selected = output<string>();
}
