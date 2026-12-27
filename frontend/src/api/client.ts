import type {
  AuthResponse,
  ExerciseDto,
  ExerciseHistoryDto,
  ExercisePlanUsageDto,
  ExerciseInput,
  HistorySessionDto,
  LastExerciseRecordDto,
  PagedResult,
  ProgressSummaryDto,
  ScheduleEntryDto,
  UpdateWorkoutSessionExerciseInput,
  UserDto,
  UserProfileDto,
  WorkoutPlanDetailDto,
  WorkoutPlanInput,
  WorkoutPlanSummaryDto,
  WorkoutSessionDetailDto,
  WorkoutSessionSummaryDto,
} from '../types'

const BASE_URL = '/api'
const TOKEN_KEY = 'ritmo_token'

export class ApiError extends Error {
  status: number
  constructor(status: number, message: string) {
    super(message)
    this.status = status
  }
}

export function getToken(): string | null {
  return localStorage.getItem(TOKEN_KEY)
}

export function setToken(token: string): void {
  localStorage.setItem(TOKEN_KEY, token)
}

export function clearToken(): void {
  localStorage.removeItem(TOKEN_KEY)
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const headers = new Headers(options.headers)
  if (options.body && !(options.body instanceof FormData)) {
    headers.set('Content-Type', 'application/json')
  }
  const token = getToken()
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const res = await fetch(`${BASE_URL}${path}`, { ...options, headers })
  if (!res.ok) {
    let message = `Erro ${res.status}`
    try {
      const body = await res.json()
      if (body.message) message = body.message
      else if (body.title) message = body.title
    } catch {
      // ignore
    }
    throw new ApiError(res.status, message)
  }
  if (res.status === 204) return undefined as T
  return (await res.json()) as T
}

