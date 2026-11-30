import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import { TableData } from '../../models/singulvs.models';

type SortDirection = 'asc' | 'desc';

/** Tabela gerada a partir de resposta estruturada, com ordenação no cliente e rolagem horizontal no mobile. */
@Component({
  selector: 'sg-data-table',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="table-wrapper" tabindex="0" [attr.aria-label]="table().title">
      <table>
        <caption>{{ table().title }}</caption>
        <thead>
          <tr>
            @for (column of table().columns; track $index) {
              <th scope="col" [attr.aria-sort]="ariaSort($index)">
                <button type="button" (click)="sortBy($index)">
                  {{ column }} <span aria-hidden="true">{{ sortIcon($index) }}</span>
                </button>
              </th>
            }
          </tr>
        </thead>
        <tbody>
          @for (row of sortedRows(); track $index) {
            <tr>
              @for (cell of row; track $index) {
                <td [class.numeric]="isNumeric(cell)">{{ cell }}</td>
              }
            </tr>
          }
        </tbody>
      </table>
    </div>
  `,
  styles: `
    .table-wrapper { overflow-x: auto; border: 1px solid var(--sg-border); border-radius: 8px; margin-top: .5rem; background: var(--sg-surface); }
    table { border-collapse: collapse; width: 100%; font-size: .8rem; }
    caption { text-align: left; font-weight: 600; padding: .5rem .6rem; }
    th, td { padding: .35rem .6rem; border-top: 1px solid var(--sg-border); white-space: nowrap; }
    th { background: var(--sg-muted-bg); }
    th button { all: unset; cursor: pointer; font-weight: 600; }
    th button:focus-visible { outline: 2px solid var(--sg-primary); }
    td.numeric { text-align: right; font-variant-numeric: tabular-nums; }
    tbody tr:nth-child(even) { background: var(--sg-muted-bg); }
  `
})
export class DataTableComponent {
  readonly table = input.required<TableData>();
  private readonly sort = signal<{ index: number; direction: SortDirection } | null>(null);

  readonly sortedRows = computed(() => {
    const rows = this.table().rows;
    const sort = this.sort();
    if (!sort) {
      return rows;
    }
    const factor = sort.direction === 'asc' ? 1 : -1;
    return [...rows].sort((a, b) => this.compare(a[sort.index], b[sort.index]) * factor);
  });

  sortBy(index: number): void {
    const current = this.sort();
    const direction: SortDirection = current?.index === index && current.direction === 'asc' ? 'desc' : 'asc';
    this.sort.set({ index, direction });
  }

  sortIcon(index: number): string {
    const current = this.sort();
    return current?.index !== index ? '↕' : current.direction === 'asc' ? '▲' : '▼';
  }

  ariaSort(index: number): string {
    const current = this.sort();
    return current?.index !== index ? 'none' : current.direction === 'asc' ? 'ascending' : 'descending';
  }

  isNumeric(value: string): boolean {
    return this.toNumber(value) !== null;
  }

  private compare(a: string, b: string): number {
    const na = this.toNumber(a);
    const nb = this.toNumber(b);
    return na !== null && nb !== null ? na - nb : a.localeCompare(b, 'pt-BR');
  }

  private toNumber(value: string): number | null {
    if (!/^-?[\d.]+(,\d+)?$/.test(value)) {
      return null;
    }
    return Number(value.replace(/\./g, '').replace(',', '.'));
  }
}
