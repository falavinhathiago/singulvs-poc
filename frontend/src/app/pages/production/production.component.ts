import { Component } from '@angular/core';

@Component({
  selector: 'app-production',
  standalone: true,
  template: `
    <h1>Produção</h1>
    <ul class="steps">
      @for (op of orders; track op.id) {
        <li>
          <strong>{{ op.id }}</strong> — {{ op.step }}
          <progress [value]="op.progress" max="100" [attr.aria-label]="op.id + ' ' + op.progress + '%'"></progress>
          {{ op.progress }}%
        </li>
      }
    </ul>
  `
})
export class ProductionComponent {
  protected readonly orders = [
    { id: 'OP-88213', step: 'Costura', progress: 65 },
    { id: 'OP-88227', step: 'Lavanderia', progress: 40 },
    { id: 'OP-88240', step: 'Corte', progress: 15 }
  ];
}
