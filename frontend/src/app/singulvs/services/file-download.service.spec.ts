import { TestBed } from '@angular/core/testing';
import { FileDownloadService } from './file-download.service';

describe('FileDownloadService', () => {
  let service: FileDownloadService;

  beforeEach(() => {
    service = TestBed.inject(FileDownloadService);
  });

  it('extrai o nome do arquivo do Content-Disposition', () => {
    const header = "attachment; filename=a.xlsx; filename*=UTF-8''singulvs-faturamento.xlsx";
    expect(service.fileNameFrom(header, 'x.xlsx')).toBe('a.xlsx');
    expect(service.fileNameFrom(null, 'x.xlsx')).toBe('x.xlsx');
  });

  it('gera CSV com separador ponto e vírgula', () => {
    const spy = spyOn(service, 'download');
    service.exportCsv({ title: 'Estoque Crítico', columns: ['A', 'B'], rows: [['1', '2']] });
    expect(spy).toHaveBeenCalled();
    expect(spy.calls.mostRecent().args[1]).toBe('singulvs-estoque-critico.csv');
  });
});
