import { Component, OnInit } from '@angular/core';
import { Hospital } from '../Models/HealthInsurance.models';
import { UserService } from '../user.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-hospital',
  imports: [CommonModule],
  templateUrl: './hospital.component.html',
  styleUrl: './hospital.component.css'
})
export class HospitalComponent implements OnInit {
  hospitals: Hospital[] = [];
  loading = true;
  error = '';

  constructor(private userService: UserService, private router: Router) {}

  ngOnInit(): void {
    this.loadHospitals();
  }

  loadHospitals(): void {
    this.userService.getHospitals().subscribe({
      next: (data: Hospital[]) => {
        this.hospitals = data;
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.error = 'Failed to load hospitals';
        this.loading = false;
      }
    });
  }

  addHospital(): void {
    this.router.navigate(['/hospital-add']);
  }

  goBack(): void {
    this.router.navigate(['/user']);
  }

  getImageUrl(imageData: Uint8Array): string {
    if (!imageData) return '';
    const blob = new Blob([imageData as any], { type: 'image/jpeg' });
    return URL.createObjectURL(blob);
  }

  deleteHospital(id: number): void {
    if (confirm('Are you sure you want to delete this hospital?')) {
      this.userService.deleteHospital(id).subscribe({
        next: () => {
          this.hospitals = this.hospitals.filter(h => h.hospitalId !== id);
          alert('Hospital deleted successfully');
        },
        error: (err) => {
          console.error(err);
          alert('Failed to delete hospital: ' + (err.error || err.message));
        }
      });
    }
  }
}
