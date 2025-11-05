import { Component, OnInit } from '@angular/core';
import { Customer } from '../Models/HealthInsurance.models';
import { CustomerService } from '../customer.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { UserService } from '../user.service';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-customer-profile',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './customer-profile.component.html',
  styleUrl: './customer-profile.component.css'
})
export class CustomerProfileComponent implements OnInit {
  customer: Customer | null = null;
  loading = true;
  error = '';
  isEditing = false;
  customerForm: FormGroup;
  saving = false;
  selectedFile: File | null = null;
  imagePreview: string | null = null;

  constructor(
    private service: CustomerService,
    private router: Router,
    private fb: FormBuilder,
    private userService: UserService,
    private auth: AuthService
  ) {
   
    this.customerForm = this.fb.group({
      fullName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', Validators.required],
      address: ['', Validators.required],
      dateOfBirth: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadCustomer();
  }

  loadCustomer(): void {
    this.loading = true;
    const currentUser = this.auth.getCurrentUser();
    
    if (!currentUser?.username) {
      this.error = 'User not logged in';
      this.loading = false;
      return;
    }
    
    this.userService.getCustomerByUsername(currentUser.username).subscribe({
      next: (customer) => {
        this.customer = customer;
        if (this.customer) {
          this.populateForm();
        }
        this.loading = false;
      },
      error: () => {
        this.error = 'Failed to load customer profile';
        this.loading = false;
      }
    });
  }

  populateForm(): void {
    if (this.customer) {
      const dateOfBirth = this.customer.dateOfBirth
        ? new Date(this.customer.dateOfBirth).toISOString().split('T')[0]
        : '';
      
      this.customerForm.patchValue({
        fullName: this.customer.fullName || '',
        email: this.customer.email || '',
        phoneNumber: this.customer.phoneNumber || '',
        address: this.customer.address || '',
        dateOfBirth: dateOfBirth
      });
      
     
      if (this.customer.imageUrl) {
        this.imagePreview = `data:image/jpeg;base64,${this.customer.imageUrl}`;
      }
    }
  }

  enableEdit(): void {
    this.isEditing = true;
  }

  cancelEdit(): void {
    this.isEditing = false;
    this.populateForm();
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      
      
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.imagePreview = e.target.result;
      };
      reader.readAsDataURL(file);
    }
  }

  saveProfile(): void {
    if (this.customerForm.invalid || !this.customer) return;

    this.saving = true;

    const formData = new FormData();
    formData.append('fullName', this.customerForm.get('fullName')?.value || '');
    formData.append('email', this.customerForm.get('email')?.value || '');
    formData.append('phoneNumber', this.customerForm.get('phoneNumber')?.value || '');
    formData.append('address', this.customerForm.get('address')?.value || '');
    formData.append('dateOfBirth', this.customerForm.get('dateOfBirth')?.value || '');
    
    if (this.selectedFile) {
      formData.append('imageFile', this.selectedFile);
    }

    console.log('Sending FormData:', formData);
    this.userService.updateCustomerWithFile(this.customer.customerId, formData).subscribe({
      next: (data) => {
        this.customer = data;
        this.isEditing = false;
        this.saving = false;
        this.selectedFile = null;
        
        if (data.imageUrl) {
          this.imagePreview = `data:image/jpeg;base64,${data.imageUrl}`;
        }
        alert('Profile updated successfully!');
       
        setTimeout(() => {
          window.location.reload();
        }, 1000);
      },
      error: (err) => {
        console.error('Update failed:', err);
        this.saving = false;
        alert('Failed to update profile');
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/customer']);
  }

  getImageUrl(): string {
    if (this.imagePreview) {
      return this.imagePreview;
    }
    if (this.customer?.imageUrl) {
      return `data:image/jpeg;base64,${this.customer.imageUrl}`;
    }
    return '';
  }
}
