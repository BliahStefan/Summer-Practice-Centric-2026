import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { PasswordValidation } from '../../shared/validators/validators';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent implements OnInit, OnDestroy {
  // Reactive form with email and password fields, both required.
  protected readonly loginForm = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(10), PasswordValidation] })
  });

  carouselImages: string[] = [
    'https://images.unsplash.com/photo-1476224203421-9ac39bcb3327?q=80&w=1200&auto=format&fit=crop',
    'https://images.unsplash.com/photo-1499028344343-cd173ffc68a9?q=80&w=1200&auto=format&fit=crop',
    'https://images.unsplash.com/photo-1504674900247-0877df9cc836?q=80&w=1200&auto=format&fit=crop',
    'https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?q=80&w=1200&auto=format&fit=crop',
    'https://images.unsplash.com/photo-1482049016688-2d3e1b311543?q=80&w=1200&auto=format&fit=crop'
  ];

  currentImageIndex = signal(0);
  private carouselInterval: any;

  // Holds an error message to display when the API returns an error.
  protected readonly errorMessage = signal<string | null>(null);

  constructor(
    private readonly authService: AuthService,
    private readonly router: Router
  ) {
    if(this.authService.isLoggedIn()){
      this.router.navigate(['/dashboard']);
    }
  }

  startCarousel() {
    this.carouselInterval = setInterval( () => {
      this.currentImageIndex.update(i => (i + 1) % this.carouselImages.length);
    }, 4000);
  }

  ngOnDestroy(): void {
    if(this.carouselInterval)
      clearInterval(this.carouselInterval);
  }

  ngOnInit(): void {
    this.startCarousel();
  }

  get email(): FormControl {
    return this.loginForm.get('email') as FormControl;
  }

  get password(): FormControl {
    return this.loginForm.get('password') as FormControl;
  }

  protected onSubmit(): void {
    if (this.loginForm.invalid) {
      return;
    }

    const { email, password } = this.loginForm.getRawValue();

    // Call the API, then navigate to /recipes on success.
    this.authService.login(email, password).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err) => {
         this.errorMessage.set(err?.error?.error ?? "A apărut o eroare. Încearcă din nou.");
      }
    });
  }
}
