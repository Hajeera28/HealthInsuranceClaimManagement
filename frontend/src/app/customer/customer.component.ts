import { Component, OnInit, OnDestroy } from '@angular/core';
import { Claim, Customer, Policy } from '../Models/HealthInsurance.models';
import { CustomerService } from '../customer.service';
import { CommonModule } from '@angular/common';
import { Router, NavigationEnd } from '@angular/router';
import { AuthService } from '../auth.service';
import { UserService } from '../user.service';
import { Subscription, filter } from 'rxjs';

@Component({
  selector: 'app-customer',
  imports: [CommonModule],
  templateUrl: './customer.component.html',
  styleUrls: ['./customer.component.css']   
})
export class CustomerComponent implements OnInit, OnDestroy {
  customer: Customer | null = null;
  claims: Claim[] = [];
  availablePolicies: Policy[] = [];
  notifications: any[] = [];

  loadingCustomer = false;
  loadingClaims = false;
  loadingPolicies = false;

  error = '';
  showNotifications = false;
  showCustomerMenu = false;
  selectedPolicy: any = null;
  private routerSubscription: Subscription = new Subscription();

  constructor(
    private service: CustomerService,
    private router: Router,
    private auth: AuthService,
    private userService: UserService
  ) {}

  ngOnInit(): void {
    this.loadAllData();
    
    
    this.routerSubscription = this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe((event: NavigationEnd) => {
        if (event.url === '/customer') {
          setTimeout(() => this.loadAllData(), 100);
        }
      });
    
   
    setInterval(() => {
      this.fetchClaims();
      this.fetchNotifications();
    }, 30000);
  }

  ngOnDestroy(): void {
    this.routerSubscription.unsubscribe();
  }

  loadAllData(): void {
    this.error = '';
    this.fetchCustomer(); 
    this.fetchAvailablePolicies();
    this.fetchNotifications();
  }

  fetchCustomer() {
    this.loadingCustomer = true;
    const currentUser = this.auth.getCurrentUser();
    
    if (!currentUser?.username) {
      this.loadingCustomer = false;
      return;
    }
    
    this.userService.getCustomerByUsername(currentUser.username).subscribe({
      next: (foundCustomer) => {
        if (foundCustomer) {
          this.userService.getCustomerDashboard(foundCustomer.customerId).subscribe({
            next: (customerData) => {
              this.customer = customerData;
              this.fetchCustomerClaims(foundCustomer.customerId);
              this.loadingCustomer = false;
            },
            error: (err) => {
              this.customer = foundCustomer;
              this.loadingCustomer = false;
            }
          });
        } else {
          this.loadingCustomer = false;
        }
      },
      error: (err) => {
        this.loadingCustomer = false;
      }
    });
  }

  fetchCustomerClaims(customerId: number) {
    this.loadingClaims = true;
    this.userService.getCustomerClaims(customerId).subscribe({
      next: (data) => {
        this.claims = data;
        console.log('Customer claims loaded:', this.claims);
        this.loadingClaims = false;
      },
      error: (err) => {
        console.log('Claims not available:', err);
        this.claims = [];
        this.loadingClaims = false;
      }
    });
  }

  fetchClaims() {
    // Legacy method - now calls fetchCustomerClaims if customer is available
    if (this.customer) {
      this.fetchCustomerClaims(this.customer.customerId);
    }
  }

  fetchAvailablePolicies() {
    this.loadingPolicies = true;
    this.userService.getPolicies().subscribe({
      next: data => this.availablePolicies = data,
      error: err => {
        console.log('Available policies not loaded');
        this.availablePolicies = [];
      },
      complete: () => this.loadingPolicies = false
    });
  }

  navigateToProfile(): void {
    this.router.navigate(['/customer-profile']);
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }

  purchasePolicy(): void {
    this.router.navigate(['/policy']);
  }

  navigateToClaimHistory(): void {
    this.router.navigate(['/claim-history']);
  }

  refreshData(): void {
    this.loadAllData();
  }



  getTotalCoverage(): number {
    return this.customer?.customerPolicies?.reduce((sum, cp) => sum + (cp.policy?.coverageAmount || 0), 0) || 0;
  }

  getApprovedClaims(): number {
    return this.claims?.filter(c => c.status === 'Approved').length || 0;
  }

  getCustomerImageUrl(): string {
    // Images are excluded from API response to prevent 431 errors
    // Return empty string to show default avatar
    return '';
  }

  fetchNotifications(): void {
    if (this.customer) {
      this.userService.getCustomerNotifications(this.customer.customerId).subscribe({
        next: (data) => {
          this.notifications = data;
        },
        error: (err) => {
          this.notifications = [];
        }
      });
    }
  }

  toggleNotifications(): void {
    this.showNotifications = !this.showNotifications;
  }

  toggleCustomerMenu(): void {
    this.showCustomerMenu = !this.showCustomerMenu;
  }

  markAsRead(notificationId: number): void {
    this.userService.markNotificationAsRead(notificationId).subscribe({
      next: () => {
        const notification = this.notifications.find(n => n.notificationId === notificationId);
        if (notification) {
          notification.isRead = true;
        }
      },
      error: (err) => console.log('Failed to mark notification as read')
    });
  }

  getUnreadCount(): number {
    return this.notifications.filter(n => !n.isRead).length;
  }

  getStatusClass(cp: any): string {
    if (!cp.isActive) return 'text-danger';
    const now = new Date();
    const expiry = new Date(cp.expiryDate);
    const daysUntilExpiry = Math.ceil((expiry.getTime() - now.getTime()) / (1000 * 60 * 60 * 24));
    
    if (daysUntilExpiry <= 30) return 'text-warning';
    return 'text-success';
  }

  getStatusText(cp: any): string {
    if (!cp.isActive) return 'Inactive';
    const now = new Date();
    const expiry = new Date(cp.expiryDate);
    const daysUntilExpiry = Math.ceil((expiry.getTime() - now.getTime()) / (1000 * 60 * 60 * 24));
    
    if (daysUntilExpiry <= 0) return 'Expired';
    if (daysUntilExpiry <= 30) return 'Expiring Soon';
    return 'Active';
  }

  calculateMonthsPaid(cp: any): number {
    const purchaseDate = new Date(cp.purchaseDate);
    const now = new Date();
    return Math.max(0, 
      (now.getFullYear() - purchaseDate.getFullYear()) * 12 + 
      (now.getMonth() - purchaseDate.getMonth()) + 1
    );
  }

  getTotalPremiumPaid(cp: any): number {
    return this.calculateMonthsPaid(cp) * (cp.policy?.premiumAmount || 0);
  }

  getClaimedAmount(cp: any): number {
    return this.claims
      .filter(c => c.customerPolicyId === cp.customerPolicyId && c.status === 'Approved')
      .reduce((sum, c) => sum + c.claimAmount, 0);
  }

  getRemainingCoverage(cp: any): number {
    return (cp.policy?.coverageAmount || 0) - this.getClaimedAmount(cp);
  }

  selectPolicy(cp: any): void {
    this.selectedPolicy = this.selectedPolicy?.customerPolicyId === cp.customerPolicyId ? null : cp;
  }
}
