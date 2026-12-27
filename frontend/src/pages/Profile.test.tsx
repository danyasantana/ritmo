import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { api } from '../api/client'
import { AuthContext } from '../auth/authHooks'
import { Profile } from './Profile'

vi.mock('../api/client', () => ({
  api: {
    getProfile: vi.fn(),
    updateProfile: vi.fn(),
    changePassword: vi.fn(),
    deleteAccount: vi.fn(),
  },
}))

vi.mock('sonner', () => ({ toast: { success: vi.fn(), error: vi.fn(), info: vi.fn() } }))

const logout = vi.fn()
const refreshUser = vi.fn()

function renderProfile() {
  return render(
    <AuthContext.Provider
      value={{
        user: { id: '1', fullName: 'Lucas', email: 'lucas@ritmo.app' },
        loading: false,
        login: vi.fn(),
        register: vi.fn(),
        logout,
        refreshUser,
      }}
    >
      <Profile />
    </AuthContext.Provider>,
  )
}

describe('Profile', () => {
  beforeEach(() => {
    vi.clearAllMocks()
    vi.mocked(api.getProfile).mockResolvedValue({
      userId: '1',
      fullName: 'Lucas',
      email: 'lucas@ritmo.app',
      weightUnit: 'kg',
      restTimerSoundEnabled: true,
      restTimerVibrationEnabled: true,
    })
    vi.mocked(api.changePassword).mockResolvedValue(undefined)
    vi.mocked(api.deleteAccount).mockResolvedValue(undefined)
  })

  it('altera a senha após validar a confirmação', async () => {
    const user = userEvent.setup()
    renderProfile()
    await screen.findByLabelText('Senha atual')

    await user.type(screen.getByLabelText('Senha atual'), 'senha123')
    await user.type(screen.getByLabelText('Nova senha'), 'novasenha456')
    await user.type(screen.getByLabelText('Confirmar nova senha'), 'diferente')
    await user.click(screen.getByRole('button', { name: 'Alterar senha' }))
    expect(api.changePassword).not.toHaveBeenCalled()

    await user.clear(screen.getByLabelText('Confirmar nova senha'))
    await user.type(screen.getByLabelText('Confirmar nova senha'), 'novasenha456')
    await user.click(screen.getByRole('button', { name: 'Alterar senha' }))

    await waitFor(() => {
      expect(api.changePassword).toHaveBeenCalledWith('senha123', 'novasenha456')
    })
  })

  it('exige senha e confirmação antes de excluir a conta', async () => {
    const user = userEvent.setup()
    renderProfile()
    const passwordInput = await screen.findByLabelText('Confirme sua senha')
    const deleteButton = screen.getByRole('button', { name: 'Excluir conta' })
    expect(deleteButton).toBeDisabled()

    await user.type(passwordInput, 'senha123')
    expect(deleteButton).toBeEnabled()
    await user.click(deleteButton)
    expect(api.deleteAccount).not.toHaveBeenCalled()

    await user.click(screen.getByRole('button', { name: 'Sim, excluir tudo' }))
    await waitFor(() => {
      expect(api.deleteAccount).toHaveBeenCalledWith('senha123')
      expect(logout).toHaveBeenCalled()
    })
  })
})
