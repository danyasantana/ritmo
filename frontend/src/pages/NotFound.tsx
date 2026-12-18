import { Link } from 'react-router-dom'
import { Compass } from 'lucide-react'
import { Button } from '../components/ui'

export function NotFound() {
  return (
    <div className="flex min-h-[60vh] items-center justify-center px-4 py-10">
      <div className="max-w-md text-center">
        <div className="mx-auto mb-5 flex size-16 items-center justify-center rounded-2xl bg-pulse-500/15 text-pulse-300 ring-1 ring-pulse-400/20">
          <Compass className="size-8" />
        </div>
        <p className="font-mono text-sm tracking-[0.2em] text-pulse-300">404</p>
        <h1 className="mt-2 font-display text-3xl font-semibold tracking-tight text-ink-50">
          Página não encontrada
        </h1>
        <p className="mt-3 text-sm leading-relaxed text-ink-400">
          O caminho que você tentou abrir não existe ou foi movido. Volte para o início e continue no seu ritmo.
        </p>
        <div className="mt-6 flex justify-center">
          <Link to="/">
            <Button>Ir para o início</Button>
          </Link>
        </div>
      </div>
    </div>
  )
}
