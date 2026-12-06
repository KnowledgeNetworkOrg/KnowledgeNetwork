/**
 * The fetch plumbing every API call needs. It exists so that a failure reaches the screen as a
 * sentence somebody can act on: the browser's own message for "nothing is listening on that port"
 * is "failed to fetch", which tells a person nothing.
 */

export class ApiError extends Error {
  /** The HTTP status, or null when the API never answered. */
  readonly status: number | null

  constructor(message: string, status: number | null = null) {
    super(message)
    this.status = status
  }
}

export async function request<T>(path: string, init?: RequestInit): Promise<T> {
  let response: Response

  try {
    response = await fetch(path, init)
  } catch {
    throw new ApiError('Could not reach the API. Is it running on port 5100?')
  }

  if (!response.ok) {
    throw new ApiError(`${response.status} ${response.statusText}`, response.status)
  }

  return (await response.json()) as T
}
