// أنواع البيانات - نفس الـ DTOs في الـ API

export interface Family {
  id: string
  familyHeadName: string
  nationalId: string
  phoneNumber: string
  governorate: string
  area: string
  camp?: string
  membersCount: number
  specialCase: number
  isVerified: boolean
  registeredAt: string
  members: FamilyMember[]
}

export interface FamilyMember {
  id: string
  fullName: string
  nationalId: string
  dateOfBirth: string
  age: number
  gender: number
  isHeadOfFamily: boolean
  specialCase: number
}

export interface AidRequest {
  id: string
  familyId: string
  familyHeadName: string
  aidType: number
  notes?: string
  status: number
  rejectionReason?: string
  requestedAt: string
  monthYear: string
}

export interface AuthResponse {
  accessToken: string
  refreshToken: string
  expiresAt: string
  user: {
    id: string
    fullName: string
    nationalId: string
    role: string
  }
}

export interface ApiResponse<T> {
  success: boolean
  message: string
  data: T
  errors?: string[]
}

export interface PagedResponse<T> {
  data: T[]
  pageNumber: number
  pageSize: number
  totalCount: number
  totalPages: number
  hasPreviousPage: boolean
  hasNextPage: boolean
}

// Enums
export enum AidType {
  Food = 1,
  Medical = 2,
  Financial = 3,
  Shelter = 4,
  Clothes = 5,
  Education = 6,
  Emergency = 7,
  Water = 8,
  Electricity = 9
}

export enum RequestStatus {
  Pending = 1,
  Approved = 2,
  Rejected = 3,
  Distributed = 4
}

export enum SpecialCase {
  None = 0,
  Widow = 1,
  Disabled = 2,
  ChronicIllness = 3,
  Orphan = 4
}