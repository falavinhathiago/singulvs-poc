import { Injectable, signal } from '@angular/core';

export interface Order {
  number: number;
  customer: string;
  product: string;
  quantity: number;
}

/** Simula uma operação de negócio do sistema hospedeiro, independente do assistente. */
@Injectable({ providedIn: 'root' })
export class OrdersService {
  private nextNumber = 1001;
  readonly orders = signal<Order[]>([]);

  create(order: Omit<Order, 'number'>): Order {
    const created = { ...order, number: this.nextNumber++ };
    this.orders.update(list => [created, ...list]);
    return created;
  }
}
