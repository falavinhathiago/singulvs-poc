import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { OrdersService } from '../../core/orders.service';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <h1>Pedidos</h1>
    <p>Operação normal do sistema: o formulário é independente do assistente e pode ser usado com a conversa aberta.</p>

    <form class="form" [formGroup]="form" (ngSubmit)="save()">
      <label>Cliente <input formControlName="customer" autocomplete="off" /></label>
      <label>Produto <input formControlName="product" autocomplete="off" /></label>
      <label>Quantidade <input type="number" min="1" formControlName="quantity" /></label>
      <button type="submit" [disabled]="form.invalid">Salvar pedido</button>
    </form>

    @if (lastSaved()) {
      <p class="success" role="status">Pedido {{ lastSaved() }} salvo com sucesso.</p>
    }

    <table class="grid">
      <caption>Pedidos cadastrados nesta sessão</caption>
      <thead><tr><th>Número</th><th>Cliente</th><th>Produto</th><th>Qtd.</th></tr></thead>
      <tbody>
        @for (order of orders.orders(); track order.number) {
          <tr><td>{{ order.number }}</td><td>{{ order.customer }}</td><td>{{ order.product }}</td><td>{{ order.quantity }}</td></tr>
        } @empty {
          <tr><td colspan="4">Nenhum pedido cadastrado.</td></tr>
        }
      </tbody>
    </table>
  `
})
export class OrdersComponent {
  protected readonly orders = inject(OrdersService);
  protected readonly lastSaved = signal<number | null>(null);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    customer: ['', Validators.required],
    product: ['', Validators.required],
    quantity: [1, [Validators.required, Validators.min(1)]]
  });

  save(): void {
    const created = this.orders.create(this.form.getRawValue());
    this.lastSaved.set(created.number);
    this.form.reset();
  }
}
