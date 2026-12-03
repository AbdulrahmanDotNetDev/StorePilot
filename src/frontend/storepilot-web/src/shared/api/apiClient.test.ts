import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'

import {
  ApiError,
  get,
  postForm,
} from './apiClient'

describe('apiClient', () => {
  const mockedFetch = vi.fn()

  beforeEach(() => {
    mockedFetch.mockReset()
    vi.stubGlobal('fetch', mockedFetch)
  })

  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('returns JSON from a successful request', async () => {
    const responseData = {
      id: 1,
      name: 'أحمد محمد',
    }

    mockedFetch.mockResolvedValue(
      new Response(JSON.stringify(responseData), {
        status: 200,
        headers: {
          'Content-Type': 'application/json',
        },
      }),
    )

    const result = await get<typeof responseData>('/people/1')

    expect(result).toEqual(responseData)

    expect(mockedFetch).toHaveBeenCalledWith(
      '/api/people/1',
      expect.objectContaining({
        method: 'GET',
        headers: expect.any(Headers),
      }),
    )
  })

  it('throws ApiError with the server error message', async () => {
    mockedFetch.mockResolvedValue(
      new Response(
        JSON.stringify({
          title: 'Validation error',
          detail: 'اسم الشخص مطلوب.',
        }),
        {
          status: 400,
          headers: {
            'Content-Type': 'application/problem+json',
          },
        },
      ),
    )

    await expect(get('/people')).rejects.toMatchObject({
      name: 'ApiError',
      status: 400,
      message: 'اسم الشخص مطلوب.',
    })

    await expect(get('/people')).rejects.toBeInstanceOf(ApiError)
  })

  it.each([204, 205])(
    'handles status %s without trying to read JSON',
    async status => {
      mockedFetch.mockResolvedValue(
        new Response(null, { status }),
      )

      await expect(get('/people/1')).resolves.toBeUndefined()
    },
  )

  it('sends FormData without setting Content-Type manually', async () => {
    mockedFetch.mockResolvedValue(
      new Response(JSON.stringify({ success: true }), {
        status: 200,
        headers: {
          'Content-Type': 'application/json',
        },
      }),
    )

    const formData = new FormData()
    formData.append('name', 'أحمد محمد')

    await postForm('/system/logo', formData)

    const [, options] = mockedFetch.mock.calls[0] as [
      string,
      RequestInit,
    ]

    const headers = options.headers as Headers

    expect(options.method).toBe('POST')
    expect(options.body).toBe(formData)
    expect(headers.get('Content-Type')).toBeNull()
    expect(headers.get('Accept')).toBe('application/json')
  })
})
