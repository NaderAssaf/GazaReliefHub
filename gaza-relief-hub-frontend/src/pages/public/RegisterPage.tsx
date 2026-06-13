import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { familyApi } from '../../services/api'

interface MemberForm {
  fullName: string
  nationalId: string
  dateOfBirth: string
  gender: number
  isHeadOfFamily: boolean
  specialCase: number
  specialCaseDetails: string
}

const initialMember: MemberForm = {
  fullName: '',
  nationalId: '',
  dateOfBirth: '',
  gender: 1,
  isHeadOfFamily: false,
  specialCase: 0,
  specialCaseDetails: ''
}

export default function RegisterPage() {
  const navigate = useNavigate()
  const [step, setStep] = useState(1)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const [family, setFamily] = useState({
    familyHeadName: '',
    nationalId: '',
    pinCode: '',
    confirmPin: '',
    phoneNumber: '',
    governorate: '',
    area: '',
    camp: '',
    specialCase: 0,
    specialCaseDetails: '',
  })

  const [members, setMembers] = useState<MemberForm[]>([])
  const [currentMember, setCurrentMember] = useState<MemberForm>(initialMember)

  const handleNextStep = () => {
    setError('')
    if (!family.familyHeadName) return setError('اسم رب العائلة مطلوب')
    if (family.nationalId.length !== 9) return setError('رقم الهوية يجب أن يكون 9 أرقام')
    if (family.pinCode.length !== 4) return setError('كلمة السر يجب أن تكون 4 أرقام')
    if (family.pinCode !== family.confirmPin) return setError('كلمة السر غير متطابقة')
    if (!family.phoneNumber) return setError('رقم الهاتف مطلوب')
    if (!family.governorate) return setError('المحافظة مطلوبة')
    if (!family.area) return setError('المنطقة مطلوبة')
    setStep(2)
  }

  const handleAddMember = () => {
    setError('')
    if (!currentMember.fullName) return setError('اسم الفرد مطلوب')
    if (currentMember.nationalId.length !== 9) return setError('رقم هوية الفرد يجب أن يكون 9 أرقام')
    if (!currentMember.dateOfBirth) return setError('تاريخ الميلاد مطلوب')
    if (members.some(m => m.nationalId === currentMember.nationalId))
      return setError('رقم الهوية هذا مضاف مسبقاً')
    setMembers([...members, currentMember])
    setCurrentMember(initialMember)
  }

  const handleSubmit = async () => {
    setError('')
    if (members.length === 0) return setError('يجب إضافة فرد واحد على الأقل')
    if (members.filter(m => m.isHeadOfFamily).length !== 1)
      return setError('يجب تحديد رب عائلة واحد فقط')
    setLoading(true)
    try {
      await familyApi.register({
        familyHeadName: family.familyHeadName,
        nationalId: family.nationalId,
        pinCode: family.pinCode,
        phoneNumber: family.phoneNumber,
        governorate: family.governorate,
        area: family.area,
        camp: family.camp || null,
        specialCase: family.specialCase,
        specialCaseDetails: family.specialCaseDetails || null,
        members: members.map(m => ({
          fullName: m.fullName,
          nationalId: m.nationalId,
          dateOfBirth: m.dateOfBirth,
          gender: m.gender,
          isHeadOfFamily: m.isHeadOfFamily,
          specialCase: m.specialCase,
          specialCaseDetails: m.specialCaseDetails || null
        }))
      })
      navigate('/', { state: { message: 'تم التسجيل بنجاح! يمكنك الدخول الآن.' } })
    } catch (err: any) {
      setError(err.response?.data?.message || 'حدث خطأ في التسجيل')
    } finally {
      setLoading(false)
    }
  }

  const inputClass = "w-full px-4 py-3 border border-gray-200 rounded-xl text-right focus:outline-none focus:border-blue-400 text-gray-800 text-sm"
  const labelClass = "block text-sm font-semibold text-gray-700 mb-2"

  return (
    <div className="min-h-screen bg-gray-100 py-8 px-4" dir="rtl">
      <div className="max-w-2xl mx-auto bg-white rounded-2xl shadow-lg overflow-hidden">

        {/* Header */}
        <div className="bg-primary px-6 py-5 text-white text-center">
          <h1 className="text-xl font-bold">تسجيل عائلة جديدة</h1>
          <p className="text-blue-200 text-sm mt-1">Gaza Relief Hub — منصة توزيع المساعدات</p>
        </div>

        {/* Steps */}
        <div className="flex border-b border-gray-100">
          {[{ num: 1, label: 'بيانات العائلة' }, { num: 2, label: 'أفراد العائلة' }].map(s => (
            <div key={s.num} className={`flex-1 py-4 text-center border-b-2 transition-colors ${
              step === s.num ? 'border-primary bg-blue-50' : 'border-transparent'
            }`}>
              <span className={`inline-block w-6 h-6 rounded-full text-xs font-bold leading-6 ml-2 ${
                step >= s.num ? 'bg-primary text-white' : 'bg-gray-200 text-gray-500'
              }`}>{s.num}</span>
              <span className={`text-sm font-semibold ${
                step === s.num ? 'text-primary' : 'text-gray-400'
              }`}>{s.label}</span>
            </div>
          ))}
        </div>

        <div className="p-6">

          {/* ===== STEP 1 ===== */}
          {step === 1 && (
            <div>
              <h2 className="text-primary font-bold text-base mb-4">📋 بيانات رب العائلة</h2>

              <div className="mb-4">
                <label className={labelClass}>الاسم الكامل *</label>
                <input className={inputClass} placeholder="أدخل الاسم الكامل"
                  value={family.familyHeadName}
                  onChange={e => setFamily({ ...family, familyHeadName: e.target.value })} />
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
                <div>
                  <label className={labelClass}>رقم الهوية * (9 أرقام)</label>
                  <input className={inputClass} placeholder="123456789" maxLength={9}
                    value={family.nationalId}
                    onChange={e => setFamily({ ...family, nationalId: e.target.value.replace(/\D/g, '') })} />
                </div>
                <div>
                  <label className={labelClass}>رقم الهاتف *</label>
                  <input className={inputClass} placeholder="0599123456"
                    value={family.phoneNumber}
                    onChange={e => setFamily({ ...family, phoneNumber: e.target.value })} />
                </div>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
                <div>
                  <label className={labelClass}>كلمة السر * (4 أرقام)</label>
                  <input className={inputClass} type="password" maxLength={4} placeholder="• • • •"
                    value={family.pinCode}
                    onChange={e => setFamily({ ...family, pinCode: e.target.value.replace(/\D/g, '') })} />
                </div>
                <div>
                  <label className={labelClass}>تأكيد كلمة السر *</label>
                  <input className={inputClass} type="password" maxLength={4} placeholder="• • • •"
                    value={family.confirmPin}
                    onChange={e => setFamily({ ...family, confirmPin: e.target.value.replace(/\D/g, '') })} />
                </div>
              </div>

              <h2 className="text-primary font-bold text-base mb-4 mt-6">📍 الموقع الجغرافي</h2>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
                <div>
                  <label className={labelClass}>المحافظة *</label>
                  <select className={inputClass}
                    value={family.governorate}
                    onChange={e => setFamily({ ...family, governorate: e.target.value })}>
                    <option value="">اختر المحافظة</option>
                    <option value="غزة">غزة</option>
                    <option value="الشمال">الشمال</option>
                    <option value="الوسطى">الوسطى</option>
                    <option value="خانيونس">خانيونس</option>
                    <option value="رفح">رفح</option>
                  </select>
                </div>
                <div>
                  <label className={labelClass}>المنطقة / الحي *</label>
                  <input className={inputClass} placeholder="اسم المنطقة أو الحي"
                    value={family.area}
                    onChange={e => setFamily({ ...family, area: e.target.value })} />
                </div>
              </div>

              <div className="mb-4">
                <label className={labelClass}>المخيم (اختياري)</label>
                <input className={inputClass} placeholder="اسم المخيم إن وجد"
                  value={family.camp}
                  onChange={e => setFamily({ ...family, camp: e.target.value })} />
              </div>

              <div className="mb-4">
                <label className={labelClass}>الحالة الخاصة</label>
                <select className={inputClass}
                  value={family.specialCase}
                  onChange={e => setFamily({ ...family, specialCase: Number(e.target.value) })}>
                  <option value={0}>لا توجد حالة خاصة</option>
                  <option value={1}>أرملة</option>
                  <option value={2}>معاق</option>
                  <option value={3}>مريض مزمن</option>
                  <option value={4}>يتيم</option>
                </select>
              </div>

              {family.specialCase > 0 && (
                <div className="mb-4">
                  <label className={labelClass}>تفاصيل الحالة الخاصة</label>
                  <textarea className={`${inputClass} h-20 resize-none`}
                    placeholder="اكتب تفاصيل إضافية..."
                    value={family.specialCaseDetails}
                    onChange={e => setFamily({ ...family, specialCaseDetails: e.target.value })} />
                </div>
              )}
            </div>
          )}

          {/* ===== STEP 2 ===== */}
          {step === 2 && (
            <div>
              <h2 className="text-primary font-bold text-base mb-4">👥 إضافة أفراد العائلة</h2>

              {/* الأفراد المضافون */}
              {members.length > 0 && (
                <div className="mb-5">
                  <p className="text-gray-400 text-sm mb-2">الأفراد المضافون ({members.length})</p>
                  {members.map((m, i) => (
                    <div key={i} className={`flex justify-between items-center px-4 py-3 rounded-xl mb-2 ${
                      m.isHeadOfFamily ? 'bg-blue-50 border border-blue-200' : 'bg-gray-50'
                    }`}>
                      <div>
                        <span className="font-semibold text-gray-800">{m.fullName}</span>
                        {m.isHeadOfFamily && (
                          <span className="mr-2 text-xs bg-primary text-white px-2 py-0.5 rounded-full">
                            رب العائلة
                          </span>
                        )}
                        <p className="text-xs text-gray-400 mt-0.5">
                          {m.nationalId} — {m.gender === 1 ? 'ذكر' : 'أنثى'}
                        </p>
                      </div>
                      <button onClick={() => setMembers(members.filter((_, j) => j !== i))}
                        className="text-red-400 hover:text-red-600 text-lg font-bold">✕</button>
                    </div>
                  ))}
                </div>
              )}

              {/* نموذج إضافة فرد */}
              <div className="border-2 border-dashed border-gray-200 rounded-xl p-5 bg-gray-50">
                <p className="text-primary font-semibold text-sm mb-4">➕ إضافة فرد جديد</p>

                <div className="mb-4">
                  <label className={labelClass}>الاسم الكامل *</label>
                  <input className={inputClass} placeholder="اسم الفرد"
                    value={currentMember.fullName}
                    onChange={e => setCurrentMember({ ...currentMember, fullName: e.target.value })} />
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
                  <div>
                    <label className={labelClass}>رقم الهوية * (9 أرقام)</label>
                    <input className={inputClass} maxLength={9} placeholder="123456789"
                      value={currentMember.nationalId}
                      onChange={e => setCurrentMember({ ...currentMember, nationalId: e.target.value.replace(/\D/g, '') })} />
                  </div>
                  <div>
                    <label className={labelClass}>تاريخ الميلاد *</label>
                    <input className={inputClass} type="date"
                      value={currentMember.dateOfBirth}
                      onChange={e => setCurrentMember({ ...currentMember, dateOfBirth: e.target.value })} />
                  </div>
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
                  <div>
                    <label className={labelClass}>الجنس *</label>
                    <select className={inputClass}
                      value={currentMember.gender}
                      onChange={e => setCurrentMember({ ...currentMember, gender: Number(e.target.value) })}>
                      <option value={1}>ذكر</option>
                      <option value={2}>أنثى</option>
                    </select>
                  </div>
                  <div>
                    <label className={labelClass}>الحالة الخاصة</label>
                    <select className={inputClass}
                      value={currentMember.specialCase}
                      onChange={e => setCurrentMember({ ...currentMember, specialCase: Number(e.target.value) })}>
                      <option value={0}>لا توجد</option>
                      <option value={1}>أرملة</option>
                      <option value={2}>معاق</option>
                      <option value={3}>مريض مزمن</option>
                      <option value={4}>يتيم</option>
                    </select>
                  </div>
                </div>

                <label className="flex items-center gap-3 cursor-pointer mb-4">
                  <input type="checkbox"
                    checked={currentMember.isHeadOfFamily}
                    onChange={e => setCurrentMember({ ...currentMember, isHeadOfFamily: e.target.checked })}
                    className="w-4 h-4" />
                  <span className="text-sm text-gray-700 font-medium">هذا الفرد هو رب العائلة</span>
                </label>

                <button onClick={handleAddMember}
                  className="w-full bg-primary hover:bg-primary-dark text-white font-bold py-3 rounded-xl text-sm transition-colors">
                  ➕ إضافة الفرد
                </button>
              </div>
            </div>
          )}

          {/* خطأ */}
          {error && (
            <div className="bg-red-50 border border-red-200 text-red-600 rounded-lg px-4 py-3 text-sm text-center mt-4">
              ⚠️ {error}
            </div>
          )}

          {/* أزرار */}
          <div className="flex gap-3 mt-6">
            {step === 2 && (
              <button onClick={() => setStep(1)}
                className="flex-1 border-2 border-primary text-primary font-bold py-3 rounded-xl hover:bg-blue-50 transition-colors">
                ← رجوع
              </button>
            )}
            <button
              onClick={step === 1 ? handleNextStep : handleSubmit}
              disabled={loading}
              className="flex-1 bg-primary hover:bg-primary-dark text-white font-bold py-3 rounded-xl transition-colors disabled:opacity-50">
              {step === 1 ? 'التالي ←' : (loading ? '⏳ جاري التسجيل...' : '✅ إتمام التسجيل')}
            </button>
          </div>

          {step === 1 && (
            <p className="text-center mt-4">
              <span onClick={() => navigate('/')}
                className="text-blue-600 text-sm cursor-pointer hover:underline">
                لديك حساب؟ ادخل هنا
              </span>
            </p>
          )}
        </div>
      </div>
    </div>
  )
}