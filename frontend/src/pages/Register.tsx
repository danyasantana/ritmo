import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/authHooks'
import { Button, Input, Label } from '../components/ui'

export function Register() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const [fullName, setFullName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [fieldErrors, setFieldErrors] = useState<{ fullName?: string; email?: string; password?: string }>({})
  const [submitting, setSubmitting] = useState(false)

  function validate() {
    const next: { fullName?: string; email?: string; password?: string } = {}
    if (!fullName.trim()) next.fullName = 'Informe seu nome completo.'
    if (!email.trim()) next.email = 'Informe seu e-mail.'
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) next.email = 'Informe um e-mail válido.'
    if (!password) next.password = 'Informe uma senha.'
    else if (password.length < 6) next.password = 'A senha deve ter pelo menos 6 caracteres.'
    setFieldErrors(next)
    return Object.keys(next).length === 0
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setError(null)
    if (!validate()) return
    setSubmitting(true)
    try {
      await register(fullName, email, password)
      navigate('/')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Falha ao cadastrar.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="flex min-h-screen bg-surface-950 text-ink-100">
      <div className="relative hidden w-1/2 overflow-hidden border-r border-surface-700/60 bg-surface-900 lg:flex lg:flex-col lg:justify-between lg:p-10">
        <div className="absolute inset-0 bg-[radial-gradient(ellipse_at_top_left,_rgba(194,124,255,0.22),_transparent_55%),radial-gradient(ellipse_at_bottom_right,_rgba(168,85,247,0.12),_transparent_50%)]" />
        <div className="relative flex items-center gap-3">
          <div className="flex size-10 items-center justify-center rounded-xl bg-pulse-500/15 text-pulse-400 ring-1 ring-pulse-400/25">
            <svg viewBox="0 0 24 24" className="size-5" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
              <path d="M3 12h3l2-5 4 10 2-5h5" strokeLinecap="round" strokeLinejoin="round" />
            </svg>
          </div>
          <span className="font-display text-2xl font-semibold tracking-tight text-ink-50">Ritmo</span>
        </div>
        <div className="relative">
          <p className="font-display text-5xl font-semibold leading-tight tracking-tight text-ink-50">
            Comece no
            <span className="block text-pulse-400">seu ritmo.</span>
          </p>
          <p className="mt-5 max-w-md text-base text-ink-400">
            Crie sua conta para montar suas fichas, registrar treinos e acompanhar sua evolução.
          </p>
          <div className="mt-10 flex items-end gap-2" aria-hidden="true">
            {[28, 52, 36, 72, 48, 88, 56, 40, 64, 44, 76, 32].map((h, i) => (
              <div key={i} className="w-3 rounded-full bg-pulse-400/20" style={{ height: `${h}px` }}>
                <div className="w-full rounded-full bg-pulse-400/70" style={{ height: `${Math.max(18, h * 0.55)}px`, marginTop: `${h * 0.45}px` }} />
              </div>
            ))}
          </div>
        </div>
        <p className="relative text-sm text-ink-500">Consistência, no seu compasso.</p>
      </div>

      <div className="flex w-full items-center justify-center px-4 py-10 lg:w-1/2">
        <div className="w-full max-w-sm">
          <div className="mb-8 flex items-center gap-3 lg:hidden">
            <div className="flex size-10 items-center justify-center rounded-xl bg-pulse-500/15 text-pulse-400 ring-1 ring-pulse-400/25">
              <svg viewBox="0 0 24 24" className="size-5" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
                <path d="M3 12h3l2-5 4 10 2-5h5" strokeLinecap="round" strokeLinejoin="round" />
              </svg>
            </div>
            <div>
              <span className="font-display text-2xl font-semibold tracking-tight text-ink-50">Ritmo</span>
              <p className="text-xs text-ink-400">Treine no seu ritmo.</p>
            </div>
          </div>

          <div className="rounded-2xl border border-surface-700/70 bg-surface-800/60 p-6 shadow-xl shadow-black/20 backdrop-blur">
            <h1 className="font-display text-2xl font-semibold tracking-tight text-ink-50">Criar conta</h1>
            <p className="mb-5 mt-1 text-sm text-ink-400">Comece a organizar seus treinos.</p>

            <form onSubmit={handleSubmit} className="space-y-4">
              {error && <p className="rounded-xl border border-rose-500/20 bg-rose-500/10 px-3 py-2.5 text-sm text-rose-300">{error}</p>}
              <div>
                <Label htmlFor="fullName">Nome completo</Label>
                <Input id="fullName" type="text" value={fullName} onChange={(e) => { setFullName(e.target.value); if (fieldErrors.fullName) setFieldErrors((p) => ({ ...p, fullName: undefined })) }} required autoComplete="name" placeholder="Seu nome" aria-invalid={!!fieldErrors.fullName} />
                {fieldErrors.fullName && <p className="mt-1.5 text-xs text-rose-300">{fieldErrors.fullName}</p>}
              </div>
              <div>
                <Label htmlFor="email">E-mail</Label>
                <Input id="email" type="email" value={email} onChange={(e) => { setEmail(e.target.value); if (fieldErrors.email) setFieldErrors((p) => ({ ...p, email: undefined })) }} required autoComplete="email" placeholder="voce@exemplo.com" aria-invalid={!!fieldErrors.email} />
                {fieldErrors.email && <p className="mt-1.5 text-xs text-rose-300">{fieldErrors.email}</p>}
              </div>
              <div>
                <Label htmlFor="password">Senha</Label>
                <Input id="password" type="password" value={password} onChange={(e) => { setPassword(e.target.value); if (fieldErrors.password) setFieldErrors((p) => ({ ...p, password: undefined })) }} required minLength={6} autoComplete="new-password" placeholder="Mínimo de 6 caracteres" aria-invalid={!!fieldErrors.password} />
                {fieldErrors.password && <p className="mt-1.5 text-xs text-rose-300">{fieldErrors.password}</p>}
              </div>
              <Button type="submit" disabled={submitting} className="w-full">{submitting ? 'Criando conta...' : 'Criar conta'}</Button>
            </form>

            <p className="mt-5 text-center text-sm text-ink-400">
              Já tem conta?{' '}
              <Link to="/login" className="font-medium text-pulse-400 hover:text-pulse-300 hover:underline">Entrar</Link>
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}
