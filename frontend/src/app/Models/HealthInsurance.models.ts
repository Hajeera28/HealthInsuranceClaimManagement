export interface Claim {
  claimId: number;
  claimDate: Date;
  submittedDate: Date;
  settlementDate?: Date;
  claimAmount: number;
  status: string;
  documentPath?: Uint8Array;
  isDeleted?: boolean;
  customerPolicyId: number;
  customerPolicy?: CustomerPolicy;               
  claimOfficerId: number;
  claimOfficer?: ClaimOfficer;   
  claimHospitals?: ClaimHospital[]; 
}

export interface ClaimOfficer {
  claimOfficerId: number;
  officerName: string;
  email: string;
  phoneNumber: string;
  department: string;
  isDeleted?: boolean;
  claims: Claim[];   
}

export interface Customer {
  customerId: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  address: string;
  dateOfBirth?: Date;
  imageUrl?: Uint8Array;
  isDeleted?: boolean;
  customerPolicies?: CustomerPolicy[]; 
}

export interface CustomerPolicy {
  customerPolicyId: number;
  customerId: number;
  policyId: number;
  purchaseDate: Date;
  expiryDate: Date;
  isActive: boolean;
  isDeleted?: boolean;
  policy?: Policy;
  customer?: Customer;
}

export interface Notification {
  notificationId: number;
  title: string;
  message: string;
  createdDate: Date;
  isRead: boolean;
  customerId?: number;
  claimId?: number;
}

export interface Hospital {
  hospitalId: number;
  hospitalName: string;
  address: string;
  contactNumber: string;
  imageUrl?: Uint8Array;
  isDeleted?: boolean;
  userId?: number;
  user?: User;
  claimHospitals?: ClaimHospital[]; 
}

export interface Policy {
  policyId: number;
  policyNumber: string;
  policyType: string;
  premiumAmount: number;
  coverageAmount: number;
  startDate: Date;
  endDate: Date;
  isDeleted?: boolean;
  customerId?: number;
  customer?: Customer;   
  claims?: Claim[];     
} 

export interface User {
  userId: number;
  username: string;
  passwordHash: string;
  role: string;
  isDeleted?: boolean;
  customerId?: number;
  customer?: Customer;           
  claimOfficerId?: number;
  claimOfficer?: ClaimOfficer;   
}

export interface ClaimHospital {
  claimId: number;
  claim: Claim;
  hospitalId: number;
  hospital: Hospital;
}
