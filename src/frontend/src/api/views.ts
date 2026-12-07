import { request } from './http'

/**
 * The roadmap as Mermaid text, written by the backend; the page only draws it (ADR-002). With it,
 * how many cards the diagram shows and how many finished ones it leaves out.
 */
export interface RoadmapView {
  mermaid: string
  shown: number
  hiddenFinished: number
}

/** Settled finished work is left out unless showFinished asks for everything. */
export const getRoadmap = (showFinished: boolean, signal?: AbortSignal) =>
  request<RoadmapView>(`/api/views/roadmap${showFinished ? '?showFinished=true' : ''}`, { signal })
