import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import { Toaster } from 'sonner'
import './index.css'
import { AuthProvider } from './auth/AuthContext'
import { AppLayout } from './components/AppLayout'
import { ProtectedRoute } from './components/ProtectedRoute'
import { Dashboard } from './pages/Dashboard'
import { ExerciseDetail } from './pages/ExerciseDetail'
import { Exercises } from './pages/Exercises'
import { History } from './pages/History'
import { Login } from './pages/Login'
import { NotFound } from './pages/NotFound'
import { Profile } from './pages/Profile'
import { Progress } from './pages/Progress'
import { Register } from './pages/Register'
import { Schedule } from './pages/Schedule'
import { WorkoutPlanDetail } from './pages/WorkoutPlanDetail'
import { WorkoutPlans } from './pages/WorkoutPlans'
import { WorkoutSession } from './pages/WorkoutSession'

const router = createBrowserRouter([
  { path: '/login', element: <Login /> },
  { path: '/registro', element: <Register /> },
  {
    element: (
      <ProtectedRoute>
        <AppLayout />
      </ProtectedRoute>
    ),
    children: [
      { path: '/', element: <Dashboard /> },
      { path: '/treinos', element: <WorkoutPlans /> },
      { path: '/treinos/:planId', element: <WorkoutPlanDetail /> },
      { path: '/exercicios', element: <Exercises /> },
      { path: '/exercicios/:exerciseId', element: <ExerciseDetail /> },
      { path: '/calendario', element: <Schedule /> },
      { path: '/treino/:sessionId', element: <WorkoutSession /> },
      { path: '/historico', element: <History /> },
      { path: '/evolucao', element: <Progress /> },
      { path: '/perfil', element: <Profile /> },
      { path: '*', element: <NotFound /> },
    ],
  },
])

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <AuthProvider>
      <RouterProvider router={router} />
      <Toaster theme="dark" position="top-right" richColors closeButton />
    </AuthProvider>
  </StrictMode>,
)
