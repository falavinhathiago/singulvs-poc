import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DataTableComponent } from './data-table.component';

describe('DataTableComponent', () => {
  let fixture: ComponentFixture<DataTableComponent>;

  beforeEach(() => {
    fixture = TestBed.createComponent(DataTableComponent);
    fixture.componentRef.setInput('table', {
      title: 'Faturamento',
      columns: ['Mês', 'Valor'],
      rows: [['Junho', '1.500,00'], ['Julho', '900,50'], ['Agosto', '12.000,00']]
    });
    fixture.detectChanges();
  });

  const firstColumn = () =>
    Array.from(fixture.nativeElement.querySelectorAll('tbody tr td:first-child') as NodeListOf<HTMLElement>).map(td => td.textContent?.trim());

  it('renderiza título e linhas', () => {
    expect(fixture.nativeElement.querySelector('caption').textContent).toContain('Faturamento');
    expect(firstColumn()).toEqual(['Junho', 'Julho', 'Agosto']);
  });

  it('ordena colunas numéricas no formato pt-BR', () => {
    fixture.componentInstance.sortBy(1);
    fixture.detectChanges();
    expect(firstColumn()).toEqual(['Julho', 'Junho', 'Agosto']);

    fixture.componentInstance.sortBy(1);
    fixture.detectChanges();
    expect(firstColumn()).toEqual(['Agosto', 'Junho', 'Julho']);
  });
});
