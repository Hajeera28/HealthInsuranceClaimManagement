import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Claim, Customer, Hospital, Policy, User } from '../Models/HealthInsurance.models';
import { UserService } from '../user.service';
import { AuthService } from '../auth.service';


@Component({
  selector: 'app-user',
  imports: [RouterModule, FormsModule, CommonModule],
  templateUrl: './user.component.html',
  styleUrl: './user.component.css'
})
export class UserComponent implements OnInit {
  users: User[] = [];
  loading = false;
  error = '';
  currentUser: any;

  stats = { customers: 0, policies: 0, claims: 0, hospitals: 0, users: 0 };

  constructor(
    private userService: UserService,
    public auth: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    this.currentUser = this.auth.getCurrentUser();
    this.load();
    this.loadStats();
  }

  load() {
    this.loading = true;
    this.userService.getAll().subscribe({
      next: (u) => ((this.users = u), (this.loading = false)),
      error: () => ((this.error = 'Could not load users'), (this.loading = false))
    });
  }

loadStats(): void {
  if (this.isAdmin()) {
    this.userService.getCustomers().subscribe((data: Customer[]) => {
      this.stats.customers = data?.length || 0;
    });
    this.userService.getPolicies().subscribe((data: Policy[]) => {
      this.stats.policies = data?.length || 0;
    });
    this.userService.getClaims().subscribe({
      next: (data: Claim[]) => {
        this.stats.claims = data?.length || 0;
      },
      error: (err) => {
        console.error('Claims API error:', err);
        this.stats.claims = 0;
      }
    });
    this.userService.getHospitals().subscribe((data: Hospital[]) => {
      this.stats.hospitals = data?.length || 0;
    });
    this.userService.getAll().subscribe((data: User[]) => {
      this.stats.users = data?.length || 0;
    });
  }
}


  isAdmin(): boolean {
    return this.auth.isAdmin();
  }

  navigate(route: string): void {
    this.router.navigate([route]);
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }

  delete(id: number) {
    if (!confirm('Delete user?')) return;
    this.userService.delete(id).subscribe({
      next: () => this.load(),
      error: () => alert('Delete failed')
    });
  }
}
