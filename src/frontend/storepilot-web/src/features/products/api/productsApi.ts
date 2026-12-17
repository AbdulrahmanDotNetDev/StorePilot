import { get, post, put } from '../../../shared/api/apiClient'

import type {
  CreateProductRequest,
  GetProductsParams,
  PagedResult,
  Product,
  ProductListItem,
  ReferenceDataItem,
  SetProductStatusRequest,
  UpdateProductRequest,
} from '../types/products'

export function getProducts(
  params: GetProductsParams = {},
  signal?: AbortSignal,
): Promise<PagedResult<ProductListItem>> {
  const query = new URLSearchParams()

  if (params.search) query.set('search', params.search)

  if (params.groupId !== undefined) {
    query.set('groupId', String(params.groupId))
  }

  if (params.isActive !== undefined) {
    query.set('isActive', String(params.isActive))
  }

  if (params.pageNumber !== undefined) {
    query.set('pageNumber', String(params.pageNumber))
  }

  if (params.pageSize !== undefined) {
    query.set('pageSize', String(params.pageSize))
  }

  const queryString = query.toString()

  return get(
    `/products${queryString ? `?${queryString}` : ''}`,
    signal,
  )
}

export function getProduct(
  id: number,
  signal?: AbortSignal,
): Promise<Product> {
  return get(`/products/${id}`, signal)
}

export function createProduct(
  data: CreateProductRequest,
): Promise<Product> {
  return post('/products', data)
}

export function updateProduct(
  id: number,
  data: UpdateProductRequest,
): Promise<Product> {
  return put(`/products/${id}`, data)
}

export function setProductStatus(
  id: number,
  data: SetProductStatusRequest,
): Promise<Product> {
  return put(`/products/${id}/status`, data)
}

export function getUnits(
  signal?: AbortSignal,
): Promise<ReferenceDataItem[]> {
  return get('/units', signal)
}

export function getGroups(
  signal?: AbortSignal,
): Promise<ReferenceDataItem[]> {
  return get('/groups', signal)
}
