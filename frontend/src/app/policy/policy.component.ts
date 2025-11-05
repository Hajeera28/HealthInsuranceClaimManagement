import { Component, OnInit } from '@angular/core';
import { Policy, Customer } from '../Models/HealthInsurance.models';
import { UserService } from '../user.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-policy',
  imports: [CommonModule],
  templateUrl: './policy.component.html',
  styleUrl: './policy.component.css'
})
export class PolicyComponent implements OnInit {
  policies: Policy[] = [];
  loading = true;
  error = '';
  editingPolicyId: number | null = null;
  customerActivePolicies: number[] = []; // Track active policy IDs for current customer

  constructor(
    private userService: UserService,
    private router: Router,
    private auth: AuthService
  ) {}

  ngOnInit(): void {
    this.loadPolicies();
    if (this.isCustomer()) {
      this.loadCustomerActivePolicies();
    }
  }

  loadPolicies(): void {
    this.userService.getPolicies().subscribe({
      next: (data: Policy[]) => {
        this.policies = data;
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.error = 'Failed to load policies';
        this.loading = false;
      }
    });
  }

  enableEdit(policyId: number) {
    this.editingPolicyId = policyId;
  }

  cancelEdit() {
    this.editingPolicyId = null;
  }

  editPolicy(id: number) {
    this.router.navigate(['/policy-edit', id]);
  }

  deletePolicy(id: number): void {
    if (confirm('Are you sure you want to delete this policy?')) {
      this.userService.deletePolicy(id).subscribe({
        next: () => {
          this.policies = this.policies.filter(p => p.policyId !== id);
          if (this.editingPolicyId === id) this.editingPolicyId = null;
        },
        error: (err) => {
          console.error(err);
          alert('Failed to delete policy');
        }
      });
    }
  }

  goToAddPolicy() {
    this.router.navigate(['/policy-add']);
  }

  goBack(): void {
    if (this.isCustomer()) {
      this.router.navigate(['/customer']);
    } else {
      this.router.navigate(['/user']);
    }
  }

  isAdmin(): boolean {
    return this.auth.isAdmin();
  }

  isCustomer(): boolean {
    return this.auth.isCustomer();
  }

  purchasePolicy(policyId: number): void {
    const currentUser = this.auth.getCurrentUser();
    if (!currentUser?.username) {
      alert('Please login to purchase policy');
      return;
    }

    this.userService.getCustomerByUsername(currentUser.username).subscribe({
      next: (customer: Customer) => {
        if (!customer) {
          alert('Customer profile not found');
          return;
        }

        const selectedPolicy = this.policies.find(p => p.policyId === policyId);
        if (!selectedPolicy) {
          alert('Policy not found');
          return;
        }

        if (confirm(`Purchase ${selectedPolicy.policyType} policy for $${selectedPolicy.premiumAmount} premium?`)) {
          this.userService.purchasePolicy(policyId, customer.customerId).subscribe({
            next: (purchasedPolicy) => {
              alert('Policy purchased successfully!');
              this.loadCustomerActivePolicies(); // Refresh active policies
            },
            error: (err) => {
              console.error(err);
              if (err.error?.includes('already has this policy')) {
                alert('You already have this policy');
              } else {
                alert('Failed to purchase policy');
              }
            }
          });
        }
      },
      error: (err) => {
        console.error(err);
        alert('Failed to get customer information');
      }
    });
  }

  isPolicyActive(policyId: number): boolean {
    const currentUser = this.auth.getCurrentUser();
    if (!currentUser) return false;
    
    // This will be set by the template after checking
    return false;
  }

  loadCustomerActivePolicies(): void {
    const currentUser = this.auth.getCurrentUser();
    if (!currentUser?.username) return;

    this.userService.getCustomerByUsername(currentUser.username).subscribe({
      next: (customer: Customer) => {
        if (!customer) return;

        this.userService.getCustomerPolicies(customer.customerId).subscribe({
          next: (customerPolicies) => {
            this.customerActivePolicies = customerPolicies
              .filter(cp => cp.isActive)
              .map(cp => cp.policy.policyId);
          },
          error: () => this.customerActivePolicies = []
        });
      },
      error: () => this.customerActivePolicies = []
    });
  }

  isPolicyActiveForCurrentCustomer(policyId: number): boolean {
    return this.customerActivePolicies.includes(policyId);
  }
}