export const api = {
  register(fullName: string, email: string, password: string) {
    return request<AuthResponse>('/auth/register', {
      method: 'POST',
      body: JSON.stringify({ fullName, email, password }),
    })
  },
  login(email: string, password: string) {
    return request<AuthResponse>('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    })
  },
  me() {
    return request<UserDto>('/auth/me')
  },
  changePassword(currentPassword: string, newPassword: string) {
    return request<void>('/auth/password', {
      method: 'PUT',
      body: JSON.stringify({ currentPassword, newPassword }),
    })
  },
  deleteAccount(password: string) {
    return request<void>('/auth/account', {
      method: 'DELETE',
      body: JSON.stringify({ password }),
    })
  },

  getProfile() {
    return request<UserProfileDto>('/profile')
  },
  updateProfile(input: { fullName: string; weightUnit: 'kg' | 'lb'; restTimerSoundEnabled: boolean; restTimerVibrationEnabled: boolean }) {
    return request<UserProfileDto>('/profile', { method: 'PUT', body: JSON.stringify(input) })
  },

  listExercises(params?: { search?: string; muscleGroup?: string; equipment?: string; includeArchived?: boolean }) {
    const q = new URLSearchParams()
    if (params?.search) q.set('search', params.search)
    if (params?.muscleGroup) q.set('muscleGroup', params.muscleGroup)
    if (params?.equipment) q.set('equipment', params.equipment)
    if (params?.includeArchived) q.set('includeArchived', 'true')
    const suffix = q.toString() ? `?${q.toString()}` : ''
    return request<ExerciseDto[]>(`/exercises${suffix}`)
  },
  getExercise(id: string) {
    return request<ExerciseDto>(`/exercises/${id}`)
  },
  getExercisePlans(id: string) {
    return request<ExercisePlanUsageDto[]>(`/exercises/${id}/plans`)
  },
  createExercise(input: ExerciseInput) {
    return request<ExerciseDto>('/exercises', { method: 'POST', body: JSON.stringify(input) })
  },
  updateExercise(id: string, input: ExerciseInput) {
    return request<ExerciseDto>(`/exercises/${id}`, { method: 'PUT', body: JSON.stringify(input) })
  },
  archiveExercise(id: string) {
    return request<void>(`/exercises/${id}/archive`, { method: 'POST' })
  },
  unarchiveExercise(id: string) {
    return request<void>(`/exercises/${id}/unarchive`, { method: 'POST' })
  },

  listWorkoutPlans(includeArchived = false) {
    const suffix = includeArchived ? '?includeArchived=true' : ''
    return request<WorkoutPlanSummaryDto[]>(`/workout-plans${suffix}`)
  },
  getWorkoutPlan(id: string) {
    return request<WorkoutPlanDetailDto>(`/workout-plans/${id}`)
  },
  createWorkoutPlan(input: WorkoutPlanInput) {
    return request<WorkoutPlanDetailDto>('/workout-plans', { method: 'POST', body: JSON.stringify(input) })
  },
  updateWorkoutPlan(id: string, input: WorkoutPlanInput) {
    return request<WorkoutPlanDetailDto>(`/workout-plans/${id}`, { method: 'PUT', body: JSON.stringify(input) })
  },
  duplicateWorkoutPlan(id: string) {
    return request<WorkoutPlanDetailDto>(`/workout-plans/${id}/duplicate`, { method: 'POST' })
  },
  archiveWorkoutPlan(id: string) {
    return request<void>(`/workout-plans/${id}/archive`, { method: 'POST' })
  },
  unarchiveWorkoutPlan(id: string) {
    return request<void>(`/workout-plans/${id}/unarchive`, { method: 'POST' })
  },

  getSchedule() {
    return request<ScheduleEntryDto[]>('/schedule')
  },
  updateSchedule(entries: { dayOfWeek: number; workoutPlanId: string | null }[]) {
    return request<ScheduleEntryDto[]>('/schedule', { method: 'PUT', body: JSON.stringify({ entries }) })
  },

  listWorkoutSessions(params?: { from?: string; to?: string; page?: number; pageSize?: number }) {
    const q = new URLSearchParams()
    if (params?.from) q.set('from', params.from)
    if (params?.to) q.set('to', params.to)
    if (params?.page) q.set('page', String(params.page))
    if (params?.pageSize) q.set('pageSize', String(params.pageSize))
    const suffix = q.toString() ? `?${q.toString()}` : ''
    return request<PagedResult<WorkoutSessionSummaryDto>>(`/workout-sessions${suffix}`)
  },
  getActiveWorkoutSession() {
    return request<WorkoutSessionDetailDto | null>('/workout-sessions/active')
  },
  getWorkoutSession(id: string) {
    return request<WorkoutSessionDetailDto>(`/workout-sessions/${id}`)
  },
  startWorkoutSession(workoutPlanId: string) {
    return request<WorkoutSessionDetailDto>('/workout-sessions', { method: 'POST', body: JSON.stringify({ workoutPlanId }) })
  },
  updateWorkoutSession(id: string, sessionNotes?: string | null) {
    return request<WorkoutSessionDetailDto>(`/workout-sessions/${id}`, {
      method: 'PUT',
      body: JSON.stringify({ sessionNotes: sessionNotes ?? null }),
    })
  },
  updateWorkoutSessionExerciseSets(sessionId: string, exerciseId: string, input: UpdateWorkoutSessionExerciseInput) {
    return request<WorkoutSessionDetailDto>(`/workout-sessions/${sessionId}/exercises/${exerciseId}/sets`, {
      method: 'PUT',
      body: JSON.stringify(input),
    })
  },
  finishWorkoutSession(id: string, sessionNotes?: string | null) {
    return request<WorkoutSessionDetailDto>(`/workout-sessions/${id}/finish`, {
      method: 'POST',
      body: JSON.stringify({ sessionNotes: sessionNotes ?? null }),
    })
  },
  cancelWorkoutSession(id: string) {
    return request<WorkoutSessionDetailDto>(`/workout-sessions/${id}/cancel`, { method: 'POST' })
  },
  pauseWorkoutSession(id: string) {
    return request<WorkoutSessionDetailDto>(`/workout-sessions/${id}/pause`, { method: 'POST' })
  },
  resumeWorkoutSession(id: string) {
    return request<WorkoutSessionDetailDto>(`/workout-sessions/${id}/resume`, { method: 'POST' })
  },
  getLastExerciseRecord(sessionId: string, exerciseId: string) {
    return request<LastExerciseRecordDto | null>(`/workout-sessions/${sessionId}/exercises/${exerciseId}/last-record`)
  },

  getHistory(params?: { from?: string; to?: string; workoutPlanId?: string; page?: number; pageSize?: number }) {
    const q = new URLSearchParams()
    if (params?.from) q.set('from', params.from)
    if (params?.to) q.set('to', params.to)
    if (params?.workoutPlanId) q.set('workoutPlanId', params.workoutPlanId)
    if (params?.page) q.set('page', String(params.page))
    if (params?.pageSize) q.set('pageSize', String(params.pageSize))
    const suffix = q.toString() ? `?${q.toString()}` : ''
    return request<PagedResult<HistorySessionDto>>(`/history${suffix}`)
  },

  getProgressSummary() {
    return request<ProgressSummaryDto>('/progress/summary')
  },
  getExerciseProgress(exerciseId: string) {
    return request<ExerciseHistoryDto>(`/progress/exercises/${exerciseId}`)
  },
}
