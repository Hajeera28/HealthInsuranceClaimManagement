import { Component, OnInit } from '@angular/core';
import { Customer } from '../Models/HealthInsurance.models';
import { UserService } from '../user.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-customer-list',
  imports: [CommonModule],
  templateUrl: './customer-list.component.html',
  styleUrl: './customer-list.component.css'
})
export class CustomerListComponent implements OnInit {
customers: Customer[] = [];
  loading = true;
  error = '';

  constructor(private userService: UserService, private router: Router) {}

  ngOnInit(): void {
    this.loadCustomers();
    this.userService.customerAdded$.subscribe((newCustomer: Customer) => {
    this.customers.push(newCustomer); // add the new customer to the list
  });
  }

  loadCustomers(): void {
    this.userService.getCustomers().subscribe({
      next: (data: Customer[]) => {
        this.customers = data;
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.error = 'Failed to load customers';
        this.loading = false;
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/user']);
  }

  deleteCustomer(id: number): void {
    if (confirm('Are you sure you want to delete this customer?')) {
      this.userService.deleteCustomer(id).subscribe({
        next: () => {
          this.customers = this.customers.filter(c => c.customerId !== id);
          alert('Customer deleted successfully');
        },
        error: (err) => {
          console.error(err);
          alert('Failed to delete customer: ' + (err.error || err.message));
        }
      });
    }
  }
}
