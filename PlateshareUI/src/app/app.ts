import { Component } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';
import { AuthService } from './services/auth.service';
import { Router } from '@angular/router';
import {MatMenuModule} from '@angular/material/menu';
import { MatIcon } from '@angular/material/icon';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink,MatMenuModule,MatIcon],
  templateUrl: './app.html',
  styleUrl: './app.scss' 
})
export class App {
  // Expose authService to the template so the navbar can read username and isLoggedIn.
  protected readonly authService;
  protected isOpen = false;

  constructor(authService: AuthService, public router: Router) {
    this.authService = authService;
  }

  goToDashboard(){
    this.router.navigate(['/dashboard']);
  }

  toggleDropdown(){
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
      error: () => this.router.navigate(['/login'])
    });
  }
}
