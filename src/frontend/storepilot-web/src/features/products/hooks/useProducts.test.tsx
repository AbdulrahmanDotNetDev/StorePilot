import { act, renderHook, waitFor } from '@testing-library/react'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import { getProducts } from '../api/productsApi'
import type {
  GetProductsParams,
  PagedResult,
  ProductListItem,
} from '../types/products'
import { useProducts } from './useProducts'

vi.mock('../api/productsApi', () => ({
  getProducts: vi.fn(),
}))

const mockedGetProducts = vi.mocked(getProducts)

const result: PagedResult<ProductListItem> = {
  items: [
    {
      id: 1,
      name: 'محبس',
      salePrice: 50,
      unitId: 1,
      unitName: 'قطعة',
      groupId: 1,
      groupName: 'نواكل',
      isActive: true,
    },
  ],
  pageNumber: 1,
  pageSize: 10,
  totalCount: 1,
  totalPages: 1,
  hasPreviousPage: false,
  hasNextPage: false,
}

describe('useProducts', () => {
  beforeEach(() => {
    vi.resetAllMocks()
  })

  it('loads products successfully', async () => {
    mockedGetProducts.mockResolvedValue(result)

    const { result: hookResult } = renderHook(() => useProducts())

    expect(hookResult.current.isLoading).toBe(true)

    await waitFor(() => {
      expect(hookResult.current.isLoading).toBe(false)
    })

    expect(hookResult.current.data).toEqual(result)
    expect(hookResult.current.error).toBeNull()
    expect(mockedGetProducts).toHaveBeenCalledTimes(1)
  })

  it('exposes an error and retries successfully', async () => {
    mockedGetProducts
      .mockRejectedValueOnce(new Error('Network error'))
      .mockResolvedValueOnce(result)

    const { result: hookResult } = renderHook(() => useProducts())

    await waitFor(() => {
      expect(hookResult.current.error).toBe('Network error')
    })

    act(() => {
      hookResult.current.retry()
    })

    await waitFor(() => {
      expect(hookResult.current.data).toEqual(result)
    })

    expect(hookResult.current.error).toBeNull()
    expect(mockedGetProducts).toHaveBeenCalledTimes(2)
  })

  it('aborts the previous request when parameters change', () => {
    const signals: AbortSignal[] = []

    mockedGetProducts.mockImplementation((_params, signal) => {
      if (signal) signals.push(signal)

      return new Promise<PagedResult<ProductListItem>>(() => {})
    })

    const initialParams: GetProductsParams = {
      search: 'محبس',
      pageNumber: 1,
      pageSize: 10,
    }

    const { rerender } = renderHook(
      ({ params }: { params: GetProductsParams }) => useProducts(params),
      {
        initialProps: { params: initialParams },
      },
    )

    expect(signals).toHaveLength(1)
    expect(signals[0].aborted).toBe(false)

    rerender({
      params: {
        ...initialParams,
        search: 'ماسورة',
      },
    })

    expect(signals).toHaveLength(2)
    expect(signals[0].aborted).toBe(true)
    expect(signals[1].aborted).toBe(false)
  })
})
