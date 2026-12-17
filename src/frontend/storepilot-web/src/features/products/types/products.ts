export interface ReferenceDataItem {
  id: number
  name: string
}

export interface ProductListItem {
  id: number
  name: string
  salePrice: number
  unitId: number
  unitName: string
  groupId: number
  groupName: string
  isActive: boolean
}

export interface Product {
  id: number
  name: string
  salePrice: number
  purchasePrice: number
  unitId: number
  unitName: string
  groupId: number
  groupName: string
  createdAt: string
  isActive: boolean
  notes: string | null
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

export interface GetProductsParams {
  search?: string
  groupId?: number
  isActive?: boolean
  pageNumber?: number
  pageSize?: number
}

export interface CreateProductRequest {
  name: string
  salePrice: number
  purchasePrice: number
  unitId: number
  groupId: number
  notes: string | null
}

export interface UpdateProductRequest {
  name: string
  salePrice: number
  purchasePrice: number
  groupId: number
  notes: string | null
}

export interface SetProductStatusRequest {
  isActive: boolean
}
