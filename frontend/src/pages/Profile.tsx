import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Save, ShieldCheck, Trash2, UserRound } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { useAuth } from '../auth/authHooks'
import { Button, Card, ConfirmDialog, Input, Label, PageHeader, Skeleton } from '../components/ui'
import type { UserProfileDto } from '../types'

export function Profile() {
  const { refreshUser, logout } = useAuth()
  const [profile, setProfile] = useState<UserProfileDto | null>(null)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [fullName, setFullName] = useState('')
  const [weightUnit, setWeightUnit] = useState<'kg' | 'lb'>('kg')
  const [soundEnabled, setSoundEnabled] = useState(true)
  const [vibrationEnabled, setVibrationEnabled] = useState(true)
  const [currentPassword, setCurrentPassword] = useState('')
  const [newPassword, setNewPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [changingPassword, setChangingPassword] = useState(false)
  const [deletePassword, setDeletePassword] = useState('')
  const [deleteOpen, setDeleteOpen] = useState(false)
  const [deleting, setDeleting] = useState(false)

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

  async function handleChangePassword(e: FormEvent) {
    e.preventDefault()
    if (newPassword !== confirmPassword) {
      toast.error('As novas senhas não coincidem.')
      return
    }
    if (newPassword.length < 6) {
      toast.error('A nova senha deve ter pelo menos 6 caracteres.')
      return
    }
    setChangingPassword(true)
    try {
      await api.changePassword(currentPassword, newPassword)
      setCurrentPassword('')
      setNewPassword('')
      setConfirmPassword('')
      toast.success('Senha alterada com sucesso.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao alterar senha.')
    } finally {
      setChangingPassword(false)
    }
  }

  async function handleDeleteAccount() {
    setDeleting(true)
    try {
      await api.deleteAccount(deletePassword)
      logout()
      toast.success('Conta e todos os dados excluídos.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao excluir conta.')
      setDeleteOpen(false)
    } finally {
      setDeleting(false)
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

      <Card>
        <div className="mb-5 flex items-center gap-3">
          <div className="flex size-10 items-center justify-center rounded-xl bg-pulse-500/15 text-pulse-300 ring-1 ring-pulse-400/20">
            <ShieldCheck className="size-5" />
          </div>
          <div>
            <h2 className="font-display text-lg font-semibold text-ink-50">Segurança</h2>
            <p className="text-sm text-ink-400">Altere sua senha quando quiser.</p>
          </div>
        </div>
        <form onSubmit={handleChangePassword} className="grid gap-4 sm:grid-cols-3">
          <div>
            <Label htmlFor="current-password">Senha atual</Label>
            <Input id="current-password" type="password" autoComplete="current-password" value={currentPassword} onChange={(e) => setCurrentPassword(e.target.value)} required />
          </div>
          <div>
            <Label htmlFor="new-password">Nova senha</Label>
            <Input id="new-password" type="password" autoComplete="new-password" minLength={6} value={newPassword} onChange={(e) => setNewPassword(e.target.value)} required />
          </div>
          <div>
            <Label htmlFor="confirm-password">Confirmar nova senha</Label>
            <Input id="confirm-password" type="password" autoComplete="new-password" minLength={6} value={confirmPassword} onChange={(e) => setConfirmPassword(e.target.value)} required />
          </div>
          <div className="sm:col-span-3 sm:flex sm:justify-end">
            <Button type="submit" variant="secondary" disabled={changingPassword}>{changingPassword ? 'Alterando...' : 'Alterar senha'}</Button>
          </div>
        </form>
      </Card>

      <Card className="border-rose-500/20">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
          <div>
            <h2 className="font-display text-lg font-semibold text-ink-50">Excluir conta</h2>
            <p className="mt-1 text-sm text-ink-400">Apaga definitivamente seu perfil, fichas, exercícios personalizados e histórico de sessões.</p>
            <div className="mt-3 max-w-xs">
              <Label htmlFor="delete-password">Confirme sua senha</Label>
              <Input id="delete-password" type="password" autoComplete="current-password" value={deletePassword} onChange={(e) => setDeletePassword(e.target.value)} required />
            </div>
          </div>
          <Button variant="danger" type="button" disabled={!deletePassword} onClick={() => setDeleteOpen(true)}>
            <Trash2 className="size-4" /> Excluir conta
          </Button>
        </div>
      </Card>

      <ConfirmDialog
        open={deleteOpen}
        onOpenChange={setDeleteOpen}
        title="Excluir conta definitivamente"
        description="Esta ação não pode ser desfeita: todos os seus dados serão removidos."
        confirmLabel="Sim, excluir tudo"
        busy={deleting}
        onConfirm={handleDeleteAccount}
      />
    </div>
  )
}
