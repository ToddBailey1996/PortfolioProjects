import { CanActivateFn } from '@angular/router';
import { AccountsService } from '../_services/accounts.service';
import { inject } from '@angular/core';
import { ToastrService } from '@openng/ngx-toastr';
import { MsalService } from '@azure/msal-angular';
export const authGuard: CanActivateFn = (route, state) => {
  const accountService = inject(AccountsService);
  const toastr = inject(ToastrService);
  const msalService = inject(MsalService);
  if(accountService.currentUser() || accountService.isMicrosoftUser() || msalService.instance.getActiveAccount()){
    return true;
  } else{
    toastr.error('You shall not pass!');
    return false;
  }
 
};
