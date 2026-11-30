import { EnvironmentProviders, InjectionToken, Signal, makeEnvironmentProviders } from '@angular/core';
import { Platform } from './models/singulvs.models';

/**
 * Contrato entre o widget e a plataforma hospedeira. Cada plataforma (Minhas Operações,
 * Moda Industrial, Coletor.Moda) fornece sua configuração; o widget não conhece a tela atual.
 */
export interface SingulvsConfig {
  apiBaseUrl: string;
  userId: Signal<string>;
  platform: Signal<Platform>;
}

export const SINGULVS_CONFIG = new InjectionToken<SingulvsConfig>('SINGULVS_CONFIG');

export function provideSingulvs(factory: () => SingulvsConfig): EnvironmentProviders {
  return makeEnvironmentProviders([{ provide: SINGULVS_CONFIG, useFactory: factory }]);
}
