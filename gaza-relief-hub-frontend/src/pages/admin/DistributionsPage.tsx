import { useEffect, useState } from 'react'
import AdminLayout from '../../components/common/AdminLayout'
import { distributionApi, volunteerApi, aidRequestApi } from '../../services/api'

interface Distribution {
  id: string
  familyHeadName: string
  volunteerName: string
  aidType: number
  quantity: number
  unit: string
  distributedAt: string
  notes?: string
}

interface Volunteer {
  id: string
  fullName: string
}

interface AidRequest {
  id: string
  familyId: string
  familyHeadName: string
  aidType: number
}
const aidTypeLabels: Record<number, string> = {
  1: '🍞 غذاء', 2: '💊 طبي', 3: '💰 مالي',
  4: '🏠 مأوى', 5: '👕 ملابس', 6: '📚 تعليم',
  7: '🚨 طوارئ', 8: '💧 مياه', 9: '⚡ كهرباء'
}

export default function DistributionsPage() {
  const [distributions, setDistributions] = useState<Distribution[]>([])
  const [loading, setLoading] = useState(true)
  const [pageNumber, setPageNumber] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const [showAddModal, setShowAddModal] = useState(false)
  const [approvedRequests, setApprovedRequests] = useState<AidRequest[]>([])
  const [volunteers, setVolunteers] = useState<Volunteer[]>([])

  const [newDist, setNewDist] = useState({
    aidRequestId: '',
    familyId: '',
    volunteerId: '',
    aidType: 1,
    quantity: 0,
    unit: '',
    notes: ''
  })

  const fetchDistributions = async () => {
    setLoading(true)
    try {
      const res = await distributionApi.getAll(pageNumber, 20)
      const paged = res.data.data
      setDistributions(paged.data)
      setTotalPages(paged.totalPages)
      setTotalCount(paged.totalCount)
    } catch {
      setDistributions([])
    } finally {
      setLoading(false)
    }
  }

  const fetchModalData = async () => {
    try {
      const [reqRes, volRes] = await Promise.all([
        aidRequestApi.getByStatus(2, 1, 100),
        volunteerApi.search({ isApproved: true, isAvailable: true, pageSize: 100 })
      ])
      setApprovedRequests(reqRes.data.data.data)
      setVolunteers(volRes.data.data.data)
    } catch { }
  }

  useEffect(() => { fetchDistributions() }, [pageNumber])

  const handleOpenModal = async () => {
    await fetchModalData()
    setShowAddModal(true)
  }

  const handleAdd = async () => {
    try {
      await distributionApi.create(newDist)
      setShowAddModal(false)
      setNewDist({
        aidRequestId: '', familyId: '', volunteerId: '',
        aidType: 1, quantity: 0, unit: '', notes: ''
      })
      fetchDistributions()
    } catch { }
  }

const handleSelectRequest = (reqId: string) => {
  const req = approvedRequests.find(r => r.id === reqId)
  if (req) {
    setNewDist({
      ...newDist,
      aidRequestId: req.id,
      familyId: req.familyId,  // ← هذا الأهم
      aidType: req.aidType
    })
  }
}

  const inputClass = "w-full px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400"

  return (
    <AdminLayout>
      <div dir="rtl">
        <div className="flex flex-wrap items-center justify-between gap-3 mb-6">
          <h1 className="text-2xl font-bold text-gray-800">إدارة التوزيعات</h1>
          <div className="flex items-center gap-3">
            <span className="bg-blue-100 text-blue-800 text-sm font-semibold px-3 py-1 rounded-full">
              {totalCount.toLocaleString('ar')} توزيع
            </span>
            <button onClick={handleOpenModal}
              className="bg-primary hover:bg-primary-dark text-white font-semibold px-5 py-2.5 rounded-xl text-sm">
              ➕ تسجيل توزيع
            </button>
          </div>
        </div>

        {/* الجدول */}
        <div className="bg-white rounded-2xl shadow-sm overflow-hidden">
          {loading ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">⏳</div>
              <p>جاري التحميل...</p>
            </div>
          ) : distributions.length === 0 ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">📦</div>
              <p>لا توجد توزيعات بعد</p>
              <button onClick={handleOpenModal}
                className="mt-4 bg-primary text-white text-sm px-5 py-2 rounded-xl">
                تسجيل أول توزيع
              </button>
            </div>
          ) : (
            <>
              {/* Desktop */}
              <div className="hidden md:block overflow-x-auto">
                <table className="w-full text-sm text-right">
                  <thead className="bg-gray-50 text-gray-500 border-b border-gray-100">
                    <tr>
                      <th className="px-5 py-4 font-semibold">العائلة</th>
                      <th className="px-5 py-4 font-semibold">المتطوع</th>
                      <th className="px-5 py-4 font-semibold">نوع المساعدة</th>
                      <th className="px-5 py-4 font-semibold">الكمية</th>
                      <th className="px-5 py-4 font-semibold">التاريخ</th>
                      <th className="px-5 py-4 font-semibold">ملاحظات</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-50">
                    {distributions.map(d => (
                      <tr key={d.id} className="hover:bg-gray-50">
                        <td className="px-5 py-4 font-medium text-gray-800">
                          {d.familyHeadName}
                        </td>
                        <td className="px-5 py-4 text-gray-600">
                          🤝 {d.volunteerName}
                        </td>
                        <td className="px-5 py-4">
                          <span className="bg-blue-50 text-blue-800 px-3 py-1 rounded-full text-xs font-medium">
                            {aidTypeLabels[d.aidType]}
                          </span>
                        </td>
                        <td className="px-5 py-4 font-semibold text-gray-700">
                          {d.quantity} {d.unit}
                        </td>
                        <td className="px-5 py-4 text-gray-400 text-xs">
                          {new Date(d.distributedAt).toLocaleDateString('ar-PS')}
                        </td>
                        <td className="px-5 py-4 text-gray-500 text-xs">
                          {d.notes || '—'}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              {/* Mobile */}
              <div className="md:hidden divide-y divide-gray-100">
                {distributions.map(d => (
                  <div key={d.id} className="p-4">
                    <div className="flex justify-between items-start mb-2">
                      <div>
                        <p className="font-semibold text-gray-800">{d.familyHeadName}</p>
                        <p className="text-xs text-gray-400">🤝 {d.volunteerName}</p>
                      </div>
                      <span className="bg-blue-50 text-blue-800 text-xs px-2 py-1 rounded-full">
                        {aidTypeLabels[d.aidType]}
                      </span>
                    </div>
                    <p className="text-sm text-gray-600">
                      الكمية: {d.quantity} {d.unit}
                    </p>
                    <p className="text-xs text-gray-400 mt-1">
                      {new Date(d.distributedAt).toLocaleDateString('ar-PS')}
                    </p>
                  </div>
                ))}
              </div>
            </>
          )}

          {/* Pagination */}
          {totalPages > 1 && (
            <div className="flex items-center justify-center gap-2 p-4 border-t border-gray-100">
              <button onClick={() => setPageNumber(p => Math.max(1, p - 1))}
                disabled={pageNumber === 1}
                className="px-4 py-2 text-sm border border-gray-200 rounded-lg disabled:opacity-40 hover:bg-gray-50">
                ← السابق
              </button>
              <span className="text-sm text-gray-500 px-4">{pageNumber} من {totalPages}</span>
              <button onClick={() => setPageNumber(p => Math.min(totalPages, p + 1))}
                disabled={pageNumber === totalPages}
                className="px-4 py-2 text-sm border border-gray-200 rounded-lg disabled:opacity-40 hover:bg-gray-50">
                التالي →
              </button>
            </div>
          )}
        </div>
      </div>

      {/* Modal تسجيل توزيع */}
      {showAddModal && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl p-6 w-full max-w-lg max-h-screen overflow-y-auto" dir="rtl">
            <h3 className="text-lg font-bold text-gray-800 mb-5">📦 تسجيل توزيع جديد</h3>

            <div className="space-y-4">
              <div>
                <label className="block text-sm font-semibold text-gray-700 mb-2">
                  الطلب الموافق عليه *
                </label>
                <select className={inputClass}
                  value={newDist.aidRequestId}
                  onChange={e => handleSelectRequest(e.target.value)}>
                  <option value="">اختر الطلب</option>
                  {approvedRequests.map(req => (
                    <option key={req.id} value={req.id}>
                      {req.familyHeadName} — {aidTypeLabels[req.aidType]}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block text-sm font-semibold text-gray-700 mb-2">
                  المتطوع المنفّذ *
                </label>
                <select className={inputClass}
                  value={newDist.volunteerId}
                  onChange={e => setNewDist({ ...newDist, volunteerId: e.target.value })}>
                  <option value="">اختر المتطوع</option>
                  {volunteers.map(v => (
                    <option key={v.id} value={v.id}>{v.fullName}</option>
                  ))}
                </select>
              </div>

              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-2">الكمية *</label>
                  <input className={inputClass} type="number" min="0"
                    value={newDist.quantity}
                    onChange={e => setNewDist({ ...newDist, quantity: Number(e.target.value) })} />
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-2">الوحدة *</label>
                  <input className={inputClass} placeholder="كيلو / قطعة / لتر"
                    value={newDist.unit}
                    onChange={e => setNewDist({ ...newDist, unit: e.target.value })} />
                </div>
              </div>

              <div>
                <label className="block text-sm font-semibold text-gray-700 mb-2">ملاحظات</label>
                <textarea className={`${inputClass} h-20 resize-none`}
                  placeholder="ملاحظات إضافية..."
                  value={newDist.notes}
                  onChange={e => setNewDist({ ...newDist, notes: e.target.value })} />
              </div>
            </div>

            <div className="flex gap-3 mt-5">
              <button onClick={() => setShowAddModal(false)}
                className="flex-1 border-2 border-gray-200 text-gray-600 font-semibold py-2.5 rounded-xl hover:bg-gray-50">
                إلغاء
              </button>
              <button onClick={handleAdd}
                className="flex-1 bg-primary hover:bg-primary-dark text-white font-semibold py-2.5 rounded-xl">
                ✅ تسجيل التوزيع
              </button>
            </div>
          </div>
        </div>
      )}
    </AdminLayout>
  )
}