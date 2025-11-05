import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Claim, Customer } from '../Models/HealthInsurance.models';
import { CustomerService } from '../customer.service';
import { AuthService } from '../auth.service';
import { UserService } from '../user.service';

@Component({
  selector: 'app-claim-history',
  imports: [CommonModule],
  templateUrl: './claim-history.component.html',
  styleUrl: './claim-history.component.css'
})
export class ClaimHistoryComponent implements OnInit {
  customer: Customer | null = null;
  claims: Claim[] = [];
  loading = false;
  error = '';

  constructor(
    private router: Router,
    private auth: AuthService,
    private userService: UserService
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.error = '';
    
    const currentUser = this.auth.getCurrentUser();
    
    if (!currentUser?.username) {
      this.error = 'User not logged in';
      this.loading = false;
      return;
    }
    
    
    this.userService.getCustomerByUsername(currentUser.username).subscribe({
      next: (customer) => {
        if (customer) {
          this.customer = customer;
          
        
          this.userService.getCustomerClaims(customer.customerId).subscribe({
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
          this.error = 'Customer not found';
          this.loading = false;
        }
      },
      error: (err) => {
        this.error = 'Failed to load customer data';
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
    this.router.navigate(['/customer']);
  }

  navigateToProfile(): void {
    this.router.navigate(['/customer-profile']);
  }

  purchasePolicy(): void {
    this.router.navigate(['/policy']);
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
