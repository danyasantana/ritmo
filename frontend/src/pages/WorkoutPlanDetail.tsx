import { useEffect, useMemo, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { ArrowDown, ArrowUp, ChevronRight, Dumbbell, Play, Plus, Save, Trash2 } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { Badge, Button, Card, EmptyState, Input, Label, PageHeader, Skeleton, Textarea } from '../components/ui'
import type { ExerciseDto, WorkoutPlanExerciseInput } from '../types'

interface EditableExercise extends WorkoutPlanExerciseInput {
  key: string
  exerciseName: string
  muscleGroup: string
}

function toEditable(items: { exerciseId: string; exerciseName: string; primaryMuscleGroup: string; plannedSets: number; plannedReps: string | null; restSeconds: number | null; notes: string | null }[]): EditableExercise[] {
  return items.map((x) => ({
    key: crypto.randomUUID(),
    exerciseId: x.exerciseId,
    exerciseName: x.exerciseName,
    muscleGroup: x.primaryMuscleGroup,
    plannedSets: x.plannedSets,
    plannedReps: x.plannedReps ?? '',
    restSeconds: x.restSeconds ?? 60,
    notes: x.notes ?? '',
  }))
}

export function WorkoutPlanDetail() {
  const { planId } = useParams()
  const navigate = useNavigate()
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [starting, setStarting] = useState(false)
  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const [items, setItems] = useState<EditableExercise[]>([])
  const [catalog, setCatalog] = useState<ExerciseDto[]>([])
  const [selectedExerciseId, setSelectedExerciseId] = useState('')
  const [exerciseSearch, setExerciseSearch] = useState('')

  useEffect(() => {
    async function load() {
      if (!planId) return
      setLoading(true)
      try {
        const [plan, ex] = await Promise.all([api.getWorkoutPlan(planId), api.listExercises()])
        setName(plan.name)
        setDescription(plan.description ?? '')
        setItems(toEditable(plan.exercises))
        setCatalog(ex)
        setSelectedExerciseId(ex[0]?.id ?? '')
      } catch (err) {
        toast.error(err instanceof Error ? err.message : 'Falha ao carregar ficha.')
      } finally {
        setLoading(false)
      }
    }
    void load()
  }, [planId])

  const filteredCatalog = useMemo(() => {
    const q = exerciseSearch.toLowerCase().trim()
    return catalog.filter((x) => !q || x.name.toLowerCase().includes(q) || x.primaryMuscleGroup.toLowerCase().includes(q))
  }, [catalog, exerciseSearch])

  function addExercise() {
    const ex = catalog.find((x) => x.id === selectedExerciseId)
    if (!ex) return
    setItems((prev) => [...prev, {
      key: crypto.randomUUID(),
      exerciseId: ex.id,
      exerciseName: ex.name,
      muscleGroup: ex.primaryMuscleGroup,
      plannedSets: 3,
      plannedReps: '10-12',
      restSeconds: 60,
      notes: '',
    }])
  }

  function move(index: number, delta: number) {
    setItems((prev) => {
      const next = [...prev]
      const target = index + delta
      if (target < 0 || target >= next.length) return prev
      const [item] = next.splice(index, 1)
      next.splice(target, 0, item)
      return next
    })
  }

  function remove(index: number) {
    setItems((prev) => prev.filter((_, i) => i !== index))
  }

  function update(index: number, patch: Partial<EditableExercise>) {
    setItems((prev) => prev.map((item, i) => (i === index ? { ...item, ...patch } : item)))
  }

  async function handleSave(options?: { silent?: boolean }): Promise<boolean> {
    if (!planId) return false
    if (!name.trim()) {
      toast.error('Informe o nome da ficha.')
      return false
    }
    setSaving(true)
    try {
      await api.updateWorkoutPlan(planId, {
        name: name.trim(),
        description: description.trim() || null,
        exercises: items.map((x) => ({
          exerciseId: x.exerciseId,
          plannedSets: Number(x.plannedSets) || 1,
          plannedReps: x.plannedReps?.trim() || null,
          restSeconds: x.restSeconds === null || x.restSeconds === undefined || x.restSeconds === ('' as unknown) ? null : Number(x.restSeconds),
          notes: x.notes?.trim() || null,
        })),
      })
      if (!options?.silent) toast.success('Ficha salva.')
      return true
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao salvar ficha.')
      return false
    } finally {
      setSaving(false)
    }
  }

  async function handleStart() {
    if (!planId) return
    if (items.length === 0) {
      toast.error('Adicione ao menos um exercício antes de iniciar.')
      return
    }
    setStarting(true)
    try {
      const saved = await handleSave({ silent: true })
      if (!saved) return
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
      setStarting(false)
    }
  }

  if (loading) {
    return <div className="space-y-4"><Skeleton className="h-10 w-64" /><Skeleton className="h-64" /></div>
  }

  return (
    <div className="space-y-6">
      <div>
        <div className="mb-1 flex items-center gap-1.5 text-sm text-ink-400">
          <Link to="/treinos" className="hover:text-ink-200">Meus treinos</Link>
          <ChevronRight className="size-4" />
          <span className="text-ink-300">Ficha</span>
        </div>
        <PageHeader
          title="Detalhe da ficha"
          subtitle="Monte os exercícios, séries, repetições e descanso desta ficha."
          action={
            <div className="flex items-center gap-2">
              <Button type="button" variant="secondary" onClick={handleStart} disabled={starting || saving}><Play className="size-4" /> {starting ? 'Iniciando...' : 'Iniciar sessão'}</Button>
              <Button type="button" onClick={() => void handleSave()} disabled={saving || starting}><Save className="size-4" /> {saving ? 'Salvando...' : 'Salvar ficha'}</Button>
            </div>
          }
        />
      </div>

      <Card className="space-y-4">
        <div>
          <Label htmlFor="plan-name">Nome</Label>
          <Input id="plan-name" value={name} onChange={(e) => setName(e.target.value)} />
        </div>
        <div>
          <Label htmlFor="plan-desc">Descrição</Label>
          <Textarea id="plan-desc" rows={2} value={description} onChange={(e) => setDescription(e.target.value)} />
        </div>
      </Card>

      <Card>
        <div className="mb-4 flex flex-col gap-3 sm:flex-row sm:items-end">
          <div className="flex-1">
            <Label htmlFor="exercise-search">Adicionar exercício</Label>
            <Input id="exercise-search" value={exerciseSearch} onChange={(e) => setExerciseSearch(e.target.value)} placeholder="Buscar no catálogo..." className="mb-2" />
            <select value={selectedExerciseId} onChange={(e) => setSelectedExerciseId(e.target.value)} className="w-full rounded-xl border border-surface-600 bg-surface-900/70 px-3.5 py-2.5 text-sm text-ink-100 outline-none focus:border-pulse-400/60">
              {filteredCatalog.map((ex) => <option key={ex.id} value={ex.id}>{ex.name} ({ex.primaryMuscleGroup})</option>)}
            </select>
          </div>
          <Button type="button" onClick={addExercise} disabled={!selectedExerciseId}><Plus className="size-4" /> Adicionar</Button>
        </div>

        {items.length === 0 ? (
          <EmptyState icon={<Dumbbell className="size-6" />} text="Nenhum exercício na ficha ainda. Adicione exercícios do catálogo." />
        ) : (
          <div className="space-y-3">
            {items.map((item, index) => (
              <div key={item.key} className="rounded-xl border border-surface-700/70 bg-surface-900/40 p-4">
                <div className="mb-3 flex flex-wrap items-start justify-between gap-3">
                  <div>
                    <p className="font-medium text-ink-100">{index + 1}. {item.exerciseName}</p>
                    <div className="mt-1"><Badge tone="accent">{item.muscleGroup}</Badge></div>
                  </div>
                  <div className="flex items-center gap-1">
                    <button type="button" className="rounded-lg p-2 text-ink-400 hover:bg-surface-800 hover:text-ink-100" aria-label="Mover para cima" onClick={() => move(index, -1)}><ArrowUp className="size-4" /></button>
                    <button type="button" className="rounded-lg p-2 text-ink-400 hover:bg-surface-800 hover:text-ink-100" aria-label="Mover para baixo" onClick={() => move(index, 1)}><ArrowDown className="size-4" /></button>
                    <button type="button" className="rounded-lg p-2 text-rose-300 hover:bg-rose-500/10" aria-label="Remover exercício" onClick={() => remove(index)}><Trash2 className="size-4" /></button>
                  </div>
                </div>
                <div className="grid grid-cols-1 gap-3 sm:grid-cols-4">
                  <div>
                    <Label htmlFor={`sets-${item.key}`}>Séries</Label>
                    <Input id={`sets-${item.key}`} type="number" min={1} max={30} value={item.plannedSets} onChange={(e) => update(index, { plannedSets: Number(e.target.value) })} />
                  </div>
                  <div>
                    <Label htmlFor={`reps-${item.key}`}>Reps</Label>
                    <Input id={`reps-${item.key}`} value={item.plannedReps ?? ''} onChange={(e) => update(index, { plannedReps: e.target.value })} placeholder="8-12" />
                  </div>
                  <div>
                    <Label htmlFor={`rest-${item.key}`}>Descanso (s)</Label>
                    <Input id={`rest-${item.key}`} type="number" min={0} max={3600} value={item.restSeconds ?? ''} onChange={(e) => update(index, { restSeconds: e.target.value === '' ? null : Number(e.target.value) })} />
                  </div>
                  <div>
                    <Label htmlFor={`notes-${item.key}`}>Observação</Label>
                    <Input id={`notes-${item.key}`} value={item.notes ?? ''} onChange={(e) => update(index, { notes: e.target.value })} placeholder="Opcional" />
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </Card>
    </div>
  )
}
