import { Component, OnInit } from '@angular/core';
import { Claim } from '../Models/HealthInsurance.models';
import { UserService } from '../user.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-claim',
  imports: [CommonModule],
  templateUrl: './claim.component.html',
  styleUrl: './claim.component.css'
})
export class ClaimComponent implements OnInit {
  claims: Claim[] = [];
  loading = true;
  error = '';

  constructor(private userService: UserService, private router: Router) {}

  ngOnInit(): void {
    this.loadClaims();
  }

  goBack(): void {
    this.router.navigate(['/user']);
  }

  loadClaims(): void {
    this.userService.getClaims().subscribe({
      next: (data: Claim[]) => {
        this.claims = data || [];
        this.loading = false;
      },
      error: (err) => {
        console.error('Claims loading error:', err);
        this.error = 'Failed to load claims';
        this.claims = [];
        this.loading = false;
      }
    });
  }
}
