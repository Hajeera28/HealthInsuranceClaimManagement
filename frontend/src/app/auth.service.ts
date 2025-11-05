import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { User } from './Models/HealthInsurance.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private base = "http://localhost:5158/api/Token"; 

  constructor(private http: HttpClient) { }

 login(username: string, passwordHash: string): Observable<{ token: string; username: string; role: string }> {
  console.log('AuthService login called with:', { username, passwordHash });
  return this.http.post<{ token: string; username: string; role: string }>(
    `${this.base}/login`, 
    { username, passwordHash }
  ).pipe(
    tap((resp) => {
      console.log('Login response received:', resp);
      if (resp?.token) {
        localStorage.setItem('jwt_token', resp.token);
        localStorage.setItem('current_user', JSON.stringify({
          username: resp.username,
          role: resp.role
        }));
        console.log('Token and user stored successfully');
      }
    })
  );
}

register(username: string, passwordHash: string, role?: string): Observable<any> {
  return this.http.post(`${this.base}/register`, { username, passwordHash, role });
}

registerWithRole(endpoint: string, payload: any): Observable<any> {
  return this.http.post(`${this.base}/${endpoint}`, payload);
}

  logout(): void {
    localStorage.removeItem('jwt_token');
    localStorage.removeItem('current_user');
  }


  isTokenExpired(): boolean {
    const token = this.getToken();
    if (!token) return true;
    
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload.exp * 1000 < Date.now();
    } catch {
      return true;
    }
  }

 
  getToken(): string | null {
    return localStorage.getItem('jwt_token');
  }


  getCurrentUser(): User | null {
    const v = localStorage.getItem('current_user');
    return v ? JSON.parse(v) : null;
  }

  
  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  
getCurrentUserRole(): string | null {
  const user = this.getCurrentUser();
  return user?.role ?? null; // <- correct for string roles
}

  
  isAdmin(): boolean {
    return this.getCurrentUserRole() === 'Admin';
  }

  isCustomer(): boolean {
    return this.getCurrentUserRole() === 'Customer';
  }

  isClaimOfficer(): boolean {
    return this.getCurrentUserRole() === 'ClaimOfficer';
  }

  isHospital(): boolean {
    return this.getCurrentUserRole() === 'Hospital';
  }


}
