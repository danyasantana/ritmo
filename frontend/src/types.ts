export interface UserDto {
  id: string
  fullName: string
  email: string
}

export interface AuthResponse {
  token: string
  user: UserDto
}

export interface UserProfileDto {
  userId: string
  fullName: string
  email: string
  weightUnit: 'kg' | 'lb'
  restTimerSoundEnabled: boolean
  restTimerVibrationEnabled: boolean
}

export type ExerciseSource = 'Global' | 'User'

export interface ExerciseDto {
  id: string
  name: string
  primaryMuscleGroup: string
  secondaryMuscleGroups: string | null
  equipment: string | null
  description: string | null
  instructions: string | null
  source: ExerciseSource
  isArchived: boolean
}

export interface ExercisePlanUsageDto {
  workoutPlanId: string
  workoutPlanName: string
  plannedSets: number
  plannedReps: string | null
  restSeconds: number | null
  isArchived: boolean
  updatedAt: string
}

export interface ExerciseInput {
  name: string
  primaryMuscleGroup: string
  secondaryMuscleGroups?: string | null
  equipment?: string | null
  description?: string | null
  instructions?: string | null
}

export interface WorkoutPlanExerciseInput {
  exerciseId: string
  plannedSets: number
  plannedReps?: string | null
  restSeconds?: number | null
  notes?: string | null
}

export interface WorkoutPlanExerciseDto {
  id: string
  exerciseId: string
  exerciseName: string
  primaryMuscleGroup: string
  order: number
  plannedSets: number
  plannedReps: string | null
  restSeconds: number | null
  notes: string | null
}

export interface WorkoutPlanSummaryDto {
  id: string
  name: string
  description: string | null
  exerciseCount: number
  isArchived: boolean
  createdAt: string
  updatedAt: string
}

export interface WorkoutPlanDetailDto {
  id: string
  name: string
  description: string | null
  isArchived: boolean
  createdAt: string
  updatedAt: string
  exercises: WorkoutPlanExerciseDto[]
}

export interface WorkoutPlanInput {
  name: string
  description?: string | null
  exercises: WorkoutPlanExerciseInput[]
}

export interface ScheduleEntryDto {
  dayOfWeek: number
  workoutPlanId: string | null
  workoutPlanName: string | null
}

export type WorkoutSessionStatus = 'InProgress' | 'Completed' | 'Canceled' | 'Paused'
export type WorkoutSetStatus = 'Planned' | 'Completed' | 'Skipped'

export interface WorkoutSetDto {
  id: string
  order: number
  plannedReps: string | null
  plannedLoad: number | null
  reps: number | null
  load: number | null
  status: WorkoutSetStatus
  notes: string | null
}

export interface WorkoutSessionExerciseDto {
  id: string
  exerciseId: string | null
  exerciseName: string
  muscleGroup: string | null
  order: number
  restSeconds: number | null
  notes: string | null
  sets: WorkoutSetDto[]
}

export interface LastSetRecordDto {
  order: number
  reps: number | null
  load: number | null
  status: WorkoutSetStatus
}

export interface LastExerciseRecordDto {
  startedAt: string
  workoutPlanName: string
  sets: LastSetRecordDto[]
}

export interface WorkoutSessionSummaryDto {
  id: string
  workoutPlanId: string
  workoutPlanName: string
  status: WorkoutSessionStatus
  startedAt: string
  finishedAt: string | null
  durationSeconds: number | null
  exerciseCount: number
}

export interface WorkoutSessionDetailDto {
  id: string
  workoutPlanId: string
  workoutPlanName: string
  status: WorkoutSessionStatus
  startedAt: string
  pausedAt: string | null
  pausedDurationSeconds: number
  elapsedSeconds: number
  finishedAt: string | null
  durationSeconds: number | null
  sessionNotes: string | null
  exercises: WorkoutSessionExerciseDto[]
}

export interface UpdateWorkoutSetItemInput {
  id: string
  reps?: number | null
  load?: number | null
  status: WorkoutSetStatus
  notes?: string | null
}

export interface UpdateWorkoutSessionExerciseInput {
  notes?: string | null
  sets: UpdateWorkoutSetItemInput[]
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface HistorySessionDto {
  id: string
  workoutPlanId: string
  workoutPlanName: string
  status: WorkoutSessionStatus
  startedAt: string
  finishedAt: string | null
  durationSeconds: number | null
  exerciseCount: number
  completedSets: number
  totalSets: number
  totalVolume: number
  sessionNotes: string | null
}

export interface FrequencyPeriodDto {
  key: string
  label: string
  sessions: number
}

export interface ExerciseProgressDto {
  exerciseId: string | null
  exerciseName: string
  sessions: number
  totalSets: number
  completedSets: number
  totalReps: number
  totalVolume: number
  bestLoad: number | null
  bestReps: number | null
  lastTrainedAt: string | null
}

export interface ProgressComparisonDto {
  currentSessions: number
  previousSessions: number
  currentVolume: number
  previousVolume: number
  currentSets: number
  previousSets: number
}

export interface ProgressSummaryDto {
  totalSessions: number
  totalSets: number
  completedSets: number
  totalReps: number
  totalVolume: number
  sessionsThisWeek: number
  sessionsThisMonth: number
  averageDurationSeconds: number | null
  weeklyFrequency: FrequencyPeriodDto[]
  monthlyFrequency: FrequencyPeriodDto[]
  exercises: ExerciseProgressDto[]
  comparison: ProgressComparisonDto
}

export interface ExerciseHistoryPointDto {
  sessionId: string
  startedAt: string
  workoutPlanName: string
  completedSets: number
  totalReps: number
  totalVolume: number
  bestLoad: number | null
  bestReps: number | null
}

export interface ExerciseHistoryDto {
  exerciseId: string
  exerciseName: string
  sessions: number
  totalSets: number
  completedSets: number
  totalReps: number
  totalVolume: number
  bestLoad: number | null
  bestReps: number | null
  points: ExerciseHistoryPointDto[]
}
