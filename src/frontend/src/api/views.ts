import { request } from './http'

/** A picture of the graph as Mermaid text, written by the backend; the page only draws it (ADR-002). */
export interface MermaidView {
  mermaid: string
}

export const getRoadmap = (signal?: AbortSignal) => request<MermaidView>('/api/views/roadmap', { signal })
