import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { AccountsService } from '../_services/accounts.service';
import { TitleCasePipe } from '@angular/common';
//import { BsDropdownModule } from 'ngx-bootstrap/dropdown';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { ToastrService } from '@openng/ngx-toastr';
import { MsalService } from '@azure/msal-angular';
import { environment } from '../../environments/environment';
@Component({
    selector: 'app-nav',
    imports: [FormsModule, RouterLink, RouterLinkActive, TitleCasePipe],
    templateUrl: './nav.component.html',
    changeDetection: ChangeDetectionStrategy.Eager,
    styleUrl: './nav.component.css'
})
export class NavComponent {
  accountService = inject(AccountsService);
  private router = inject(Router);
  private toastr = inject(ToastrService);
  private msalService = inject(MsalService);
  model: any = {};
  profileMenuOpen = false;
  login(form: NgForm){
    this.accountService.login(this.model).subscribe({
      next: (user) => {
        form.resetForm();
        this.model = {};
        this.router.navigateByUrl('/home')

      },
      error: error => this.toastr.error(error.error)
    
    });
  }
  logout(): void {
  const account =
    this.msalService.instance.getActiveAccount() ??
    this.msalService.instance.getAllAccounts()[0];

  this.accountService.logout(); // Clears the existing local-login state.

  if (account) {
    this.msalService.logoutRedirect({
      account,
      postLogoutRedirectUri: environment.msal.redirectUri
    });
    return;
  }

  this.router.navigateByUrl('/');
}
  

toggleProfileMenu() {
  this.profileMenuOpen = !this.profileMenuOpen;
}

closeProfileMenu() {
  this.profileMenuOpen = false;
}

loginWithMicrosoft(): void {
  this.msalService.loginRedirect({
    scopes: environment.apiScopes
  });
}

get isSignedIn(): boolean {
  return !!this.accountService.currentUser() ||
    this.accountService.isMicrosoftUser();
}
}
 
