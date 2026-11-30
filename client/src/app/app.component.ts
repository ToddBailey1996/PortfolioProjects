import { Component, OnInit, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { NavComponent } from "./nav/nav.component";
import { AccountsService } from './_services/accounts.service';
import { MsalService } from '@azure/msal-angular';


@Component({
    selector: 'app-root',
    templateUrl: './app.component.html',
    styleUrl: './app.component.css',
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [RouterOutlet, NavComponent]
})
export class AppComponent implements OnInit{
  title(title: any) {
    throw new Error('Method not implemented.');
  }
  
  
  private accountService = inject(AccountsService);
 private msal = inject(MsalService);
  ngOnInit(): void {
    this.msal.handleRedirectObservable().subscribe({
    next: result => {
      const account =
        result?.account ??
        this.msal.instance.getActiveAccount() ??
        this.msal.instance.getAllAccounts()[0];

      if (account) {
        this.msal.instance.setActiveAccount(account);
      }
      this.accountService.isMicrosoftUser.set(!!account);
    },
    error: error => console.error('Microsoft sign-in failed', error)
  });
    this.setCurrentUser();
    
  }
  setCurrentUser(){
    const userString = localStorage.getItem('user');
    if(!userString) return;
    const user = JSON.parse(userString);
    this.accountService.currentUser.set(user);
  }

}
