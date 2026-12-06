import { request } from './http'

export interface Status {
  name: string
}

export const getStatus = (signal?: AbortSignal) => request<Status>('/api/status', { signal })
