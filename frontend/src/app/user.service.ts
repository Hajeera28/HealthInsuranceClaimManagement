import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, Subject, tap, map } from 'rxjs';
import { User, Customer, Policy, Claim, Hospital, ClaimOfficer } from './Models/HealthInsurance.models';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private base = 'http://localhost:5158/api';

  constructor(private http: HttpClient) { }


  getAll(): Observable<User[]> {
    return this.http.get<User[]>(`${this.base}/User`);
  }

  getById(id: number): Observable<User> {
    return this.http.get<User>(`${this.base}/User/${id}`);
  }

  add(user: Partial<User>): Observable<User> {
    return this.http.post<User>(`${this.base}/User`, user);
  }

  update(user: User): Observable<User> {
    return this.http.put<User>(`${this.base}/User/${user.userId}`, user);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.base}/User/${id}`);
  }


  getCustomers(): Observable<Customer[]> {
    return this.http.get<Customer[]>(`${this.base}/Customer`);
  }

  getCustomerByUsername(username: string): Observable<Customer> {
    return this.http.get<Customer>(`${this.base}/Customer/username/${username}`);
  }

 
  getPolicies(): Observable<Policy[]> {
    return this.http.get<Policy[]>(`${this.base}/Policy`);
  }

  getPolicyById(id: number): Observable<Policy> {
    return this.http.get<Policy>(`${this.base}/Policy/${id}`);
  }

  addPolicy(policy: Policy) {
    return this.http.post<Policy>(`${this.base}/Policy`, policy);
  }

  updatePolicy(policy: Partial<Policy>): Observable<Policy> {
    return this.http.put<Policy>(`${this.base}/Policy/${policy.policyId}`, policy);
  }

  deletePolicy(id: number): Observable<any> {
    return this.http.delete(`${this.base}/Policy/${id}`);
  }

 
  getClaims(): Observable<Claim[]> {
    return this.http.get<Claim[]>(`${this.base}/Claim`);
  }


  getHospitals(): Observable<Hospital[]> {
    return this.http.get<Hospital[]>(`${this.base}/Hospital`);
  }

  
  getClaimOfficers(): Observable<ClaimOfficer[]> {
    return this.http.get<ClaimOfficer[]>(`${this.base}/ClaimOfficer`);
  }

  deleteCustomer(id: number): Observable<any> {
    return this.http.delete(`${this.base}/Customer/${id}`);
  }

  private customerAddedSource = new Subject<Customer>();
  customerAdded$ = this.customerAddedSource.asObservable();

  notifyCustomerAdded(customer: Customer) {
    this.customerAddedSource.next(customer);
  }

  addCustomer(user: Partial<Customer>): Observable<Customer> {
    return this.http.post<Customer>(`${this.base}/Customer`, user)
      .pipe(
        tap((customer) => this.notifyCustomerAdded(customer))
      );
  }

  addHospital(hospital: Partial<Hospital>): Observable<Hospital> {
    return this.http.post<Hospital>(`${this.base}/Hospital`, hospital);
  }

  addHospitalWithFile(formData: FormData): Observable<Hospital> {
    return this.http.post<Hospital>(`${this.base}/Hospital`, formData);
  }

  deleteHospital(id: number): Observable<any> {
    return this.http.delete(`${this.base}/Hospital/${id}`);
  }

  updateCustomer(customer: Partial<Customer>): Observable<Customer> {
    return this.http.put<Customer>(`${this.base}/Customer/${customer.customerId}`, customer);
  }

  updateCustomerWithFile(customerId: number, formData: FormData): Observable<Customer> {
    return this.http.put<Customer>(`${this.base}/Customer/${customerId}`, formData);
  }

  assignPolicyToCustomer(policyId: number, customerId: number): Observable<any> {
    return this.http.post(`${this.base}/Policy/${policyId}/assign/${customerId}`, {});
  }

  purchasePolicy(policyId: number, customerId: number): Observable<Policy> {
    return this.http.post<Policy>(`${this.base}/Policy/purchase/${policyId}/customer/${customerId}`, {});
  }

  getCustomerPolicies(customerId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/CustomerPolicy/customer/${customerId}`);
  }

  deactivatePolicy(customerPolicyId: number): Observable<any> {
    return this.http.post(`${this.base}/CustomerPolicy/${customerPolicyId}/deactivate`, {});
  }

  isCustomerPolicyActive(customerId: number, policyId: number): Observable<boolean> {
    return this.getCustomerPolicies(customerId).pipe(
      map(customerPolicies => customerPolicies.some(cp => cp.policy.policyId === policyId && cp.isActive))
    );
  }

  addClaim(claim: Partial<Claim>): Observable<Claim> {
    return this.http.post<Claim>(`${this.base}/Claim`, claim);
  }

  getHospitalClaims(hospitalId: number): Observable<Claim[]> {
    return this.http.get<Claim[]>(`${this.base}/Claim/hospital/${hospitalId}`);
  }

  getHospitalById(id: number): Observable<Hospital> {
    return this.http.get<Hospital>(`${this.base}/Hospital/${id}`);
  }

  updateHospital(hospital: Partial<Hospital>): Observable<Hospital> {
    return this.http.put<Hospital>(`${this.base}/Hospital/${hospital.hospitalId}`, hospital);
  }

  
  getCustomerNotifications(customerId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/Notification/customer/${customerId}`);
  }

  markNotificationAsRead(notificationId: number): Observable<any> {
    return this.http.patch(`${this.base}/Notification/${notificationId}/read`, {});
  }

  
  getCustomerDashboard(customerId: number): Observable<any> {
    return this.http.get<any>(`${this.base}/CustomerDashboard/${customerId}`);
  }

  getCustomerClaims(customerId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/CustomerDashboard/${customerId}/claims`);
  }

}
