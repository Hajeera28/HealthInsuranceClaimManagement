import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../auth.service';
import { Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-register',
  imports: [CommonModule,FormsModule,ReactiveFormsModule,RouterModule],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {
  form: FormGroup;
  error = '';
  success = '';
  selectedRole = 'Customer';

  constructor(private fb: FormBuilder, private auth: AuthService, private router: Router) {
    this.form = this.fb.group({
      username: ['', Validators.required],
      passwordHash: ['', Validators.required],
      confirmPassword: ['', Validators.required],
      role: ['Customer'],
      // Customer fields
      email: [''],
      phoneNumber: [''],
      address: [''],
      dateOfBirth: [''],
      // Hospital fields
      contactNumber: [''],
      // Claim Officer fields - no additional fields needed
    }, { validators: this.passwordMatchValidator });
    this.updateValidators();
  }

  onRoleChange() {
    this.selectedRole = this.form.get('role')?.value;
    this.updateValidators();
  }

  passwordMatchValidator(form: any) {
    const password = form.get('passwordHash');
    const confirmPassword = form.get('confirmPassword');
    return password && confirmPassword && password.value === confirmPassword.value ? null : { passwordMismatch: true };
  }

  updateValidators() {
    // Clear all validators first
    Object.keys(this.form.controls).forEach(key => {
      if (key !== 'username' && key !== 'passwordHash' && key !== 'confirmPassword' && key !== 'role') {
        this.form.get(key)?.clearValidators();
        this.form.get(key)?.setValue('');
      }
    });

    // Add validators based on role
    if (this.selectedRole === 'Customer') {
      this.form.get('email')?.setValidators([Validators.required, Validators.email]);
      this.form.get('phoneNumber')?.setValidators([Validators.required]);
    } else if (this.selectedRole === 'ClaimOfficer') {
      this.form.get('email')?.setValidators([Validators.required, Validators.email]);
    }

    // Update form validation
    this.form.updateValueAndValidity();
  }

  submit() {
    if (this.form.invalid) return;

    const formData = this.form.value;
    let endpoint = '';
    if (this.form.hasError('passwordMismatch')) {
      this.error = 'Password and confirm password do not match';
      return;
    }

    let payload: any = {
      username: formData.username,
      passwordHash: formData.passwordHash,
      confirmPassword: formData.confirmPassword
    };

    if (this.selectedRole === 'Customer') {
      endpoint = 'register/customer';
      payload = {
        ...payload,
        email: formData.email,
        phoneNumber: formData.phoneNumber,
        address: formData.address,
        dateOfBirth: formData.dateOfBirth || null
      };
    } else if (this.selectedRole === 'Hospital') {
      endpoint = 'register/hospital';
      payload = {
        ...payload,
        address: formData.address,
        contactNumber: formData.contactNumber
      };
    } else if (this.selectedRole === 'ClaimOfficer') {
      endpoint = 'register/claimofficer';
      payload = {
        ...payload,
        email: formData.email,
        phoneNumber: formData.phoneNumber
      };
    }

    this.auth.registerWithRole(endpoint, payload).subscribe({
      next: (resp) => {
        this.success = resp.message || 'Registration successful';
        setTimeout(() => this.router.navigate(['/login']), 1500);
      },
      error: (err) => {
        this.error = err?.error || 'Registration failed';
      }
    });
  }
}
