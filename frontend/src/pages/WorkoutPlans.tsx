import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { Archive, Copy, Dumbbell, Pencil, Play, Plus, RotateCcw } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { Badge, Button, Card, ConfirmDialog, Dialog, EmptyState, Input, Label, PageHeader, Skeleton, Textarea } from '../components/ui'
import type { WorkoutPlanDetailDto, WorkoutPlanSummaryDto } from '../types'

function toSummary(plan: WorkoutPlanDetailDto): WorkoutPlanSummaryDto {
  return {
    id: plan.id,
    name: plan.name,
    description: plan.description,
    exerciseCount: plan.exercises.length,
    isArchived: plan.isArchived,
    createdAt: plan.createdAt,
    updatedAt: plan.updatedAt,
  }
}

export function WorkoutPlans() {
  const navigate = useNavigate()
  const [plans, setPlans] = useState<WorkoutPlanSummaryDto[]>([])
  const [loading, setLoading] = useState(true)
  const [startingPlanId, setStartingPlanId] = useState<string | null>(null)
  const [open, setOpen] = useState(false)
  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const [saving, setSaving] = useState(false)
  const [includeArchived, setIncludeArchived] = useState(false)
  const [archiving, setArchiving] = useState<WorkoutPlanSummaryDto | null>(null)

  async function load() {
    setLoading(true)
    try {
      setPlans(await api.listWorkoutPlans(includeArchived))
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao carregar fichas.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    void (async () => {
      await load()
    })()
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [includeArchived])

  async function handleCreate(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    try {
      const plan = await api.createWorkoutPlan({ name: name.trim(), description: description.trim() || null, exercises: [] })
      toast.success('Ficha criada.')
      setOpen(false)
      setName('')
      setDescription('')
      setPlans((prev) => [toSummary(plan), ...prev])
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao criar ficha.')
    } finally {
      setSaving(false)
    }
  }

  async function handleDuplicate(id: string) {
    try {
      const copy = await api.duplicateWorkoutPlan(id)
      setPlans((prev) => [toSummary(copy), ...prev])
      toast.success('Ficha duplicada.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao duplicar ficha.')
    }
  }

  async function handleStart(planId: string) {
    setStartingPlanId(planId)
    try {
      const session = await api.startWorkoutSession(planId)
      navigate(`/treino/${session.id}`)
    } catch (err) {
      const message = err instanceof Error ? err.message : 'Falha ao iniciar treino.'
      if (message.toLowerCase().includes('sessão em andamento')) {
        const current = await api.getActiveWorkoutSession().catch(() => null)
        if (current) {
          toast.info('Você já tem uma sessão em andamento.')
          navigate(`/treino/${current.id}`)
          return
        }
      }
      toast.error(message)
    } finally {
      setStartingPlanId(null)
    }
  }

  async function confirmArchive() {
    if (!archiving) return
    try {
      await api.archiveWorkoutPlan(archiving.id)
      toast.success('Ficha arquivada e removida da agenda.')
      setArchiving(null)
      await load()
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao arquivar ficha.')
    }
  }

  async function unarchive(plan: WorkoutPlanSummaryDto) {
    try {
      await api.unarchiveWorkoutPlan(plan.id)
      toast.success('Ficha reativada.')
      await load()
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao reativar ficha.')
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Meus treinos"
        subtitle="Crie e organize suas fichas de treino."
        action={
          <div className="flex items-center gap-3">
            <label className="flex items-center gap-2 text-sm text-ink-300">
              <input type="checkbox" checked={includeArchived} onChange={(e) => setIncludeArchived(e.target.checked)} className="size-4 accent-violet-500" />
              Arquivadas
            </label>
            <Button type="button" onClick={() => setOpen(true)}><Plus className="size-4" /> Nova ficha</Button>
          </div>
        }
      />

      {loading ? (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2 xl:grid-cols-3">{Array.from({ length: 4 }).map((_, i) => <Skeleton key={i} className="h-40" />)}</div>
      ) : plans.length === 0 ? (
        <Card>
          <EmptyState icon={<Dumbbell className="size-6" />} text="Você ainda não criou fichas de treino." action={<Button onClick={() => setOpen(true)} type="button"><Plus className="size-4" /> Criar primeira ficha</Button>} />
        </Card>
      ) : (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2 xl:grid-cols-3">
          {plans.map((plan) => (
            <Card key={plan.id} className="flex flex-col">
              <div className="flex items-start justify-between gap-3">
                <div>
                  <h3 className="font-display text-lg font-semibold text-ink-50">{plan.name}</h3>
                  <p className="mt-1 text-sm text-ink-400 line-clamp-2">{plan.description || 'Sem descrição.'}</p>
                </div>
                <div className="flex flex-col items-end gap-1">
                  <Badge tone="accent">{plan.exerciseCount} exercícios</Badge>
                  {plan.isArchived && <Badge tone="warn">Arquivada</Badge>}
                </div>
              </div>
              <div className="mt-5 flex flex-wrap items-center gap-2">
                {plan.exerciseCount > 0 && !plan.isArchived && (
                  <Button type="button" className="px-3 py-2" disabled={startingPlanId === plan.id} onClick={() => void handleStart(plan.id)}>
                    <Play className="size-4" /> {startingPlanId === plan.id ? 'Iniciando...' : 'Iniciar sessão'}
                  </Button>
                )}
                <Link to={`/treinos/${plan.id}`} className="inline-flex items-center gap-2 rounded-xl border border-surface-600 px-3 py-2 text-sm font-medium text-ink-100 hover:bg-surface-700/60">
                  <Pencil className="size-4" /> {plan.isArchived ? 'Visualizar ficha' : 'Montar ficha'}
                </Link>
                <Button variant="secondary" type="button" className="px-3 py-2" onClick={() => void handleDuplicate(plan.id)}>
                  <Copy className="size-4" /> Duplicar
                </Button>
                {plan.isArchived ? (
                  <Button variant="ghost" type="button" className="px-3 py-2" onClick={() => void unarchive(plan)}>
                    <RotateCcw className="size-4" /> Reativar
                  </Button>
                ) : (
                  <Button variant="ghost" type="button" className="px-3 py-2 text-rose-300 hover:text-rose-200" onClick={() => setArchiving(plan)}>
                    <Archive className="size-4" /> Arquivar
                  </Button>
                )}
              </div>
            </Card>
          ))}
        </div>
      )}

      <Dialog open={open} onOpenChange={setOpen} title="Nova ficha" description="Crie a ficha e depois adicione os exercícios.">
        <form onSubmit={handleCreate} className="space-y-4">
          <div>
            <Label htmlFor="plan-name">Nome da ficha</Label>
            <Input id="plan-name" value={name} onChange={(e) => setName(e.target.value)} required placeholder="Ex.: Treino A - Superior" />
          </div>
          <div>
            <Label htmlFor="plan-desc">Descrição (opcional)</Label>
            <Textarea id="plan-desc" rows={3} value={description} onChange={(e) => setDescription(e.target.value)} />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <Button type="button" variant="secondary" onClick={() => setOpen(false)}>Cancelar</Button>
            <Button type="submit" disabled={saving}>{saving ? 'Criando...' : 'Criar ficha'}</Button>
          </div>
        </form>
      </Dialog>

      <ConfirmDialog
        open={!!archiving}
        onOpenChange={(v) => { if (!v) setArchiving(null) }}
        title="Arquivar ficha"
        description={`Arquivar "${archiving?.name ?? ''}"? Ela sairá da lista padrão.`}
        confirmLabel="Arquivar"
        onConfirm={confirmArchive}
      />
    </div>
  )
}
