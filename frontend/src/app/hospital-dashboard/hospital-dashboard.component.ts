import { Component, OnInit } from '@angular/core';
import { Claim, Hospital } from '../Models/HealthInsurance.models';
import { UserService } from '../user.service';
import { HospitalService } from '../hospital.service';
import { AuthService } from '../auth.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-hospital-dashboard',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './hospital-dashboard.component.html',
  styleUrl: './hospital-dashboard.component.css'
})
export class HospitalDashboardComponent implements OnInit {
  hospital: Hospital | null = null;
  claims: Claim[] = [];
  claimOfficers: any[] = [];
  loading = false;
  error = '';
  showClaimForm = false;
  showProfile = false;
  claimForm: FormGroup;
  profileForm: FormGroup;
  selectedFile: File | null = null;
  selectedImageFile: File | null = null;
  showHospitalMenu = false;

  constructor(
    private userService: UserService,
    private hospitalService: HospitalService,
    private auth: AuthService,
    private router: Router,
    private fb: FormBuilder
  ) {
    this.claimForm = this.fb.group({
      claimAmount: ['', [Validators.required, Validators.min(1)]],
      customerPolicyId: ['', Validators.required],
      claimOfficerId: ['', Validators.required]
    });

    this.profileForm = this.fb.group({
      hospitalName: ['', Validators.required],
      address: ['', Validators.required],
      contactNumber: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadHospitalData();
    this.loadClaimOfficers();
  }

  loadHospitalData(): void {
    const currentUser = this.auth.getCurrentUser();
    this.hospitalService.getHospitals().subscribe({
      next: (hospitals) => {
        this.hospital = hospitals.find(h => h.hospitalName?.toLowerCase().includes(currentUser?.username?.toLowerCase() || '')) || hospitals[0] || null;
        if (this.hospital) {
          this.profileForm.patchValue({
            hospitalName: this.hospital.hospitalName,
            address: this.hospital.address,
            contactNumber: this.hospital.contactNumber
          });
          // Load claims after hospital data is loaded
          this.loadClaims();
        }
      },
      error: (err: any) => {
        this.error = 'Failed to load hospital data';
      }
    });
  }

  loadClaims(): void {
    if (!this.hospital) {
      this.loadHospitalData();
      return;
    }
    
    this.loading = true;
    this.hospitalService.getClaimsByHospital(this.hospital.hospitalId).subscribe({
      next: (claims) => {
        this.claims = claims;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load claims';
        this.loading = false;
      }
    });
  }

  showAddClaimForm(): void {
    this.showClaimForm = true;
    this.loadClaimOfficers();
  }

  loadClaimOfficers(): void {
    this.userService.getClaimOfficers().subscribe({
      next: (officers) => {
        this.claimOfficers = officers;
      },
      error: (err) => {
        console.error('Failed to load claim officers:', err);
      }
    });
  }

  hideClaimForm(): void {
    this.showClaimForm = false;
    this.claimForm.reset();
    this.selectedFile = null;
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
    }
  }

  onImageSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.selectedImageFile = file;
    }
  }

  submitClaim(): void {
    if (this.claimForm.invalid || !this.selectedFile || !this.hospital) {
      this.markFormGroupTouched(this.claimForm);
      this.error = 'Please fill all required fields and upload a document';
      return;
    }

    const formData = new FormData();
    formData.append('claimAmount', this.claimForm.value.claimAmount);
    formData.append('customerPolicyId', this.claimForm.value.customerPolicyId);
    formData.append('hospitalId', this.hospital.hospitalId.toString());
    formData.append('claimOfficerId', this.claimForm.value.claimOfficerId);

    if (this.selectedFile) {
      formData.append('documentFile', this.selectedFile);
    }

    this.loading = true;
    this.error = '';
    
    this.hospitalService.addClaim(formData).subscribe({
      next: (response) => {
        alert('Claim submitted successfully!');
        this.hideClaimForm();
        this.loadClaims();
        this.loading = false;
      },
      error: (err) => {
        console.error('Claim submission error:', err);
        if (err.status === 401) {
          this.error = 'Unauthorized. Please login again.';
          this.logout();
        } else if (err.status === 400) {
          this.error = 'Invalid data. Please check your input.';
        } else {
          this.error = 'Failed to submit claim. Please try again.';
        }
        this.loading = false;
      }
    });
  }

  showHospitalProfile(): void {
    this.showProfile = true;
    this.showClaimForm = false;
    this.showHospitalMenu = false;
  }

  hideProfile(): void {
    this.showProfile = false;
    this.selectedImageFile = null;
    this.showHospitalMenu = false;
  }

  toggleHospitalMenu(): void {
    this.showHospitalMenu = !this.showHospitalMenu;
  }

  updateProfile(): void {
    if (this.profileForm.invalid) {
      this.markFormGroupTouched(this.profileForm);
      this.error = 'Please fill all required fields correctly';
      return;
    }

    if (!this.hospital) {
      this.error = 'Hospital data not loaded';
      return;
    }

    const formData = new FormData();
    formData.append('hospitalName', this.profileForm.value.hospitalName);
    formData.append('address', this.profileForm.value.address);
    formData.append('contactNumber', this.profileForm.value.contactNumber);
    
    if (this.selectedImageFile) {
      formData.append('imageFile', this.selectedImageFile);
    }

    this.loading = true;
    this.error = '';
    
    this.hospitalService.updateHospitalWithFile(this.hospital.hospitalId, formData).subscribe({
      next: (response) => {
        alert('Profile updated successfully!');
        this.hospital = response;
        this.hideProfile();
        this.loading = false;
        // Reload hospital data to refresh image in navbar
        this.loadHospitalData();
      },
      error: (err) => {
        console.error('Profile update error:', err);
        if (err.status === 401) {
          this.error = 'Unauthorized. Please login again.';
          this.logout();
        } else if (err.status === 400) {
          this.error = 'Invalid data. Please check your input.';
        } else {
          this.error = 'Failed to update profile. Please try again.';
        }
        this.loading = false;
      }
    });
  }

  markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  getApprovedClaims(): number {
    return this.claims.filter(claim => claim.status === 'Approved').length;
  }

  getPendingClaims(): number {
    return this.claims.filter(claim => 
      claim.status === 'Submitted' || 
      claim.status === 'Under Review' || 
      claim.status === 'Pending'
    ).length;
  }

  getTotalClaimAmount(): number {
    return this.claims.reduce((total, claim) => total + (claim.claimAmount || 0), 0);
  }

  getHospitalImageUrl(): string | null {
    if (this.hospital?.imageUrl) {
      if (typeof this.hospital.imageUrl === 'string') {
        return this.hospital.imageUrl;
      } else if (this.hospital.imageUrl instanceof Uint8Array) {
        const base64String = btoa(String.fromCharCode(...this.hospital.imageUrl));
        return `data:image/jpeg;base64,${base64String}`;
      }
    }
    return null;
  }

  navigateToClaimHistory(): void {
    this.router.navigate(['/hospital-claim-history']);
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
