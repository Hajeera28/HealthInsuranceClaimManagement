import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Hospital, Claim } from './Models/HealthInsurance.models';

@Injectable({
  providedIn: 'root'
})
export class HospitalService {
  private base = 'http://localhost:5158/api';

  constructor(private http: HttpClient) { }

  // Headers handled by interceptor
  getHospitals(): Observable<Hospital[]> {
    return this.http.get<Hospital[]>(`${this.base}/Hospital`);
  }

  getHospitalById(id: number): Observable<Hospital> {
    return this.http.get<Hospital>(`${this.base}/Hospital/${id}`);
  }

  updateHospital(hospitalId: number, hospitalData: any): Observable<Hospital> {
    return this.http.put<Hospital>(`${this.base}/Hospital/${hospitalId}`, hospitalData);
  }

  updateHospitalWithFile(hospitalId: number, formData: FormData): Observable<Hospital> {
    return this.http.put<Hospital>(`${this.base}/Hospital/${hospitalId}`, formData);
  }

  addClaim(claimData: FormData): Observable<Claim> {
    return this.http.post<Claim>(`${this.base}/Claim`, claimData);
  }

  getClaims(): Observable<Claim[]> {
    return this.http.get<Claim[]>(`${this.base}/Claim`);
  }

  getClaimsByHospital(hospitalId: number): Observable<Claim[]> {
    return this.http.get<Claim[]>(`${this.base}/Claim/hospital/${hospitalId}`);
  }

  getCurrentHospital(): Observable<Hospital> {
    return this.http.get<Hospital>(`${this.base}/Hospital/1`);
  }
}