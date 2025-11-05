import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Claim, Hospital } from '../Models/HealthInsurance.models';
import { HospitalService } from '../hospital.service';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-hospital-claim-history',
  imports: [CommonModule],
  templateUrl: './hospital-claim-history.component.html',
  styleUrl: './hospital-claim-history.component.css'
})
export class HospitalClaimHistoryComponent implements OnInit {
  hospital: Hospital | null = null;
  claims: Claim[] = [];
  loading = false;
  error = '';

  constructor(
    private router: Router,
    private auth: AuthService,
    private hospitalService: HospitalService
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.error = '';
    
    
    const currentUser = this.auth.getCurrentUser();
    this.hospitalService.getHospitals().subscribe({
      next: (hospitals) => {
        this.hospital = hospitals.find(h => h.hospitalName?.toLowerCase().includes(currentUser?.username?.toLowerCase() || '')) || hospitals[0] || null;
        
        if (this.hospital) {
          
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
        } else {
          this.error = 'Hospital data not found';
          this.loading = false;
        }
      },
      error: (err) => {
        this.error = 'Failed to load hospital data';
        this.loading = false;
      }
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

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'approved':
        return 'status-approved';
      case 'rejected':
        return 'status-rejected';
      case 'submitted':
        return 'status-submitted';
      case 'under review':
        return 'status-under-review';
      default:
        return 'status-pending';
    }
  }

  navigateToDashboard(): void {
    this.router.navigate(['/hospital-dashboard']);
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
