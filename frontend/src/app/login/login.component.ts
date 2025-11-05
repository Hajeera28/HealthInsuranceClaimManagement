import { Component } from '@angular/core';
import { AuthService } from '../auth.service';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  form: FormGroup;
  error = '';

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  )
   {
    this.form = this.fb.group({
      username: ['', Validators.required],
      passwordHash: ['', Validators.required] 
    });
  }

  submit() {
    if (this.form.invalid) return;

    const { username, passwordHash } = this.form.value;
    console.log('Login payload:', { username, passwordHash });

    this.auth.login(username, passwordHash).subscribe({
      next: (response) => {
        console.log('Login response:', response);
        // Role-based redirection
        const role = this.auth.getCurrentUserRole();
        console.log('Current role:', role);
        if (role === 'Admin') this.router.navigate(['/user']);
        else if (role === 'Customer') this.router.navigate(['/customer']);
        else if (role === 'ClaimOfficer') this.router.navigate(['/claimofficer']);
        else if (role === 'Hospital') this.router.navigate(['/hospital-dashboard']);
        else this.router.navigate(['/']); // fallback
      },
      error: (err) => {
        console.error('Login error:', err);
        this.error = err?.error || err?.message || 'Login failed';
      }
    });
  }

  goToRegister() {
  this.router.navigate(['/register']);}
}
