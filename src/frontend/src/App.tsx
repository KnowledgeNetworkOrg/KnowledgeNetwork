import { useCallback, useEffect, useRef, useState } from 'react'
import { getRoadmap } from './api/views'
import RoadmapDiagram from './components/RoadmapDiagram'

type Read = { kind: 'reading' } | { kind: 'read'; mermaid: string } | { kind: 'failed'; reason: string }

export default function App() {
  const [read, setRead] = useState<Read>({ kind: 'reading' })
  // The read in flight. Starting a new one cancels it, so an older answer can never land on top
  // of a newer one.
  const inFlight = useRef<AbortController | null>(null)

  const readBoard = useCallback(() => {
    inFlight.current?.abort()
    const controller = new AbortController()
    inFlight.current = controller
    setRead({ kind: 'reading' })

    getRoadmap(controller.signal)
      .then(view => {
        if (!controller.signal.aborted) setRead({ kind: 'read', mermaid: view.mermaid })
      })
      .catch((caught: unknown) => {
        if (!controller.signal.aborted) {
          setRead({ kind: 'failed', reason: caught instanceof Error ? caught.message : String(caught) })
        }
      })
  }, [])

  useEffect(() => {
    readBoard()
    return () => inFlight.current?.abort()
  }, [readBoard])

  return (
    <main className="flex min-h-screen flex-col gap-4 p-8 font-sans">
      <header className="flex items-center gap-4">
        <h1 className="text-2xl font-semibold">Knowledge Network</h1>
        <button
          type="button"
          onClick={readBoard}
          disabled={read.kind === 'reading'}
          className="rounded border border-gray-300 px-3 py-1 text-sm hover:bg-gray-100 disabled:cursor-not-allowed disabled:opacity-50"
        >
          Refresh
        </button>
      </header>

      {read.kind === 'reading' && <p className="text-sm text-gray-600">Reading the board…</p>}
      {read.kind === 'failed' && (
        <p role="alert" className="text-red-700">
          {read.reason}
        </p>
      )}
      {read.kind === 'read' && (
        // The diagram scrolls inside this box when it is wider than the window; the page does not.
        <section className="min-w-0 overflow-auto rounded border border-gray-200 p-4">
          <RoadmapDiagram text={read.mermaid} />
        </section>
      )}
    </main>
  )
}
