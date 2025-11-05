import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Policy } from '../Models/HealthInsurance.models';
import { ActivatedRoute, Router } from '@angular/router';
import { UserService } from '../user.service';

@Component({
  selector: 'app-policy-edit',
  imports: [CommonModule,FormsModule],
  templateUrl: './policy-edit.component.html',
  styleUrl: './policy-edit.component.css'
})
export class PolicyEditComponent implements OnInit {
policyId!: number;
  policy!: Policy;
  loading = true;
  error: string = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private userService: UserService
  ) {}

  ngOnInit(): void {
    this.policyId = +this.route.snapshot.paramMap.get('id')!;
    this.loadPolicy();
  }

  loadPolicy() {
    this.userService.getPolicyById(this.policyId).subscribe({
      next: (data) => {
        this.policy = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load policy';
        console.error(err);
        this.loading = false;
      },
    });
  }

  savePolicy() {
    // Prepare payload without customerId, startDate, endDate if you don't want to update them
    const payload = {
      policyId: this.policy.policyId,
      policyNumber: this.policy.policyNumber,
      policyType: this.policy.policyType,
      premiumAmount: this.policy.premiumAmount,
      coverageAmount: this.policy.coverageAmount,
    };

    this.userService.updatePolicy(payload).subscribe({
      next: () => {
        alert('Policy updated successfully!');
        this.router.navigate(['/policy']);
      },
      error: (err) => {
        console.error(err);
        alert('Failed to update policy');
      },
    });
  }
}
