import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { volunteerApi } from '../../services/api'

export default function VolunteerRegisterPage() {
  const navigate = useNavigate()
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState(false)

  const [form, setForm] = useState({
    fullName: '',
    nationalId: '',
    phoneNumber: '',
    gender: 1,
    address: '',
    preferredArea: '',
    skills: ''
  })

  const handleSubmit = async () => {
    setError('')
    if (!form.fullName) return setError('الاسم مطلوب')
    if (form.nationalId.length !== 9) return setError('رقم الهوية يجب أن يكون 9 أرقام')
    if (!form.phoneNumber) return setError('رقم الهاتف مطلوب')
    if (!form.address) return setError('العنوان مطلوب')
    if (!form.preferredArea) return setError('المنطقة المفضلة مطلوبة')

    setLoading(true)
    try {
      await volunteerApi.register(form)
      setSuccess(true)
    } catch (err: any) {
      setError(err.response?.data?.message || 'حدث خطأ في التسجيل')
    } finally {
      setLoading(false)
    }
  }

  const inputClass = "w-full px-4 py-3 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400 text-gray-800"
  const labelClass = "block text-sm font-semibold text-gray-700 mb-2"

  if (success) return (
    <div className="min-h-screen bg-gray-100 flex items-center justify-center p-4" dir="rtl">
      <div className="bg-white rounded-2xl shadow-lg p-10 text-center max-w-md w-full">
        <div className="text-6xl mb-4">🎉</div>
        <h2 className="text-2xl font-bold text-blue-900 mb-3">تم التسجيل بنجاح!</h2>
        <p className="text-gray-500 mb-6">
          شكراً لتطوعك! سيتم مراجعة طلبك من قبل الفريق وإخطارك قريباً.
        </p>
        <button onClick={() => navigate('/')}
          className="w-full bg-blue-900 hover:bg-blue-800 text-white font-bold py-3 rounded-xl">
          العودة للرئيسية
        </button>
      </div>
    </div>
  )

  return (
    <div className="min-h-screen bg-gray-100 py-8 px-4" dir="rtl">
      <div className="max-w-lg mx-auto bg-white rounded-2xl shadow-lg overflow-hidden">

        {/* Header */}
        <div className="bg-blue-900 px-6 py-5 text-white text-center">
          <h1 className="text-xl font-bold">🤝 تسجيل متطوع جديد</h1>
          <p className="text-blue-200 text-sm mt-1">Gaza Relief Hub — انضم لفريق التطوع</p>
        </div>

        <div className="p-6 space-y-4">
          <div>
            <label className={labelClass}>الاسم الكامل *</label>
            <input className={inputClass} placeholder="أدخل اسمك الكامل"
              value={form.fullName}
              onChange={e => setForm({ ...form, fullName: e.target.value })} />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className={labelClass}>رقم الهوية * (9 أرقام)</label>
              <input className={inputClass} maxLength={9} placeholder="123456789"
                value={form.nationalId}
                onChange={e => setForm({ ...form, nationalId: e.target.value.replace(/\D/g, '') })} />
            </div>
            <div>
              <label className={labelClass}>رقم الهاتف *</label>
              <input className={inputClass} placeholder="0599123456"
                value={form.phoneNumber}
                onChange={e => setForm({ ...form, phoneNumber: e.target.value })} />
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className={labelClass}>الجنس *</label>
              <select className={inputClass} value={form.gender}
                onChange={e => setForm({ ...form, gender: Number(e.target.value) })}>
                <option value={1}>ذكر</option>
                <option value={2}>أنثى</option>
              </select>
            </div>
            <div>
              <label className={labelClass}>المنطقة المفضلة *</label>
              <select className={inputClass} value={form.preferredArea}
                onChange={e => setForm({ ...form, preferredArea: e.target.value })}>
                <option value="">اختر المنطقة</option>
                <option value="غزة">غزة</option>
                <option value="الشمال">الشمال</option>
                <option value="الوسطى">الوسطى</option>
                <option value="خانيونس">خانيونس</option>
                <option value="رفح">رفح</option>
              </select>
            </div>
          </div>

          <div>
            <label className={labelClass}>العنوان السكني *</label>
            <input className={inputClass} placeholder="المنطقة، الحي"
              value={form.address}
              onChange={e => setForm({ ...form, address: e.target.value })} />
          </div>

          <div>
            <label className={labelClass}>المهارات (اختياري)</label>
            <textarea
              className={`${inputClass} h-20 resize-none`}
              placeholder="مثال: قيادة سيارة، إسعافات أولية، لغات..."
              value={form.skills}
              onChange={e => setForm({ ...form, skills: e.target.value })} />
          </div>

          {error && (
            <div className="bg-red-50 border border-red-200 text-red-600 rounded-lg px-4 py-3 text-sm text-center">
              ⚠️ {error}
            </div>
          )}

          <button onClick={handleSubmit} disabled={loading}
            className="w-full bg-blue-900 hover:bg-blue-800 text-white font-bold py-3 rounded-xl disabled:opacity-50 transition-colors">
            {loading ? '⏳ جاري التسجيل...' : '🤝 تسجيل كمتطوع'}
          </button>

          <p className="text-center">
            <span onClick={() => navigate('/')}
              className="text-blue-600 text-sm cursor-pointer hover:underline">
              العودة للرئيسية
            </span>
          </p>
        </div>
      </div>
    </div>
  )
}
