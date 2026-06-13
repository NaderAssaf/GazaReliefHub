import { useEffect, useState } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { familyApi, aidRequestApi } from '../../services/api'

interface FamilyMember {
  id: string
  fullName: string
  nationalId: string
  age: number
  gender: number
  isHeadOfFamily: boolean
  specialCase: number
}

interface Family {
  id: string
  familyHeadName: string
  nationalId: string
  phoneNumber: string
  governorate: string
  area: string
  camp?: string
  membersCount: number
  specialCase: number
  isVerified: boolean
  registeredAt: string
  members: FamilyMember[]
}

interface AidRequest {
  id: string
  aidType: number
  status: number
  requestedAt: string
  monthYear: string
  notes?: string
  rejectionReason?: string
}

const aidTypeLabels: Record<number, string> = {
  1: '🍞 غذاء', 2: '💊 طبي', 3: '💰 مالي',
  4: '🏠 مأوى', 5: '👕 ملابس', 6: '📚 تعليم',
  7: '🚨 طوارئ', 8: '💧 مياه', 9: '⚡ كهرباء'
}

const statusConfig: Record<number, { label: string, color: string }> = {
  1: { label: '⏳ بانتظار المراجعة', color: 'bg-yellow-50 text-yellow-700 border-yellow-200' },
  2: { label: '✅ تمت الموافقة', color: 'bg-green-50 text-green-700 border-green-200' },
  3: { label: '❌ مرفوض', color: 'bg-red-50 text-red-700 border-red-200' },
  4: { label: '📦 تم التوزيع', color: 'bg-blue-50 text-blue-700 border-blue-200' },
}

const specialCaseLabels: Record<number, string> = {
  0: '', 1: '👩 أرملة', 2: '♿ معاق',
  3: '🏥 مريض مزمن', 4: '👶 يتيم'
}

