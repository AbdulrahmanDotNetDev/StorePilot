export type PersonRoleFilter = 'All' | 'Customers'

export interface PersonRoleSummary {
  isActive: boolean
}

export interface PersonRole {
  isActive: boolean
  createdAtUtc: string
}

export interface PersonListItem {
  id: number
  name: string
  phone: string | null
  customer: PersonRoleSummary | null
}

export interface Person {
  id: number
  name: string
  phone: string | null
  address: string | null
  createdAtUtc: string
  notes: string | null
  customer: PersonRole | null
}

export interface PagedResult<T> {
  items: T[]
  pageNumber: number
  pageSize: number
  totalCount: number
  totalPages: number
  hasPreviousPage: boolean
  hasNextPage: boolean
}

export interface CreatePersonRequest {
  name: string
  phone: string | null
  address: string | null
  notes: string | null
  isCustomer: boolean
}

export interface UpdatePersonRequest {
  name: string
  phone: string | null
  address: string | null
  notes: string | null
}

export interface SetPersonRolesRequest {
  isCustomer: boolean
}

export interface GetPeopleParams {
  search?: string
  roleFilter?: PersonRoleFilter
  isRoleActive?: boolean
  pageNumber?: number
  pageSize?: number
}
