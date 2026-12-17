
export interface Claim {
  id: string;
  claimNumber: string;
  claimType: string;
  status: string;

  incidentDate: string;
  reportedDate: string;

  incidentDescription: string;
  incidentLocation?: string;

  estimatedReserve: number;
  amountPaid: number;
  outstandingLiability: number;
  currencyCode: string;

  claimant: {
    id: string;
    fullName: string;
    email: string;
    phoneNumber?: string;
  };

  policy: {
    id: string;
    policyNumber: string;
    coverageType: string;
    coverageLimit: number;
    deductible: number;
  };

  adjuster?: {
    id: string;
    employeeId: string;
    fullName: string;
  };

  repairer?: {
    id: string;
    name: string;
    contactPerson?: string;
  };
}
