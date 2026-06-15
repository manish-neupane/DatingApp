import {
  APP_INITIALIZER,
  ApplicationConfig,
  provideZoneChangeDetection,
} from '@angular/core';
import { provideRouter, withViewTransitions } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { lastValueFrom } from 'rxjs';

import { routes } from './app.routes';
import { InitService } from '../core/services/init-service.service';
import { errorInterceptor } from '../core/interceptors/error.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes, withViewTransitions()),
    provideHttpClient(withInterceptors([errorInterceptor])),

    {
      provide: APP_INITIALIZER,
      multi: true,
      deps: [InitService],
      useFactory: (initService: InitService) => {
        return async () => {
          const start = Date.now();

          try {
            await lastValueFrom(initService.init());

            // Keep splash visible for at least 2 seconds
            const elapsed = Date.now() - start;
            const remaining = Math.max(0, 2000 - elapsed);

            await new Promise(resolve =>
              setTimeout(resolve, remaining)
            );
          } finally {
            const splash = document.getElementById('initial-splash');
            splash?.remove();
          }
        };
      },
    },
  ],
};