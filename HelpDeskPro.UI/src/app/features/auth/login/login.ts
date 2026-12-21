import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../../../core/services/auth';
@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-login',
  standalone: true,
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  username = '';
  password = '';

  showPassword = false;
  loading = false;
  errorMessage = '';

  constructor(
    private auth: Auth,
    private router: Router
  ) { }

  onLogin(): void {
    this.errorMessage = '';

    if (!this.username.trim() || !this.password) {
      this.errorMessage = 'Please enter your username and password.';
      return;
    }

    this.loading = true;

    this.auth.login(this.username.trim(), this.password).subscribe({
      next: () => {
        this.loading = false;

        const role = this.auth.getRole()?.toLowerCase();

        if (role === 'admin') {
          this.router.navigate(['/admin']);
        } else if (role === 'agent') {
          this.router.navigate(['/agent']);
        } else if (role === 'employee') {
          this.router.navigate(['/employee']);
        } else {
          this.auth.logout();
          this.errorMessage = 'Unable to identify your account role. Please contact the administrator.';
        }
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage =
          error.error?.message || 'Invalid username or password.';
      }
    });
  
  }
}
  
