import { useCallback, useEffect, useRef, useState } from 'react'
import { getRoadmap, type RoadmapView } from './api/views'
import RoadmapDiagram from './components/RoadmapDiagram'
import { finishedNotShown } from './finishedWork'

type Read = { kind: 'reading' } | { kind: 'read'; view: RoadmapView } | { kind: 'failed'; reason: string }

export default function App() {
  const [read, setRead] = useState<Read>({ kind: 'reading' })
  const [showFinished, setShowFinished] = useState(false)
  // The read in flight. Starting a new one cancels it, so an older answer can never land on top
  // of a newer one.
  const inFlight = useRef<AbortController | null>(null)

  const readBoard = useCallback((finished: boolean) => {
    inFlight.current?.abort()
    const controller = new AbortController()
    inFlight.current = controller
    setRead({ kind: 'reading' })

    getRoadmap(finished, controller.signal)
      .then(view => {
        if (!controller.signal.aborted) setRead({ kind: 'read', view })
      })
      .catch((caught: unknown) => {
        if (!controller.signal.aborted) {
          setRead({ kind: 'failed', reason: caught instanceof Error ? caught.message : String(caught) })
        }
      })
  }, [])

  // Reads on opening and again whenever the switch changes.
  useEffect(() => {
    readBoard(showFinished)
    return () => inFlight.current?.abort()
  }, [readBoard, showFinished])

  return (
    <main className="flex min-h-screen flex-col gap-4 p-8 font-sans">
      <header className="flex items-center gap-4">
        <h1 className="text-2xl font-semibold">Knowledge Network</h1>
        <button
          type="button"
          onClick={() => readBoard(showFinished)}
          disabled={read.kind === 'reading'}
          className="rounded border border-gray-300 px-3 py-1 text-sm hover:bg-gray-100 disabled:cursor-not-allowed disabled:opacity-50"
        >
          Refresh
        </button>
        <label className="flex items-center gap-2 text-sm">
          <input type="checkbox" checked={showFinished} onChange={event => setShowFinished(event.target.checked)} />
          Show finished
        </label>
      </header>

      {read.kind === 'reading' && <p className="text-sm text-gray-600">Reading the board…</p>}
      {read.kind === 'failed' && (
        <p role="alert" className="text-red-700">
          {read.reason}
        </p>
      )}
      {read.kind === 'read' && read.view.shown === 0 && <p className="text-gray-700">Nothing unfinished on the board.</p>}
      {read.kind === 'read' && read.view.shown > 0 && (
        // The diagram scrolls inside this box when it is wider than the window; the page does not.
        <section className="min-w-0 overflow-auto rounded border border-gray-200 p-4">
          <RoadmapDiagram text={read.view.mermaid} />
        </section>
      )}
      {read.kind === 'read' && read.view.hiddenFinished > 0 && (
        <p className="text-sm text-gray-600">{finishedNotShown(read.view.hiddenFinished)}</p>
      )}
    </main>
  )
}
