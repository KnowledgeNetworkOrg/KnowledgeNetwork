import mermaid from 'mermaid'
import { useEffect, useId, useState } from 'react'

// Once for the whole page. 'strict' makes Mermaid sanitise labels and refuse scripts and click
// handlers, so a card's title can never run anything in the page. useMaxWidth off keeps the
// diagram at its natural size: shrunk to fit the window, a board's titles become unreadable, so it
// scrolls inside its box instead.
mermaid.initialize({ startOnLoad: false, securityLevel: 'strict', flowchart: { useMaxWidth: false } })

let renders = 0

type Drawing = { kind: 'drawing' } | { kind: 'drawn'; svg: string } | { kind: 'failed'; reason: string }

/** Draws Mermaid text the backend wrote. It never builds or changes the text itself. */
export default function RoadmapDiagram({ text }: { text: string }) {
  const baseId = useId().replace(/[^a-zA-Z0-9]/g, '')
  const [drawing, setDrawing] = useState<Drawing>({ kind: 'drawing' })

  useEffect(() => {
    let current = true
    // Mermaid draws into a scratch element with this id, so every render needs its own.
    const id = `roadmap-${baseId}-${++renders}`

    mermaid
      .render(id, text)
      .then(({ svg }) => {
        if (current) setDrawing({ kind: 'drawn', svg })
      })
      .catch((caught: unknown) => {
        if (current) setDrawing({ kind: 'failed', reason: caught instanceof Error ? caught.message : String(caught) })
      })

    // A newer text replaces this one; a render still running for the old text is ignored.
    return () => {
      current = false
    }
  }, [text, baseId])

  if (drawing.kind === 'failed') {
    return (
      <div role="alert" className="text-red-700">
        <p>The diagram could not be drawn.</p>
        <p className="mt-1 whitespace-pre-wrap font-mono text-xs text-red-600">{drawing.reason}</p>
      </div>
    )
  }

  if (drawing.kind === 'drawing') {
    return <p className="text-sm text-gray-600">Drawing…</p>
  }

  // The SVG is Mermaid's own output under securityLevel 'strict', already sanitised.
  return <div className="w-max min-w-full" dangerouslySetInnerHTML={{ __html: drawing.svg }} />
}
