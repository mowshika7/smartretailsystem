
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  email = '';
  password = '';
  errorMessage = '';
  isLoading = false;

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  login(): void {
    this.errorMessage = '';

    if (!this.email.trim() || !this.password) {
      this.errorMessage = 'Please enter email and password.';
      return;
    }

    this.isLoading = true;

    this.authService.login({
      email: this.email.trim(),
      password: this.password
    }).subscribe({
      next: (response) => {
        this.isLoading = false;

        if (response.role !== 'Admin') {
          this.authService.logout();
          this.errorMessage = 'Access denied. Admin login only.';
          return;
        }

        this.router.navigate(['/admin']);
      },

      error: (error) => {
        this.isLoading = false;

        if (error.status === 400 || error.status === 401) {
          this.errorMessage = 'Incorrect email or password. Please try again.';
        } else if (error.status === 0) {
          this.errorMessage = 'Cannot connect to server. Please check whether the API is running.';
        } else {
          this.errorMessage = error.error?.message ||
            'Login failed. Please try again.';
        }
      }
    });
  }
}
