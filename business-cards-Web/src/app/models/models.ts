export interface BusinessCard {
  id?: number;
  fullName: string;
  email?: string;
  phone?: string;
  address?: string;
  gender?: string;
  age?: number | null;
  profilePictureUrl?: string | null; 
  isVIP?: boolean;
  tags?: string[];
}
