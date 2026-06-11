import { Component, inject, signal } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { AccountService } from "../../core/services/account.service";
import { Router, RouterLink, RouterLinkActive } from "@angular/router";
import { ToastService } from "../../core/services/toast-service.service";


@Component({
  selector: "app-nav",
  standalone: true,
  imports: [FormsModule,RouterLink,RouterLinkActive],
  templateUrl: "./nav.component.html",
  styleUrl: "./nav.component.css",
})
export class NavComponent {
  protected accountService = inject(AccountService);
  private router = inject(Router);
  private toast = inject(ToastService);
  protected creds: any = {}
  

  login() {
    this.accountService.login(this.creds).subscribe({
      next: () => {
        this.router.navigateByUrl('/members');
        this.creds = {};
        this.toast.success('Logged in successfully!');
      },
      error: error => {
        this.toast.error(error.error);
      }
    });
  }

  logout() {
    this.accountService.logout();
    this.router.navigateByUrl('/');
    this.toast.info('Logged out successfully!');
  }
}
