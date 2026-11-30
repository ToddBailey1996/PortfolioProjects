import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import {
  MsalBroadcastService,
  MsalService
} from '@azure/msal-angular';
import { InteractionStatus } from '@azure/msal-browser';
import {
  EMPTY,
  catchError,
  filter,
  switchMap,
  take
} from 'rxjs';
import { AccountsService } from '../_services/accounts.service';
import { environment } from '../../environments/environment';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const accounts = inject(AccountsService);
  const msal = inject(MsalService);
  const msalBroadcast = inject(MsalBroadcastService);

  const apiPrefix = `${environment.apiBaseUrl}/api/`;
  if (!req.url.startsWith(apiPrefix)) {
    return next(req);
  }

  const msalAccount =
    msal.instance.getActiveAccount() ??
    msal.instance.getAllAccounts()[0];

  if (msalAccount) {
    const tokenRequest = {
      account: msalAccount,
      scopes: environment.apiScopes
    };

    return msal.acquireTokenSilent(tokenRequest).pipe(
      catchError(() =>
        msalBroadcast.inProgress$.pipe(
          filter(status => status === InteractionStatus.None),
          take(1),
          switchMap(() => {
            msal.acquireTokenRedirect(tokenRequest).subscribe();
            return EMPTY;
          })
        )
      ),
      switchMap(result =>
        next(req.clone({
          setHeaders: {
            Authorization: `Bearer ${result.accessToken}`
          }
        }))
      )
      
    );
  }

  const localToken = accounts.currentUser()?.token;

  if (localToken) {
    return next(req.clone({
      setHeaders: {
        Authorization: `Bearer ${localToken}`
      }
    }));
  }

  return next(req);
};