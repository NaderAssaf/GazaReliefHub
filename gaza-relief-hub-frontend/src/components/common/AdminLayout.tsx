import { useState } from 'react'
import { useNavigate, useLocation } from 'react-router-dom'
import { useAuth } from '../../context/AuthContext'

const menuItems = [
  { path: '/admin/dashboard', icon: '📊', label: 'لوحة التحكم' },
  { path: '/admin/families', icon: '👨‍👩‍👧‍👦', label: 'العائلات' },
  { path: '/admin/requests', icon: '📋', label: 'الطلبات' },
  { path: '/admin/distributions', icon: '📦', label: 'التوزيعات' },
  { path: '/admin/inventory', icon: '🏪', label: 'المخزون' },
  { path: '/admin/volunteers', icon: '🤝', label: 'المتطوعون' },
  { path: '/admin/employees', icon: '👔', label: 'الموظفون' },
]

export default function AdminLayout({ children }: { children: React.ReactNode }) {
  const navigate = useNavigate()
  const location = useLocation()
  const { user, logout } = useAuth()
  const [sidebarOpen, setSidebarOpen] = useState(false)

  const handleLogout = () => {
    logout()
    navigate('/admin/login')
  }

  return (
    // الحاوية بارتفاع الشاشة الكامل مع منع تمرير الصفحة كاملة — فقط المحتوى يتمرّر
    <div className="h-screen overflow-hidden bg-gray-100 flex" dir="rtl">

      {/* Overlay للموبايل */}
      {sidebarOpen && (
        <div
          className="fixed inset-0 bg-black/50 z-20 lg:hidden"
          onClick={() => setSidebarOpen(false)}
        />
      )}

      {/* Sidebar — يغطي كامل ارتفاع الشاشة (flex عمودي) */}
      <aside
        className={`
          fixed inset-y-0 right-0 w-64 bg-primary text-white z-30
          flex flex-col shrink-0
          transform transition-transform duration-300
          ${sidebarOpen ? 'translate-x-0' : 'translate-x-full'}
          lg:static lg:translate-x-0
        `}
      >
        {/* Logo (ثابت أعلى) */}
        <div className="p-6 border-b border-white/10 shrink-0">
          <h1 className="text-lg font-bold">🕊️ Gaza Relief Hub</h1>
          <p className="text-blue-200 text-xs mt-1">لوحة الإدارة</p>
        </div>

        {/* Menu (يتمدّد ويتمرّر عند الحاجة) */}
        <nav className="p-4 flex-1 overflow-y-auto">
          {menuItems.map(item => (
            <button
              key={item.path}
              onClick={() => { navigate(item.path); setSidebarOpen(false) }}
              className={`
                w-full flex items-center gap-3 px-4 py-3 rounded-xl mb-1 text-sm font-medium transition-colors text-right
                ${location.pathname === item.path
                  ? 'bg-white text-primary'
                  : 'text-blue-100 hover:bg-primary-dark'}
              `}
            >
              <span>{item.icon}</span>
              <span>{item.label}</span>
            </button>
          ))}
        </nav>

        {/* User Info (مثبّت دائماً في الأسفل) */}
        <div className="p-4 border-t border-white/10 shrink-0">
          <div className="flex items-center gap-3 mb-3">
            <div className="w-9 h-9 bg-primary-dark rounded-full flex items-center justify-center text-sm font-bold shrink-0">
              {user?.fullName?.charAt(0)}
            </div>
            <div className="min-w-0">
              <p className="text-sm font-semibold truncate">{user?.fullName}</p>
              <p className="text-blue-200 text-xs truncate">{user?.role}</p>
            </div>
          </div>
          <button
            onClick={handleLogout}
            className="w-full bg-primary-dark hover:bg-red-600 text-white text-sm py-2 rounded-lg transition-colors"
          >
            🚪 تسجيل خروج
          </button>
        </div>
      </aside>

      {/* Main Content */}
      <div className="flex-1 flex flex-col min-w-0">

        {/* Top Bar */}
        <header className="bg-white shadow-sm px-4 sm:px-6 py-4 flex items-center justify-between gap-3 shrink-0">
          <button
            onClick={() => setSidebarOpen(true)}
            className="lg:hidden text-gray-600 text-xl shrink-0"
            aria-label="فتح القائمة"
          >
            ☰
          </button>
          <h2 className="text-gray-800 font-semibold text-sm lg:text-base truncate">
            {menuItems.find(m => m.path === location.pathname)?.label || 'لوحة الإدارة'}
          </h2>
          <div className="text-gray-400 text-sm hidden lg:block shrink-0">
            {new Date().toLocaleDateString('ar-PS', {
              weekday: 'long', year: 'numeric',
              month: 'long', day: 'numeric'
            })}
          </div>
        </header>

        {/* Page Content (المنطقة الوحيدة القابلة للتمرير) */}
        <main className="flex-1 p-4 sm:p-6 overflow-y-auto">
          {children}
        </main>
      </div>
    </div>
  )
}
