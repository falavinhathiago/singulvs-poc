import { Injectable, signal } from '@angular/core';
import { Platform } from '../singulvs/models/singulvs.models';

export interface PlatformOption {
  id: Platform;
  name: string;
  description: string;
}

const STORAGE_KEY = 'host.platform';

/** Simula a plataforma hospedeira. Em produção, cada aplicação teria a sua configuração fixa. */
@Injectable({ providedIn: 'root' })
export class PlatformService {
  readonly options: PlatformOption[] = [
    { id: 'MinhasOperacoes', name: 'Minhas Operações', description: 'Prioridade 1' },
    { id: 'ModaIndustrial', name: 'Moda Industrial', description: 'Prioridade 2' },
    { id: 'ColetorModa', name: 'Coletor.Moda', description: 'Prioridade 3' }
  ];

  readonly current = signal<Platform>(this.restore());
  readonly userId = signal('usuario.demo');

  select(platform: Platform): void {
    this.current.set(platform);
    localStorage.setItem(STORAGE_KEY, platform);
  }

  nameOf(platform: Platform): string {
    return this.options.find(o => o.id === platform)?.name ?? platform;
  }

  private restore(): Platform {
    const saved = localStorage.getItem(STORAGE_KEY) as Platform | null;
    return this.options.some(o => o.id === saved) ? saved! : 'MinhasOperacoes';
  }
}
