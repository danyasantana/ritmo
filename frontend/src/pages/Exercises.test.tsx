import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { api } from '../api/client'
import { Exercises } from './Exercises'

vi.mock('../api/client', () => ({
  api: {
    listExercises: vi.fn(),
  },
}))

vi.mock('sonner', () => ({ toast: { success: vi.fn(), error: vi.fn(), info: vi.fn() } }))

describe('Exercises', () => {
  beforeEach(() => {
    vi.clearAllMocks()
    vi.mocked(api.listExercises).mockResolvedValue([])
  })

  it('envia o filtro de equipamento para a API', async () => {
    const user = userEvent.setup()
    render(<Exercises />)
    await screen.findByLabelText('Filtrar por equipamento')

    await user.selectOptions(screen.getByLabelText('Filtrar por equipamento'), 'Barra')

    await waitFor(() => {
      expect(api.listExercises).toHaveBeenCalledWith(expect.objectContaining({ equipment: 'Barra' }))
    })
  })

  it('envia o filtro de grupo muscular', async () => {
    const user = userEvent.setup()
    render(<Exercises />)
    await screen.findByLabelText('Filtrar por grupo muscular')

    await user.selectOptions(screen.getByLabelText('Filtrar por grupo muscular'), 'Costas')

    await waitFor(() => {
      expect(api.listExercises).toHaveBeenCalledWith(expect.objectContaining({ muscleGroup: 'Costas' }))
    })
  })
})
