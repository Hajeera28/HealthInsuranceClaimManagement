import { Component, OnInit } from '@angular/core';
import { Claim } from '../Models/HealthInsurance.models';
import { ClaimofficerService } from '../claimofficer.service';
import { AuthService } from '../auth.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-claimofficer',
  imports: [CommonModule],
  templateUrl: './claimofficer.component.html',
  styleUrl: './claimofficer.component.css'
})
export class ClaimofficerComponent implements OnInit {
  claims: Claim[] = [];
  loading = false;
  error = '';
  updatingClaim: number | null = null;
  currentOfficer: any = null;

  constructor(
    private service: ClaimofficerService,
    private auth: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.fetchClaims();
  }

  fetchClaims(): void {
    this.loading = true;
    this.error = '';
    
    
    const currentUser = this.auth.getCurrentUser();
    if (!currentUser?.username) {
      this.error = 'User not logged in';
      this.loading = false;
      return;
    }
    
   
    this.service.getClaimOfficers().subscribe({
      next: (officers) => {
        this.currentOfficer = officers.find(o => o.officerName === currentUser.username);
        if (this.currentOfficer) {
      
          this.service.getClaimsByOfficer(this.currentOfficer.claimOfficerId).subscribe({
            next: (data) => {
              this.claims = data;
              this.loading = false;
            },
            error: (err) => {
              this.error = 'Failed to fetch claims';
              this.loading = false;
            }
          });
        } else {
          this.error = 'Claim officer profile not found';
          this.loading = false;
        }
      },
      error: (err) => {
        this.error = 'Failed to load officer data';
        this.loading = false;
      }
    });
  }

  updateStatus(claimId: number, status: string): void {
    this.updatingClaim = claimId;
    this.error = '';
    
    this.service.updateClaimStatus(claimId, status).subscribe({
      next: () => {
        alert(`Claim ${status.toLowerCase()} successfully!`);
        this.fetchClaims();
        this.updatingClaim = null;
      },
      error: (err) => {
        this.error = `Failed to ${status.toLowerCase()} claim`;
        this.updatingClaim = null;
      }
    });
  }

  isUpdating(claimId: number): boolean {
    return this.updatingClaim === claimId;
  }

  getPendingClaims(): number {
    return this.claims.filter(claim => 
      claim.status === 'Submitted' || claim.status === 'Under Review'
    ).length;
  }

  getApprovedClaims(): number {
    return this.claims.filter(claim => claim.status === 'Approved').length;
  }

  getRejectedClaims(): number {
    return this.claims.filter(claim => claim.status === 'Rejected').length;
  }

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'approved':
        return 'status-approved';
      case 'rejected':
        return 'status-rejected';
      case 'under review':
        return 'status-under-review';
      case 'submitted':
        return 'status-submitted';
      default:
        return 'status-pending';
    }
  }

  viewDocument(claimId: number): void {
    this.service.getClaimDocument(claimId).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `claim_${claimId}_document.pdf`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        alert('Failed to download document');
      }
    });
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
