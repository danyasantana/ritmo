import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Save, UserRound } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { useAuth } from '../auth/authHooks'
import { Button, Card, Input, Label, PageHeader, Skeleton } from '../components/ui'
import type { UserProfileDto } from '../types'

export function Profile() {
  const { refreshUser } = useAuth()
  const [profile, setProfile] = useState<UserProfileDto | null>(null)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [fullName, setFullName] = useState('')
  const [weightUnit, setWeightUnit] = useState<'kg' | 'lb'>('kg')
  const [soundEnabled, setSoundEnabled] = useState(true)
  const [vibrationEnabled, setVibrationEnabled] = useState(true)

  useEffect(() => {
    void (async () => {
      try {
        const data = await api.getProfile()
        setProfile(data)
        setFullName(data.fullName)
        setWeightUnit(data.weightUnit)
        setSoundEnabled(data.restTimerSoundEnabled)
        setVibrationEnabled(data.restTimerVibrationEnabled)
      } catch (err) {
        toast.error(err instanceof Error ? err.message : 'Falha ao carregar perfil.')
      } finally {
        setLoading(false)
      }
    })()
  }, [])

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    try {
      const updated = await api.updateProfile({
        fullName: fullName.trim(),
        weightUnit,
        restTimerSoundEnabled: soundEnabled,
        restTimerVibrationEnabled: vibrationEnabled,
      })
      setProfile(updated)
      await refreshUser().catch(() => {})
      toast.success('Perfil atualizado.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao salvar perfil.')
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader title="Perfil" subtitle="Gerencie seus dados e preferências de treino." />

      {loading ? (
        <Card className="space-y-4">
          <Skeleton className="h-12 w-12 rounded-2xl" />
          <Skeleton className="h-10" />
          <Skeleton className="h-10" />
        </Card>
      ) : (
        <Card>
          <div className="mb-6 flex items-start gap-4">
            <div className="flex size-12 items-center justify-center rounded-2xl bg-pulse-500/15 text-pulse-300 ring-1 ring-pulse-400/20">
              <UserRound className="size-6" />
            </div>
            <div>
              <p className="font-medium text-ink-100">{profile?.email}</p>
              <p className="text-sm text-ink-400">Conta pessoal</p>
            </div>
          </div>

          <form onSubmit={handleSubmit} className="space-y-5">
            <div>
              <Label htmlFor="profile-name">Nome</Label>
              <Input id="profile-name" value={fullName} onChange={(e) => setFullName(e.target.value)} required />
            </div>

            <div>
              <Label htmlFor="profile-unit">Unidade de carga</Label>
              <select
                id="profile-unit"
                value={weightUnit}
                onChange={(e) => setWeightUnit(e.target.value as 'kg' | 'lb')}
                className="w-full rounded-xl border border-surface-600 bg-surface-900/70 px-3.5 py-2.5 text-sm text-ink-100 outline-none focus:border-pulse-400/60"
              >
                <option value="kg">Quilogramas (kg)</option>
                <option value="lb">Libras (lb)</option>
              </select>
            </div>

            <div className="space-y-3 rounded-xl border border-surface-700/70 bg-surface-900/40 p-4">
              <p className="text-sm font-medium text-ink-100">Cronômetro de descanso</p>
              <label className="flex items-center gap-3 text-sm text-ink-300">
                <input type="checkbox" checked={soundEnabled} onChange={(e) => setSoundEnabled(e.target.checked)} className="size-4 accent-violet-500" />
                Aviso sonoro ao finalizar (opcional)
              </label>
              <label className="flex items-center gap-3 text-sm text-ink-300">
                <input type="checkbox" checked={vibrationEnabled} onChange={(e) => setVibrationEnabled(e.target.checked)} className="size-4 accent-violet-500" />
                Vibração ao finalizar (quando suportado)
              </label>
              <p className="text-xs text-ink-500">O som usa o áudio do navegador (Web Audio) e só toca após interação na página.</p>
            </div>

            <div className="flex justify-end">
              <Button type="submit" disabled={saving}><Save className="size-4" /> {saving ? 'Salvando...' : 'Salvar perfil'}</Button>
            </div>
          </form>
        </Card>
      )}
    </div>
  )
}
