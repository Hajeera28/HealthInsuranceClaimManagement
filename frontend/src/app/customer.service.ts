import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Claim, Customer, Policy } from './Models/HealthInsurance.models';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {

  private base = 'http://localhost:5158/api/Customer';

  constructor(private http: HttpClient) { }

  getAll(): Observable<Customer[]> {
    return this.http.get<Customer[]>(this.base);
  }

  getById(id: number): Observable<Customer> {
    return this.http.get<Customer>(`${this.base}/${id}`);
  }

  add(customer: Customer): Observable<Customer> {
    return this.http.post<Customer>(this.base, customer);
  }

  update(id: number, customer: Customer): Observable<Customer> {
    return this.http.put<Customer>(`${this.base}/${id}`, customer);
  }

  delete(id: number): Observable<Customer> {
    return this.http.delete<Customer>(`${this.base}/${id}`);
  }

  getCurrentCustomer(): Observable<Customer> {
    return this.http.get<Customer>(`${this.base}/current`);
  }

  
  getCustomerClaims(): Observable<Claim[]> {
    return this.http.get<Claim[]>(`http://localhost:5158/api/Claim/customer`);
  }

  
  getAvailablePolicies(): Observable<Policy[]> {
    return this.http.get<Policy[]>(`http://localhost:5158/api/Policy`);
  }
}
