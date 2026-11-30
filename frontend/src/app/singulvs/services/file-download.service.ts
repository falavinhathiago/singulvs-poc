import { DOCUMENT } from '@angular/common';
import { Injectable, inject } from '@angular/core';
import { TableData } from '../models/singulvs.models';

/** Exportações feitas no cliente (CSV/JSON). O Excel é gerado no servidor. */
@Injectable({ providedIn: 'root' })
export class FileDownloadService {
  private readonly document = inject(DOCUMENT);

  download(blob: Blob, fileName: string): void {
    const url = URL.createObjectURL(blob);
    const anchor = this.document.createElement('a');
    anchor.href = url;
    anchor.download = fileName;
    anchor.rel = 'noopener';
    this.document.body.appendChild(anchor);
    anchor.click();
    anchor.remove();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
  }

  exportCsv(table: TableData): void {
    const escape = (value: string) => `"${value.replace(/"/g, '""')}"`;
    const lines = [table.columns, ...table.rows].map(row => row.map(escape).join(';'));
    const blob = new Blob(['\uFEFF' + lines.join('\r\n')], { type: 'text/csv;charset=utf-8' });
    this.download(blob, `${this.slug(table.title)}.csv`);
  }

  exportJson(table: TableData): void {
    const records = table.rows.map(row => Object.fromEntries(table.columns.map((c, i) => [c, row[i]])));
    const blob = new Blob([JSON.stringify({ title: table.title, records }, null, 2)], { type: 'application/json' });
    this.download(blob, `${this.slug(table.title)}.json`);
  }

  fileNameFrom(contentDisposition: string | null, fallback: string): string {
    const match = contentDisposition?.match(/filename\*?=(?:UTF-8'')?"?([^";]+)"?/i);
    return match ? decodeURIComponent(match[1]) : fallback;
  }

  private slug(text: string): string {
    return 'singulvs-' + text.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '');
  }
}
