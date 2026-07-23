import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { signal } from '@angular/core';
import { confirmPasswordValidation, PasswordValidation } from '../../shared/validators/validators';

@Component({
  selector: 'app-register',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  // Reactive form with username and password fields, both required.
  protected readonly registerForm = new FormGroup({
    username: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(3), Validators.maxLength(20), Validators.pattern(/^[a-zA-Z0-9_-]+$/)] }),
    email:new FormControl('',{nonNullable:true,validators:[Validators.required,Validators.email]}),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(10), PasswordValidation] }),
    confirmPassword: new FormControl('', {nonNullable: true, validators: Validators.required})
  }, {validators: confirmPasswordValidation});

  // Holds an error message to display when the API returns an error.
  protected readonly errorMessage = signal<string | null>(null);
  protected isSubmitted = false;

  constructor(
    private readonly authService: AuthService,
    private readonly router: Router
  ) {}

  get username(): FormControl {
    return this.registerForm.get('username') as FormControl;
  }

  get email() : FormControl{
    return this.registerForm.get('email') as FormControl;
  }

  get password(): FormControl {
    return this.registerForm.get('password') as FormControl;
  }

  get confirmPassword(): FormControl {
    return this.registerForm.get('confirmPassword') as FormControl;
  }

  protected onSubmit(): void {
    this.isSubmitted = true;

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const { username,email, password } = this.registerForm.getRawValue();

    // Call the API, then navigate to /dashboard on success.
    this.authService.register(username,email, password).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err) => { 
        this.errorMessage.set(err?.error?.error ?? "A apărut o eroare. Încearcă din nou");
      }
    });
  }
}
