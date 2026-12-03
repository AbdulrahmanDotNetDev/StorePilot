import { useCallback, useEffect, useState } from 'react'

import { getPeople } from '../api/peopleApi'

import type {
  GetPeopleParams,
  PagedResult,
  PersonListItem,
} from '../types/people'

interface UsePeopleResult {
  data: PagedResult<PersonListItem> | null
  isLoading: boolean
  error: string | null
  retry: () => void
}

interface PeopleState {
  requestKey: string | null
  data: PagedResult<PersonListItem> | null
  error: string | null
}

export function usePeople(
    params: GetPeopleParams = {},
): UsePeopleResult {
  const {
    search,
    roleFilter,
    isRoleActive,
    pageNumber,
    pageSize,
  } = params

  const [state, setState] = useState<PeopleState>({
    requestKey: null,
    data: null,
    error: null,
  })

  const [retryCount, setRetryCount] = useState(0)

  const retry = useCallback(() => {
    setRetryCount((current) => current + 1)
  }, [])

  const requestKey = JSON.stringify([
    search,
    roleFilter,
    isRoleActive,
    pageNumber,
    pageSize,
    retryCount,
  ])

  useEffect(() => {
    const controller = new AbortController()

    getPeople(
      {
        search,
        roleFilter,
        isRoleActive,
        pageNumber,
        pageSize,
      },
      controller.signal,
    )
      .then((result) => {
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

    return () => {
      controller.abort()
    }
  }, [
    search,
    roleFilter,
    isRoleActive,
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
