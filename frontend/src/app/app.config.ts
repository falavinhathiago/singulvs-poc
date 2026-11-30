import { ApplicationConfig, inject, provideZoneChangeDetection } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, withComponentInputBinding } from '@angular/router';

import { routes } from './app.routes';
import { PlatformService } from './core/platform.service';
import { provideSingulvs } from './singulvs/singulvs.config';
import { singulvsHeadersInterceptor } from './singulvs/services/singulvs-headers.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(withInterceptors([singulvsHeadersInterceptor])),
    provideSingulvs(() => {
      const platform = inject(PlatformService);
      return { apiBaseUrl: '/api', userId: platform.userId, platform: platform.current };
    })
  ]
};
