import { Component } from '@angular/core';

@Component({
  selector: 'app-stock',
  standalone: true,
  template: `
    <h1>Estoque</h1>
    <table class="grid">
      <caption>Saldos por produto</caption>
      <thead><tr><th>Referência</th><th>Produto</th><th>Saldo</th></tr></thead>
      <tbody>
        @for (item of items; track item.ref) {
          <tr><td>{{ item.ref }}</td><td>{{ item.name }}</td><td>{{ item.balance }}</td></tr>
        }
      </tbody>
    </table>
  `
})
export class StockComponent {
  protected readonly items = [
    { ref: 'CAM-1020', name: 'Camiseta Básica Algodão', balance: 35 },
    { ref: 'CAL-2045', name: 'Calça Jeans Skinny', balance: 18 },
    { ref: 'VES-3301', name: 'Vestido Midi Floral', balance: 9 },
    { ref: 'MOL-7788', name: 'Moletom Canguru', balance: 240 }
  ];
}
