import { Routes, Route, Navigate } from 'react-router-dom'
import { AuthGuard } from './hooks/useAuthGuard'
import { LoginPage } from './features/auth/pages/LoginPage'
import { RegisterPage } from './features/auth/pages/RegisterPage'
import { CustomersListPage } from './features/customers/pages/CustomersListPage'
import { MainLayout } from './components/layout/MainLayout'

function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route element={<AuthGuard />}>
        <Route element={<MainLayout />}>
          <Route path="/" element={<Navigate to="/customers" replace />} />
          <Route path="/customers" element={<CustomersListPage />} />
        </Route>
      </Route>
    </Routes>
  )
}

export default App
