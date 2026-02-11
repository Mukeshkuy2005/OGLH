import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { getErrorMessage } from '../../../core/api/error.utils';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  isLoginMode = true;
  loginForm!: FormGroup;
  registerForm!: FormGroup;
  loading = false;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.createForms();
  }

  createForms() {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
    });

    this.registerForm = this.fb.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        Validators.pattern(/[A-Z]/),
        Validators.pattern(/[a-z]/),
        Validators.pattern(/\d/),
        Validators.pattern(/[^a-zA-Z0-9]/)
      ]],
      role: ['Student', Validators.required],
      code: ['']
    });
  }

  toggleMode() {
    this.isLoginMode = !this.isLoginMode;
    this.errorMessage = null;
  }

  onLoginSubmit() {
    if (!this.loginForm.valid) return;
    this.loading = true;
    this.errorMessage = null;
    this.authService.login(this.loginForm.value).subscribe({
      next: () => {
        const role = this.authService.getUserRole();
        this.router.navigate([role ? `/${role}/dashboard` : '/']);
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = getErrorMessage(err, 'Login failed. Check your email and password.');
      },
      complete: () => { this.loading = false; }
    });
  }

  onRegisterSubmit() {
    if (!this.registerForm.valid) return;
    this.loading = true;
    this.errorMessage = null;
    const { name, email, password, role } = this.registerForm.value;
    const roleKey = role === 'Teacher' ? 'teacher' : role === 'School' ? 'school' : 'student';
    this.authService.register({
      name,
      email,
      password,
      role: roleKey,
      school: ''
    }).subscribe({
      next: (res) => {
        if (res?.token) {
          this.authService.setToken(res.token);
          const role = res.user?.role ? String(res.user.role).toLowerCase() : '';
          this.authService.setUserRole(role);
          this.router.navigate([role ? `/${role}/dashboard` : '/']);
        } else {
          this.router.navigate(['/login']);
        }
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = getErrorMessage(err, 'Registration failed.');
      },
      complete: () => { this.loading = false; }
    });
  }
}
