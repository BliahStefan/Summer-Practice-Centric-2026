import { Component, OnInit } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';
import { AuthService } from './services/auth.service';
import {
  Router,
  NavigationStart,
  NavigationEnd,
  NavigationError,
  NavigationCancel,
} from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatIcon } from '@angular/material/icon';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, MatMenuModule, MatIcon],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App implements OnInit {
  // Expose authService to the template so the navbar can read username and isLoggedIn.
  protected readonly authService;
  protected isOpen = false;

  constructor(
    authService: AuthService,
    public router: Router,
  ) {
    this.authService = authService;
  }

  ngOnInit() {
    this.router.events
      .pipe(
        filter(
          (event) =>
            event instanceof NavigationStart
        ),
      )
      .subscribe((event) => {
        if (event instanceof NavigationStart) {
          this.isOpen = false;
        }
      });
  }

  goToDashboardOrLogin() {
    if(this.authService.isLoggedIn())
      this.router.navigate(['/dashboard']);
    else
      this.router.navigate(['/login']);
  }

  toggleDropdown() {
    this.isOpen = !this.isOpen;
  }
  closeDropdown(): void {
    this.isOpen = false;
  }
  // Called when the user clicks the Logout button in the navbar.
  protected logout(): void {
    this.isOpen = false;
    this.authService.logout().subscribe({
      next: () => this.router.navigate(['/login']),
      // Even if the API call fails, clear the local token and redirect.
      error: () => this.router.navigate(['/login']),
    });
  }
}
