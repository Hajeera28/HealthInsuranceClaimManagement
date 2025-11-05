import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Claim } from './Models/HealthInsurance.models';

@Injectable({
  providedIn: 'root'
})
export class ClaimofficerService {

  private base = 'http://localhost:5158/api';

  constructor(private http: HttpClient) { }

  
  getClaims(): Observable<Claim[]> {
    return this.http.get<Claim[]>(`${this.base}/Claim`);
  }

  updateClaimStatus(claimId: number, status: string): Observable<Claim> {
    return this.http.patch<Claim>(`${this.base}/Claim/${claimId}/status`, { status });
  }

  getClaimsByOfficer(claimOfficerId: number): Observable<Claim[]> {
    return this.http.get<Claim[]>(`${this.base}/Claim/officer/${claimOfficerId}`);
  }

  getClaimOfficers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/ClaimOfficer`);
  }

  getClaimDocument(claimId: number): Observable<Blob> {
    return this.http.get(`${this.base}/Claim/${claimId}/document`, { responseType: 'blob' });
  }
}