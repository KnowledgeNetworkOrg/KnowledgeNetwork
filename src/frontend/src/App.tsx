import { useEffect, useState } from 'react'
import { getStatus } from './api/status'

type Connection = { kind: 'waiting' } | { kind: 'up'; name: string } | { kind: 'down'; reason: string }

export default function App() {
  const [connection, setConnection] = useState<Connection>({ kind: 'waiting' })

  useEffect(() => {
    const controller = new AbortController()

    getStatus(controller.signal)
      .then(status => setConnection({ kind: 'up', name: status.name }))
      .catch((caught: unknown) => {
        if (controller.signal.aborted) return
        setConnection({ kind: 'down', reason: caught instanceof Error ? caught.message : String(caught) })
      })

    return () => controller.abort()
  }, [])

  return (
    <main className="min-h-screen p-8 font-sans">
      <h1 className="text-2xl font-semibold">Knowledge Network</h1>
      <p className="mt-2 text-sm text-gray-600">
        {connection.kind === 'waiting' && 'Reaching the backend…'}
        {connection.kind === 'up' && `Backend connected: ${connection.name}.`}
        {connection.kind === 'down' && connection.reason}
      </p>
    </main>
  )
}
