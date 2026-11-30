import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideAnimations} from '@angular/platform-browser/animations';
import {
  MSAL_GUARD_CONFIG,
  MSAL_INSTANCE,
  MsalBroadcastService,
  MsalGuard,
  MsalService
} from '@azure/msal-angular';
import {
  provideHttpClient,
  withInterceptors,
  withXhr
} from '@angular/common/http';
import { provideToastr } from '@openng/ngx-toastr';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { routes } from './app.routes';

import { errorInterceptor } from './_interceptor/error.interceptor';
import { authInterceptor } from './_interceptor/auth.interceptor';

import {
  msalGuardConfigFactory,
  msalInstanceFactory
} from './msal.config';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),

    provideHttpClient(
      withXhr(),
      withInterceptors([errorInterceptor, authInterceptor]),
    ),

    {
      provide: MSAL_INSTANCE,
      useFactory: msalInstanceFactory
    },
    {
      provide: MSAL_GUARD_CONFIG,
      useFactory: msalGuardConfigFactory
    },
    MsalService,
    MsalGuard,
    MsalBroadcastService,

    provideAnimations(),
    provideToastr({
      positionClass: 'toast-bottom-right'
    }),
    provideAnimationsAsync()
  ]
};
