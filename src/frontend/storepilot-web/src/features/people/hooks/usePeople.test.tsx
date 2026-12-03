import { act, renderHook, waitFor } from '@testing-library/react'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import { getPeople } from '../api/peopleApi'
import type {
  GetPeopleParams,
  PagedResult,
  PersonListItem,
} from '../types/people'
import { usePeople } from './usePeople'

vi.mock('../api/peopleApi', () => ({
  getPeople: vi.fn(),
}))

const mockedGetPeople = vi.mocked(getPeople)

const people: PagedResult<PersonListItem> = {
  items: [
    {
      id: 1,
      name: 'أحمد محمد',
      phone: '01000000000',
      customer: { isActive: true },
      supplier: null,
    },
  ],
  pageNumber: 1,
  pageSize: 10,
  totalCount: 1,
  totalPages: 1,
  hasPreviousPage: false,
  hasNextPage: false,
}

describe('usePeople', () => {
  beforeEach(() => {
    vi.resetAllMocks()
  })

  it('loads people successfully', async () => {
    mockedGetPeople.mockResolvedValue(people)

    const { result } = renderHook(() => usePeople())

    expect(result.current.isLoading).toBe(true)
    expect(result.current.data).toBeNull()

    await waitFor(() => {
      expect(result.current.isLoading).toBe(false)
    })

    expect(result.current.data).toEqual(people)
    expect(result.current.error).toBeNull()
    expect(mockedGetPeople).toHaveBeenCalledTimes(1)
  })

  it('exposes an error and retries successfully', async () => {
    mockedGetPeople
      .mockRejectedValueOnce(new Error('Network error'))
      .mockResolvedValueOnce(people)

    const { result } = renderHook(() => usePeople())

    await waitFor(() => {
      expect(result.current.error).toBe('Network error')
    })

    act(() => {
      result.current.retry()
    })

    await waitFor(() => {
      expect(result.current.data).toEqual(people)
    })

    expect(result.current.error).toBeNull()
    expect(mockedGetPeople).toHaveBeenCalledTimes(2)
  })

  it('aborts the previous request when parameters change', async () => {
    const signals: AbortSignal[] = []

    mockedGetPeople.mockImplementation((_params, signal) => {
      if (signal) signals.push(signal)

      return new Promise<PagedResult<PersonListItem>>(() => {})
    })

    const initialParams: GetPeopleParams = {
      search: 'أحمد',
      pageNumber: 1,
      pageSize: 10,
    }

    const { rerender } = renderHook(
      ({ params }: { params: GetPeopleParams }) => usePeople(params),
      {
        initialProps: { params: initialParams },
      },
    )

    expect(signals).toHaveLength(1)
    expect(signals[0].aborted).toBe(false)

    rerender({
      params: {
        ...initialParams,
        search: 'محمد',
      },
    })

    expect(signals).toHaveLength(2)
    expect(signals[0].aborted).toBe(true)
    expect(signals[1].aborted).toBe(false)

    expect(mockedGetPeople).toHaveBeenLastCalledWith(
      {
        search: 'محمد',
        roleFilter: undefined,
        isRoleActive: undefined,
        pageNumber: 1,
        pageSize: 10,
      },
      expect.any(AbortSignal),
    )
  })

  it('aborts the request when the hook unmounts', () => {
    let requestSignal: AbortSignal | undefined

    mockedGetPeople.mockImplementation((_params, signal) => {
      requestSignal = signal

      return new Promise<PagedResult<PersonListItem>>(() => {})
    })

    const { unmount } = renderHook(() => usePeople())

    expect(requestSignal?.aborted).toBe(false)

    unmount()

    expect(requestSignal?.aborted).toBe(true)
  })
})
