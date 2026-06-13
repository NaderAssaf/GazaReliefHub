import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { authApi } from '../../services/api'
import { useAuth } from '../../context/AuthContext'

export default function AdminLoginPage() {
  const navigate = useNavigate()
  const { login } = useAuth()
  const [nationalId, setNationalId] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  const handleLogin = async () => {
    if (!nationalId || !password) {
      setError('الرجاء إدخال رقم الهوية وكلمة السر')
      return
    }
    setLoading(true)
    setError('')
    try {
      const response = await authApi.login(nationalId, password)
      const { accessToken, refreshToken, user } = response.data.data
      login(accessToken, refreshToken, user)
      navigate('/admin/dashboard')
    } catch {
      setError('رقم الهوية أو كلمة السر غير صحيحة')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="min-h-screen bg-gray-900 flex items-center justify-center p-4" dir="rtl">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md p-8">

        {/* Logo */}
        <div className="text-center mb-8">
          <div className="w-16 h-16 bg-primary rounded-full flex items-center justify-center mx-auto mb-4 text-3xl">
            🏛️
          </div>
          <h1 className="text-2xl font-bold text-gray-800">لوحة الإدارة</h1>
          <p className="text-gray-400 text-sm mt-1">Gaza Relief Hub — دخول الموظفين</p>
        </div>

        {/* رقم الهوية */}
        <div className="mb-4">
          <label className="block text-sm font-semibold text-gray-700 mb-2">
            رقم الهوية
          </label>
          <input
            type="text"
            maxLength={9}
            value={nationalId}
            onChange={e => setNationalId(e.target.value.replace(/\D/g, ''))}
            placeholder="أدخل رقم الهوية"
            className="w-full px-4 py-3 border border-gray-200 rounded-xl text-right focus:outline-none focus:border-blue-400 text-gray-800"
          />
        </div>

        {/* كلمة السر */}
        <div className="mb-6">
          <label className="block text-sm font-semibold text-gray-700 mb-2">
            كلمة السر
          </label>
          <input
            type="password"
            value={password}
            onChange={e => setPassword(e.target.value)}
            placeholder="أدخل كلمة السر"
            onKeyDown={e => e.key === 'Enter' && handleLogin()}
            className="w-full px-4 py-3 border border-gray-200 rounded-xl text-right focus:outline-none focus:border-blue-400 text-gray-800"
          />
        </div>

        {/* خطأ */}
        {error && (
          <div className="bg-red-50 border border-red-200 text-red-600 rounded-lg px-4 py-3 text-sm text-center mb-4">
            ⚠️ {error}
          </div>
        )}

        {/* دخول */}
        <button
          onClick={handleLogin}
          disabled={loading}
          className="w-full bg-primary hover:bg-primary-dark text-white font-bold py-3 rounded-xl transition-colors disabled:opacity-50"
        >
          {loading ? '⏳ جاري التحقق...' : '🔐 دخول'}
        </button>

        <p className="text-center mt-5">
          <span onClick={() => navigate('/')}
            className="text-gray-400 text-sm cursor-pointer hover:text-blue-600 underline">
            العودة للموقع الرئيسي
          </span>
        </p>
      </div>
    </div>
  )
}