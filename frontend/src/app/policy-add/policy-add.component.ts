import { Component } from '@angular/core';
import { UserService } from '../user.service';
import { Router } from '@angular/router';
import { Policy } from '../Models/HealthInsurance.models';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-policy-add',
  imports: [CommonModule,FormsModule],
  templateUrl: './policy-add.component.html',
  styleUrl: './policy-add.component.css'
})
export class PolicyAddComponent {
  policy: Policy = {
    policyId: 0,
    policyNumber: '',
    policyType: '',
    premiumAmount: 0,
    coverageAmount: 0,
    startDate: new Date(),
    endDate: new Date(),
    customerId: 0,
    customer: null!,   // set to null for now, backend will bind real customer
    claims: []         // empty array at creation
  };
constructor(private userService: UserService, private router: Router) {}

  savePolicy(): void {
    this.userService.addPolicy(this.policy).subscribe({
      next: () => {
        alert('Policy added successfully!');
        this.router.navigate(['/policy']);
      },
      error: (err) => {
        console.error(err);
        alert('Failed to add policy');
      }
    });
  }
}
