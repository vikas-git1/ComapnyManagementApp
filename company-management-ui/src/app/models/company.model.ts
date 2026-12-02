
export interface Company {
  id: number;
  name: string;
  mainAddress: string;
  saleAddress: string;
  pinCode: string;
  contactNumber: string;
  email: string;
  logoUrl: string | null;
  backgroundImageUrl: string | null;
}

export type CompanyPayload = Omit<Company, 'id'>;