export default function FamilyPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [family, setFamily] = useState<Family | null>(null)
  const [requests, setRequests] = useState<AidRequest[]>([])
  const [loading, setLoading] = useState(true)
  const [activeTab, setActiveTab] = useState<'info' | 'members' | 'requests'>('info')
  const [showRequestModal, setShowRequestModal] = useState(false)
  const [newRequest, setNewRequest] = useState({ aidType: 1, notes: '' })
  const [requestLoading, setRequestLoading] = useState(false)
  const [requestError, setRequestError] = useState('')
  const [requestSuccess, setRequestSuccess] = useState('')

  useEffect(() => {
    const fetchData = async () => {
      if (!id) return
      try {
        const [familyRes, requestsRes] = await Promise.all([
          familyApi.getById(id),
          aidRequestApi.getByFamily(id)
        ])
        setFamily(familyRes.data.data)
        setRequests(requestsRes.data.data)
      } catch {
        navigate('/')
      } finally {
        setLoading(false)
      }
    }
    fetchData()
  }, [id])

  const handleSubmitRequest = async () => {
    setRequestError('')
    setRequestLoading(true)
    try {
      await aidRequestApi.create({
        familyId: id,
        aidType: newRequest.aidType,
        notes: newRequest.notes || null
      })
      setRequestSuccess('تم تقديم الطلب بنجاح! سيتم مراجعته من قبل الفريق.')
      setShowRequestModal(false)
      setNewRequest({ aidType: 1, notes: '' })
      // تحديث قائمة الطلبات
      const res = await aidRequestApi.getByFamily(id!)
      setRequests(res.data.data)
      setTimeout(() => setRequestSuccess(''), 4000)
    } catch (err: any) {
      setRequestError(err.response?.data?.message || 'حدث خطأ في تقديم الطلب')
    } finally {
      setRequestLoading(false)
    }
  }

  if (loading) return (
    <div className="min-h-screen bg-gray-100 flex items-center justify-center">
      <div className="text-center text-gray-400">
        <div className="text-5xl mb-4">⏳</div>
        <p>جاري التحميل...</p>
      </div>
    </div>
  )

  if (!family) return null

  return (
    <div className="min-h-screen bg-gray-100" dir="rtl">

      {/* Header */}
      <div className="bg-primary text-white">
        <div className="max-w-3xl mx-auto px-4 py-6">
          <div className="flex items-center justify-between mb-4">
            <button onClick={() => navigate('/')}
              className="text-blue-200 hover:text-white text-sm flex items-center gap-1">
              → العودة للرئيسية
            </button>
            <span className="text-blue-200 text-xs">
              🕊️ Gaza Relief Hub
            </span>
          </div>
          <div className="flex items-center gap-4">
            <div className="w-14 h-14 bg-blue-700 rounded-full flex items-center justify-center text-2xl font-bold">
              {family.familyHeadName.charAt(0)}
            </div>
            <div>
              <h1 className="text-xl font-bold">{family.familyHeadName}</h1>
              <p className="text-blue-200 text-sm mt-0.5">
                📍 {family.governorate} — {family.area}
                {family.camp && ` — ${family.camp}`}
              </p>
            </div>
            <div className="mr-auto">
              {family.isVerified ? (
                <span className="bg-green-500 text-white text-xs px-3 py-1 rounded-full">✅ موثّق</span>
              ) : (
                <span className="bg-yellow-500 text-white text-xs px-3 py-1 rounded-full">⏳ بانتظار التوثيق</span>
              )}
            </div>
          </div>
        </div>

        {/* Tabs */}
        <div className="max-w-3xl mx-auto px-4 flex gap-1 pb-0">
          {[
            { key: 'info', label: '📋 البيانات' },
            { key: 'members', label: `👥 الأفراد (${family.membersCount})` },
            { key: 'requests', label: `📦 الطلبات (${requests.length})` },
          ].map(tab => (
            <button key={tab.key}
              onClick={() => setActiveTab(tab.key as any)}
              className={`px-5 py-3 text-sm font-semibold rounded-t-xl transition-colors ${
                activeTab === tab.key
                  ? 'bg-white text-primary'
                  : 'text-blue-200 hover:text-white'
              }`}>
              {tab.label}
            </button>
          ))}
        </div>
      </div>

      {/* Content */}
      <div className="max-w-3xl mx-auto px-4 py-6">

        {/* رسالة نجاح */}
        {requestSuccess && (
          <div className="bg-green-50 border border-green-200 text-green-700 rounded-xl px-4 py-3 text-sm mb-4">
            ✅ {requestSuccess}
          </div>
        )}

        {/* ===== tab: info ===== */}
        {activeTab === 'info' && (
          <div className="bg-white rounded-2xl shadow-sm p-6">
            <h2 className="text-lg font-bold text-gray-800 mb-5">بيانات العائلة</h2>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-y-4 gap-x-8">
              <div>
                <p className="text-xs text-gray-400 mb-1">رقم الهوية</p>
                <p className="font-mono font-semibold text-gray-800">{family.nationalId}</p>
              </div>
              <div>
                <p className="text-xs text-gray-400 mb-1">رقم الهاتف</p>
                <p className="font-semibold text-gray-800">{family.phoneNumber}</p>
              </div>
              <div>
                <p className="text-xs text-gray-400 mb-1">المحافظة</p>
                <p className="font-semibold text-gray-800">{family.governorate}</p>
              </div>
              <div>
                <p className="text-xs text-gray-400 mb-1">المنطقة</p>
                <p className="font-semibold text-gray-800">{family.area}</p>
              </div>
              {family.camp && (
                <div>
                  <p className="text-xs text-gray-400 mb-1">المخيم</p>
                  <p className="font-semibold text-gray-800">{family.camp}</p>
                </div>
              )}
              <div>
                <p className="text-xs text-gray-400 mb-1">عدد الأفراد</p>
                <p className="font-semibold text-gray-800">{family.membersCount} فرد</p>
              </div>
              {family.specialCase > 0 && (
                <div>
                  <p className="text-xs text-gray-400 mb-1">الحالة الخاصة</p>
                  <p className="font-semibold text-gray-800">{specialCaseLabels[family.specialCase]}</p>
                </div>
              )}
              <div>
                <p className="text-xs text-gray-400 mb-1">تاريخ التسجيل</p>
                <p className="font-semibold text-gray-800">
                  {new Date(family.registeredAt).toLocaleDateString('ar-PS')}
                </p>
              </div>
            </div>

            {/* زر طلب مساعدة */}
            <div className="mt-6 pt-5 border-t border-gray-100">
              <button
                onClick={() => setShowRequestModal(true)}
                className="w-full bg-primary hover:bg-primary-dark text-white font-bold py-3 rounded-xl transition-colors"
              >
                📋 تقديم طلب مساعدة
              </button>
            </div>
          </div>
        )}

        {/* ===== tab: members ===== */}
        {activeTab === 'members' && (
          <div className="space-y-3">
            {family.members.map((member, i) => (
              <div key={member.id}
                className={`bg-white rounded-2xl shadow-sm p-5 ${
                  member.isHeadOfFamily ? 'border-2 border-blue-200' : ''
                }`}>
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-3">
                    <div className={`w-10 h-10 rounded-full flex items-center justify-center text-sm font-bold ${
                      member.isHeadOfFamily ? 'bg-primary text-white' : 'bg-gray-100 text-gray-600'
                    }`}>
                      {i + 1}
                    </div>
                    <div>
                      <p className="font-semibold text-gray-800">
                        {member.fullName}
                        {member.isHeadOfFamily && (
                          <span className="mr-2 text-xs bg-primary text-white px-2 py-0.5 rounded-full">
                            رب العائلة
                          </span>
                        )}
                      </p>
                      <p className="text-xs text-gray-400 mt-0.5">
                        {member.nationalId} | {member.gender === 1 ? '👨 ذكر' : '👩 أنثى'} | {member.age} سنة
                      </p>
                    </div>
                  </div>
                  {member.specialCase > 0 && (
                    <span className="text-xs bg-orange-50 text-orange-700 px-3 py-1 rounded-full">
                      {specialCaseLabels[member.specialCase]}
                    </span>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}

        {/* ===== tab: requests ===== */}
        {activeTab === 'requests' && (
          <div>
            <div className="flex justify-between items-center mb-4">
              <h2 className="text-lg font-bold text-gray-800">طلبات المساعدة</h2>
              <button
                onClick={() => setShowRequestModal(true)}
                className="bg-primary hover:bg-primary-dark text-white text-sm font-semibold px-4 py-2 rounded-xl">
                ➕ طلب جديد
              </button>
            </div>

            {requests.length === 0 ? (
              <div className="bg-white rounded-2xl shadow-sm p-10 text-center text-gray-400">
                <div className="text-4xl mb-3">📋</div>
                <p>لا توجد طلبات مقدّمة بعد</p>
                <button onClick={() => setShowRequestModal(true)}
                  className="mt-4 bg-primary text-white text-sm px-5 py-2 rounded-xl">
                  تقديم أول طلب
                </button>
              </div>
            ) : (
              <div className="space-y-3">
                {requests.map(req => (
                  <div key={req.id} className="bg-white rounded-2xl shadow-sm p-5">
                    <div className="flex items-center justify-between mb-2">
                      <span className="font-semibold text-gray-800">
                        {aidTypeLabels[req.aidType]}
                      </span>
                      <span className={`text-xs px-3 py-1 rounded-full border font-medium ${statusConfig[req.status]?.color}`}>
                        {statusConfig[req.status]?.label}
                      </span>
                    </div>
                    {req.notes && (
                      <p className="text-sm text-gray-500 mb-2">💬 {req.notes}</p>
                    )}
                    {req.rejectionReason && (
                      <p className="text-sm text-red-500 mb-2">❌ سبب الرفض: {req.rejectionReason}</p>
                    )}
                    <p className="text-xs text-gray-400">
                      📅 {new Date(req.requestedAt).toLocaleDateString('ar-PS')}
                    </p>
                  </div>
                ))}
              </div>
            )}
          </div>
        )}
      </div>

      {/* Modal طلب مساعدة */}
      {showRequestModal && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl p-6 w-full max-w-md" dir="rtl">
            <h3 className="text-lg font-bold text-gray-800 mb-5">📋 تقديم طلب مساعدة</h3>

            <div className="mb-4">
              <label className="block text-sm font-semibold text-gray-700 mb-2">
                نوع المساعدة المطلوبة *
              </label>
              <select
                value={newRequest.aidType}
                onChange={e => setNewRequest({ ...newRequest, aidType: Number(e.target.value) })}
                className="w-full px-4 py-3 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400"
              >
                {Object.entries(aidTypeLabels).map(([k, v]) => (
                  <option key={k} value={k}>{v}</option>
                ))}
              </select>
            </div>

            <div className="mb-5">
              <label className="block text-sm font-semibold text-gray-700 mb-2">
                ملاحظات إضافية (اختياري)
              </label>
              <textarea
                value={newRequest.notes}
                onChange={e => setNewRequest({ ...newRequest, notes: e.target.value })}
                placeholder="اكتب أي تفاصيل إضافية..."
                className="w-full px-4 py-3 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400 h-24 resize-none"
              />
            </div>

            {requestError && (
              <div className="bg-red-50 border border-red-200 text-red-600 rounded-lg px-4 py-3 text-sm text-center mb-4">
                ⚠️ {requestError}
              </div>
            )}

            <div className="flex gap-3">
              <button onClick={() => { setShowRequestModal(false); setRequestError('') }}
                className="flex-1 border-2 border-gray-200 text-gray-600 font-semibold py-3 rounded-xl hover:bg-gray-50">
                إلغاء
              </button>
              <button
                onClick={handleSubmitRequest}
                disabled={requestLoading}
                className="flex-1 bg-primary hover:bg-primary-dark text-white font-semibold py-3 rounded-xl disabled:opacity-50">
                {requestLoading ? '⏳ جاري الإرسال...' : '📋 تقديم الطلب'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}