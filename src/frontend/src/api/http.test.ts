import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError, request } from './http'

afterEach(() => vi.unstubAllGlobals())

describe('request', () => {
  it('says the API is unreachable, not "failed to fetch", when nothing answers', async () => {
    vi.stubGlobal('fetch', () => Promise.reject(new TypeError('Failed to fetch')))

    const failure = await request('/api/status').catch((caught: unknown) => caught)

    expect(failure).toBeInstanceOf(ApiError)
    expect((failure as ApiError).message).toBe('Could not reach the API. Is it running on port 5100?')
    expect((failure as ApiError).status).toBeNull()
  })
})
