import { Routes } from '@angular/router';
import { LoginComponent } from './login/login.component';
import { UserComponent } from './user/user.component';
import { CustomerComponent } from './customer/customer.component';
import { RegisterComponent } from './register/register.component';
import { ClaimofficerComponent } from './claimofficer/claimofficer.component';
import { CustomerListComponent } from './customer-list/customer-list.component';
import { Policy } from './Models/HealthInsurance.models';
import { PolicyAddComponent } from './policy-add/policy-add.component';
import { PolicyEditComponent } from './policy-edit/policy-edit.component';

import { AuthGuard } from './guards/auth.guard';
import { RoleGuard } from './guards/role.guard';
import { PolicyComponent } from './policy/policy.component';
import { UserListComponent } from './user-list/user-list.component';
import { HospitalComponent } from './hospital/hospital.component';
import { HospitalAddComponent } from './hospital-add/hospital-add.component';
import { ClaimComponent } from './claim/claim.component';
import { CustomerProfileComponent } from './customer-profile/customer-profile.component';
import { HospitalDashboardComponent } from './hospital-dashboard/hospital-dashboard.component';
import { ClaimHistoryComponent } from './claim-history/claim-history.component';
import { HospitalClaimHistoryComponent } from './hospital-claim-history/hospital-claim-history.component';

export const routes: Routes = [
    { path: '', redirectTo: 'login', pathMatch: 'full' },
    { path: 'login', component: LoginComponent },
    { path: 'register', component: RegisterComponent },

    {
        path: 'user',
        component: UserComponent,
        canActivate: [AuthGuard, RoleGuard],
        data: { roles: ['Admin'] }
    },

    {
        path: 'customer',
        component: CustomerComponent,
        canActivate: [AuthGuard, RoleGuard],
        data: { roles: ['Customer','Admin'] }
    },
    {
        path: 'claimofficer',
        component: ClaimofficerComponent,
        canActivate: [AuthGuard, RoleGuard],
        data: { roles: ['ClaimOfficer'] }
    },

    {
          path: 'customer-list',
        component: CustomerListComponent,
        canActivate: [AuthGuard, RoleGuard],
        data: { roles: ['Admin'] }
    },
    {
          path: 'policy',
        component: PolicyComponent,
        canActivate: [AuthGuard, RoleGuard],
        data: { roles: ['Admin','Customer'] }
    },
    {
          path: 'user-list',
        component: UserListComponent,
        canActivate: [AuthGuard, RoleGuard],
        data: { roles: ['Admin'] }
    },
  
 {
  path: 'policy-add',
  component: PolicyAddComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Admin'] }
},
 {
  path: 'policy-edit/:id',
  component: PolicyEditComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Admin'] }
},
 {
  path: 'hospital',
  component: HospitalComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Admin'] }
},
 {
  path: 'hospital-add',
  component: HospitalAddComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Admin'] }
},
 {
  path: 'claim',
  component: ClaimComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Admin', 'Hospital', 'ClaimOfficer'] }
},
 {
  path: 'customer-profile',
  component: CustomerProfileComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Customer'] }
},
 {
  path: 'hospital-dashboard',
  component: HospitalDashboardComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Hospital'] }
},
 {
  path: 'claim-history',
  component: ClaimHistoryComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Customer'] }
},
 {
  path: 'hospital-claim-history',
  component: HospitalClaimHistoryComponent,
  canActivate: [AuthGuard, RoleGuard],
  data: { roles: ['Hospital'] }
},
{ path: '**', redirectTo: 'login' }

];
