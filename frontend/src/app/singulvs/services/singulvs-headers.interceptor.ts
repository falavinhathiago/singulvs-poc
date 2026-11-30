import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { SINGULVS_CONFIG } from '../singulvs.config';

/** Propaga usuário e plataforma para a API. Em produção seria o token de SSO da plataforma. */
export const singulvsHeadersInterceptor: HttpInterceptorFn = (req, next) => {
  const config = inject(SINGULVS_CONFIG);
  if (!req.url.startsWith(config.apiBaseUrl)) {
    return next(req);
  }

  return next(req.clone({
    setHeaders: { 'X-User-Id': config.userId(), 'X-Platform': config.platform() }
  }));
};
