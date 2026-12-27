import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { Dumbbell, Pencil, Plus, Archive, RotateCcw, Search, Eye } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { Badge, Button, Card, ConfirmDialog, Dialog, EmptyState, Input, Label, PageHeader, Skeleton, Textarea } from '../components/ui'
import type { ExerciseDto, ExerciseInput } from '../types'

const MUSCLE_GROUPS = ['Peito', 'Costas', 'Pernas', 'Posterior', 'Glúteos', 'Ombros', 'Bíceps', 'Tríceps', 'Core', 'Panturrilhas', 'Cardio', 'Outro']
const EQUIPMENT_OPTIONS = ['Barra', 'Halter', 'Halteres', 'Máquina', 'Polia', 'Peso corporal']

const emptyForm: ExerciseInput = {
  name: '',
  primaryMuscleGroup: 'Peito',
  secondaryMuscleGroups: '',
  equipment: '',
  description: '',
  instructions: '',
}

export function Exercises() {
  const [items, setItems] = useState<ExerciseDto[]>([])
  const [loading, setLoading] = useState(true)
  const [search, setSearch] = useState('')
  const [muscle, setMuscle] = useState('')
  const [equipment, setEquipment] = useState('')
  const [includeArchived, setIncludeArchived] = useState(false)
  const [open, setOpen] = useState(false)
  const [editing, setEditing] = useState<ExerciseDto | null>(null)
  const [form, setForm] = useState<ExerciseInput>(emptyForm)
  const [saving, setSaving] = useState(false)
  const [archiving, setArchiving] = useState<ExerciseDto | null>(null)

  async function load() {
    setLoading(true)
    try {
      const data = await api.listExercises({
        search: search || undefined,
        muscleGroup: muscle || undefined,
        equipment: equipment || undefined,
        includeArchived,
      })
      setItems(data)
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao carregar exercícios.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    void load()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [muscle, equipment, includeArchived])

  function openCreate() {
    setEditing(null)
    setForm(emptyForm)
    setOpen(true)
  }

  function openEdit(item: ExerciseDto) {
    setEditing(item)
    setForm({
      name: item.name,
      primaryMuscleGroup: item.primaryMuscleGroup,
      secondaryMuscleGroups: item.secondaryMuscleGroups ?? '',
      equipment: item.equipment ?? '',
      description: item.description ?? '',
      instructions: item.instructions ?? '',
    })
    setOpen(true)
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    try {
      const payload: ExerciseInput = {
        ...form,
        name: form.name.trim(),
        secondaryMuscleGroups: form.secondaryMuscleGroups?.trim() || null,
        equipment: form.equipment?.trim() || null,
        description: form.description?.trim() || null,
        instructions: form.instructions?.trim() || null,
      }
      if (editing) {
        await api.updateExercise(editing.id, payload)
        toast.success('Exercício atualizado.')
      } else {
        await api.createExercise(payload)
        toast.success('Exercício criado.')
      }
      setOpen(false)
      await load()
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao salvar exercício.')
    } finally {
      setSaving(false)
    }
  }

  async function confirmArchive() {
    if (!archiving) return
    try {
      await api.archiveExercise(archiving.id)
      toast.success('Exercício arquivado.')
      setArchiving(null)
      await load()
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao arquivar exercício.')
    }
  }

  const equipmentChoices = Array.from(new Set([...EQUIPMENT_OPTIONS, ...items.map((x) => x.equipment).filter((x): x is string => !!x)]))

  async function unarchive(item: ExerciseDto) {
    try {
      await api.unarchiveExercise(item.id)
      toast.success('Exercício reativado.')
      await load()
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao reativar exercício.')
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Exercícios"
        subtitle="Use o catálogo base e crie seus próprios exercícios."
        action={
          <Button onClick={openCreate} type="button">
            <Plus className="size-4" /> Novo exercício
          </Button>
        }
      />

      <Card>
        <div className="flex flex-col gap-3 sm:flex-row">
          <div className="relative flex-1">
            <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-ink-500" />
            <Input value={search} onChange={(e) => setSearch(e.target.value)} onKeyDown={(e) => { if (e.key === 'Enter') void load() }} onBlur={() => void load()} placeholder="Buscar exercício..." className="pl-9" aria-label="Buscar exercício" />
          </div>
          <select
            value={muscle}
            onChange={(e) => setMuscle(e.target.value)}
            className="rounded-xl border border-surface-600 bg-surface-900/70 px-3.5 py-2.5 text-sm text-ink-100 outline-none focus:border-pulse-400/60"
            aria-label="Filtrar por grupo muscular"
          >
            <option value="">Todos os grupos</option>
            {MUSCLE_GROUPS.map((g) => <option key={g} value={g}>{g}</option>)}
          </select>
          <select
            value={equipment}
            onChange={(e) => setEquipment(e.target.value)}
            className="rounded-xl border border-surface-600 bg-surface-900/70 px-3.5 py-2.5 text-sm text-ink-100 outline-none focus:border-pulse-400/60"
            aria-label="Filtrar por equipamento"
          >
            <option value="">Todo equipamento</option>
            {equipmentChoices.map((e) => <option key={e} value={e}>{e}</option>)}
          </select>
          <label className="flex items-center gap-2 px-1 text-sm text-ink-300">
            <input type="checkbox" checked={includeArchived} onChange={(e) => setIncludeArchived(e.target.checked)} className="size-4 accent-violet-500" />
            Arquivados
          </label>
        </div>
      </Card>

      {loading ? (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2 xl:grid-cols-3">
          {Array.from({ length: 6 }).map((_, i) => <Skeleton key={i} className="h-36" />)}
        </div>
      ) : items.length === 0 ? (
        <Card>
          <EmptyState icon={<Dumbbell className="size-6" />} text="Nenhum exercício encontrado." action={<Button onClick={openCreate} type="button"><Plus className="size-4" /> Criar exercício</Button>} />
        </Card>
      ) : (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2 xl:grid-cols-3">
          {items.map((item) => (
            <Card key={item.id} className="flex flex-col">
              <div className="flex items-start justify-between gap-3">
                <div>
                  <h3 className="font-display text-lg font-semibold text-ink-50">{item.name}</h3>
                  <p className="mt-1 text-sm text-ink-400">{item.primaryMuscleGroup}{item.equipment ? ` • ${item.equipment}` : ''}</p>
                </div>
                <div className="flex flex-col items-end gap-1">
                  <Badge tone={item.source === 'Global' ? 'accent' : 'default'}>{item.source === 'Global' ? 'Catálogo' : 'Meu'}</Badge>
                  {item.isArchived && <Badge tone="warn">Arquivado</Badge>}
                </div>
              </div>
              {item.description && <p className="mt-3 line-clamp-2 text-sm text-ink-400">{item.description}</p>}
              <div className="mt-4 flex items-center gap-2">
                <Link to={`/exercicios/${item.id}`} className="inline-flex items-center gap-1.5 rounded-xl bg-surface-700 px-3 py-2 text-sm text-ink-100 hover:bg-surface-600">
                  <Eye className="size-4" /> Detalhes
                </Link>
                {item.source === 'User' && (
                  <>
                    <Button variant="secondary" type="button" onClick={() => openEdit(item)} className="px-3 py-2">
                      <Pencil className="size-4" /> Editar
                    </Button>
                    {item.isArchived ? (
                      <Button variant="ghost" type="button" onClick={() => void unarchive(item)} className="px-3 py-2">
                        <RotateCcw className="size-4" /> Reativar
                      </Button>
                    ) : (
                      <Button variant="ghost" type="button" onClick={() => setArchiving(item)} className="px-3 py-2 text-rose-300 hover:text-rose-200">
                        <Archive className="size-4" /> Arquivar
                      </Button>
                    )}
                  </>
                )}
                {item.source === 'Global' && <p className="text-xs text-ink-500">Exercício do catálogo (somente leitura).</p>}
              </div>
            </Card>
          ))}
        </div>
      )}

      <Dialog open={open} onOpenChange={setOpen} title={editing ? 'Editar exercício' : 'Novo exercício'} description="Preencha os dados do exercício.">
        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <Label htmlFor="ex-name">Nome</Label>
            <Input id="ex-name" value={form.name} onChange={(e) => setForm((p) => ({ ...p, name: e.target.value }))} required />
          </div>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <div>
              <Label htmlFor="ex-muscle">Grupo muscular</Label>
              <select id="ex-muscle" value={form.primaryMuscleGroup} onChange={(e) => setForm((p) => ({ ...p, primaryMuscleGroup: e.target.value }))} className="w-full rounded-xl border border-surface-600 bg-surface-900/70 px-3.5 py-2.5 text-sm text-ink-100 outline-none focus:border-pulse-400/60">
                {MUSCLE_GROUPS.map((g) => <option key={g} value={g}>{g}</option>)}
              </select>
            </div>
            <div>
              <Label htmlFor="ex-equip">Equipamento</Label>
              <Input id="ex-equip" value={form.equipment ?? ''} onChange={(e) => setForm((p) => ({ ...p, equipment: e.target.value }))} placeholder="Ex.: halteres, barra..." />
            </div>
          </div>
          <div>
            <Label htmlFor="ex-secondary">Músculos secundários</Label>
            <Input id="ex-secondary" value={form.secondaryMuscleGroups ?? ''} onChange={(e) => setForm((p) => ({ ...p, secondaryMuscleGroups: e.target.value }))} placeholder="Opcional" />
          </div>
          <div>
            <Label htmlFor="ex-desc">Descrição</Label>
            <Textarea id="ex-desc" rows={3} value={form.description ?? ''} onChange={(e) => setForm((p) => ({ ...p, description: e.target.value }))} />
          </div>
          <div>
            <Label htmlFor="ex-inst">Instruções</Label>
            <Textarea id="ex-inst" rows={3} value={form.instructions ?? ''} onChange={(e) => setForm((p) => ({ ...p, instructions: e.target.value }))} />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <Button type="button" variant="secondary" onClick={() => setOpen(false)}>Cancelar</Button>
            <Button type="submit" disabled={saving}>{saving ? 'Salvando...' : 'Salvar'}</Button>
          </div>
        </form>
      </Dialog>

      <ConfirmDialog
        open={!!archiving}
        onOpenChange={(v) => { if (!v) setArchiving(null) }}
        title="Arquivar exercício"
        description={`Arquivar "${archiving?.name ?? ''}"? Ele deixará de aparecer na lista padrão.`}
        confirmLabel="Arquivar"
        onConfirm={confirmArchive}
      />
    </div>
  )
}
