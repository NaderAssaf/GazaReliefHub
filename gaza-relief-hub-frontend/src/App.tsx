import { BrowserRouter, Routes, Route } from 'react-router-dom'
import { AuthProvider } from './context/AuthContext'
import ProtectedRoute from './components/common/ProtectedRoute'
import HomePage from './pages/public/HomePage'
import RegisterPage from './pages/public/RegisterPage'
import FamilyPage from './pages/public/FamilyPage'
import AdminLoginPage from './pages/admin/AdminLoginPage'
import DashboardPage from './pages/admin/DashboardPage'
import FamiliesPage from './pages/admin/FamiliesPage'
import RequestsPage from './pages/admin/RequestsPage'
import InventoryPage from './pages/admin/InventoryPage'
import VolunteersPage from './pages/admin/VolunteersPage'
import EmployeesPage from './pages/admin/EmployeesPage'
import DistributionsPage from './pages/admin/DistributionsPage'
import NotFoundPage from './pages/NotFoundPage'
import VolunteerRegisterPage from './pages/public/VolunteerRegisterPage'

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          {/* صفحات العائلة */}
          <Route path="/" element={<HomePage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/family/:id" element={<FamilyPage />} />

          {/* دخول الموظف */}
          <Route path="/admin/login" element={<AdminLoginPage />} />

          {/* صفحات الإدارة المحمية */}
          <Route path="/admin" element={<ProtectedRoute><DashboardPage /></ProtectedRoute>} />
          <Route path="/admin/dashboard" element={<ProtectedRoute><DashboardPage /></ProtectedRoute>} />
          <Route path="/admin/families" element={<ProtectedRoute><FamiliesPage /></ProtectedRoute>} />
          <Route path="/admin/requests" element={<ProtectedRoute><RequestsPage /></ProtectedRoute>} />
          <Route path="/admin/inventory" element={<ProtectedRoute><InventoryPage /></ProtectedRoute>} />
          <Route path="/admin/volunteers" element={<ProtectedRoute><VolunteersPage /></ProtectedRoute>} />
          <Route path="/admin/employees" element={<ProtectedRoute><EmployeesPage /></ProtectedRoute>} />
          <Route path="/admin/distributions" element={<ProtectedRoute><DistributionsPage /></ProtectedRoute>} />
           <Route path="/volunteer-register" element={<VolunteerRegisterPage />} />

          {/* 404 */}
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}

export default App