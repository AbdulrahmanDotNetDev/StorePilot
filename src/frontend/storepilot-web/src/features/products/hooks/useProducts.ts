import { useCallback, useEffect, useState } from 'react'

import { getProducts } from '../api/productsApi'

import type {
  GetProductsParams,
  PagedResult,
  ProductListItem,
} from '../types/products'

interface ProductsState {
  requestKey: string | null
  data: PagedResult<ProductListItem> | null
  error: string | null
}

interface UseProductsResult {
  data: PagedResult<ProductListItem> | null
  isLoading: boolean
  error: string | null
  retry: () => void
}

export function useProducts(
  params: GetProductsParams = {},
): UseProductsResult {
  const {
    name: search,
    groupId,
    isActive,
    pageNumber,
    pageSize,
  } = params

  const [state, setState] = useState<ProductsState>({
    requestKey: null,
    data: null,
    error: null,
  })

  const [retryCount, setRetryCount] = useState(0)

  const retry = useCallback(() => {
    setRetryCount(current => current + 1)
  }, [])

  const requestKey = JSON.stringify([
    search,
    groupId,
    isActive,
    pageNumber,
    pageSize,
    retryCount,
  ])

  useEffect(() => {
    const controller = new AbortController()

    getProducts(
      {
        name: search,
        groupId,
        isActive,
        pageNumber,
        pageSize,
      },
      controller.signal,
    )
      .then(result => {
        if (!controller.signal.aborted) {
          setState({
            requestKey,
            data: result,
            error: null,
          })
        }
      })
      .catch((error: unknown) => {
        if (!controller.signal.aborted) {
          setState({
            requestKey,
            data: null,
            error:
              error instanceof Error
                ? error.message
                : 'خطأ غير متوقع.',
          })
        }
      })

    return () => controller.abort()
  }, [
    search,
    groupId,
    isActive,
    pageNumber,
    pageSize,
    retryCount,
    requestKey,
  ])

  const isCurrentRequest = state.requestKey === requestKey

  return {
    data: isCurrentRequest ? state.data : null,
    isLoading: !isCurrentRequest,
    error: isCurrentRequest ? state.error : null,
    retry,
  }
}
