import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { UserService } from '../user.service';
import { Hospital } from '../Models/HealthInsurance.models';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-hospital-add',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './hospital-add.component.html',
  styleUrl: './hospital-add.component.css'
})
export class HospitalAddComponent {
  hospitalForm: FormGroup;
  loading = false;
  error = '';
  selectedFile: File | null = null;

  constructor(
    private fb: FormBuilder,
    private userService: UserService,
    private router: Router
  ) {
    this.hospitalForm = this.fb.group({
      hospitalName: ['', Validators.required],
      address: ['', Validators.required],
      contactNumber: ['', Validators.required]
    });
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
    }
  }

  onSubmit(): void {
    if (this.hospitalForm.invalid) return;

    this.loading = true;
    const formData = new FormData();
    
    // Add form fields
    formData.append('hospitalName', this.hospitalForm.get('hospitalName')?.value);
    formData.append('address', this.hospitalForm.get('address')?.value);
    formData.append('contactNumber', this.hospitalForm.get('contactNumber')?.value);
    
    // Add file if selected
    if (this.selectedFile) {
      formData.append('imageFile', this.selectedFile);
    }

    this.userService.addHospitalWithFile(formData).subscribe({
      next: () => {
        this.loading = false;
        this.router.navigate(['/hospital']);
      },
      error: (err) => {
        console.error(err);
        this.error = 'Failed to add hospital';
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/hospital']);
  }
}
