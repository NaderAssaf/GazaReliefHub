import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { familyApi } from '../../services/api'

export default function HomePage() {
  const navigate = useNavigate()
  const [nationalId, setNationalId] = useState('')
  const [pinCode, setPinCode] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  const handleLogin = async () => {
    if (!nationalId || !pinCode) {
      setError('الرجاء إدخال رقم الهوية وكلمة السر')
      return
    }
    setLoading(true)
    setError('')
    try {
      const response = await familyApi.login(nationalId, pinCode)
      const family = response.data.data
      localStorage.setItem('familyId', family.id)
      navigate(`/family/${family.id}`)
    } catch {
      setError('رقم الهوية أو كلمة السر غير صحيحة')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="min-h-screen bg-gray-100 flex items-center justify-center p-4" dir="rtl">
      <div className="bg-white rounded-2xl shadow-lg w-full max-w-md p-8">

        {/* Logo */}
        <div className="text-center mb-8">
          <div className="w-16 h-16 bg-blue-50 rounded-full flex items-center justify-center mx-auto mb-4 text-3xl">
            🕊️
          </div>
          <h1 className="text-2xl font-bold text-primary">Gaza Relief Hub</h1>
          <p className="text-gray-400 text-sm mt-1">منصة توزيع المساعدات الإنسانية</p>
        </div>

        {/* رقم الهوية */}
        <div className="mb-4">
          <label className="block text-sm font-semibold text-gray-700 mb-2">
            رقم الهوية الوطنية
          </label>
          <input
            type="text"
            maxLength={9}
            value={nationalId}
            onChange={e => setNationalId(e.target.value.replace(/\D/g, ''))}
            placeholder="أدخل رقم الهوية (9 أرقام)"
            className="w-full px-4 py-3 border border-gray-200 rounded-xl text-right focus:outline-none focus:border-blue-400 text-gray-800"
          />
        </div>

        {/* PIN */}
        <div className="mb-6">
          <label className="block text-sm font-semibold text-gray-700 mb-2">
            كلمة السر (4 أرقام)
          </label>
          <input
            type="password"
            maxLength={4}
            value={pinCode}
            onChange={e => setPinCode(e.target.value.replace(/\D/g, ''))}
            placeholder="• • • •"
            className="w-full px-4 py-3 border border-gray-200 rounded-xl text-center tracking-widest text-xl focus:outline-none focus:border-blue-400"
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
          className="w-full bg-primary hover:bg-primary-dark text-white font-bold py-3 rounded-xl mb-3 transition-colors disabled:opacity-50"
        >
          {loading ? '⏳ جاري التحقق...' : '🔐 دخول'}
        </button>

        {/* تسجيل */}
        <button
          onClick={() => navigate('/register')}
          className="w-full border-2 border-primary text-primary font-bold py-3 rounded-xl hover:bg-blue-50 transition-colors"
        >
          ✏️ تسجيل عائلة جديدة
        </button>
        <button
  onClick={() => navigate('/volunteer-register')}
  className="w-full border-2 border-gray-300 text-gray-600 font-bold py-3 rounded-xl hover:bg-gray-50 transition-colors mt-2"
>
  🤝 التسجيل كمتطوع
</button>

        {/* رابط الإدارة */}
        <p className="text-center mt-5">
          <span
            onClick={() => navigate('/admin/login')}
            className="text-gray-400 text-sm cursor-pointer hover:text-blue-600 underline"
          >
            دخول موظفي المؤسسة
          </span>
        </p>
      </div>
    </div>
  )
}