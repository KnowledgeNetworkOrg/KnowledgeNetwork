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

describe('request on a failed answer', () => {
  it("throws the server's sentence when the answer carries one", async () => {
    vi.stubGlobal('fetch', () =>
      Promise.resolve(
        new Response(JSON.stringify({ error: 'GitHub rejected the signed-in account. Run `gh auth login` and try again.' }), {
          status: 502,
          statusText: 'Bad Gateway',
          headers: { 'Content-Type': 'application/json' },
        }),
      ),
    )

    const failure = (await request('/api/views/roadmap').catch((caught: unknown) => caught)) as ApiError

    expect(failure).toBeInstanceOf(ApiError)
    expect(failure.message).toBe('GitHub rejected the signed-in account. Run `gh auth login` and try again.')
    expect(failure.status).toBe(502)
  })

  it.each([
    ['no body', null],
    ['a body that is not JSON', 'Internal error'],
    ['JSON without an error', JSON.stringify({ title: 'x' })],
  ])('throws the status line when the answer has %s', async (_case, body) => {
    vi.stubGlobal('fetch', () => Promise.resolve(new Response(body, { status: 500, statusText: 'Internal Server Error' })))

    const failure = (await request('/api/graph').catch((caught: unknown) => caught)) as ApiError

    expect(failure.message).toBe('500 Internal Server Error')
    expect(failure.status).toBe(500)
  })
})
