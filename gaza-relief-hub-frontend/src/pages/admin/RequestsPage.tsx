import { useEffect, useState } from 'react'
import AdminLayout from '../../components/common/AdminLayout'
import { aidRequestApi } from '../../services/api'

interface AidRequest {
  id: string
  familyHeadName: string
  familyId: string
  aidType: number
  notes?: string
  status: number
  rejectionReason?: string
  requestedAt: string
  monthYear: string
}

const aidTypeLabels: Record<number, string> = {
  1: '🍞 غذاء', 2: '💊 طبي', 3: '💰 مالي',
  4: '🏠 مأوى', 5: '👕 ملابس', 6: '📚 تعليم',
  7: '🚨 طوارئ', 8: '💧 مياه', 9: '⚡ كهرباء'
}

const statusConfig: Record<number, { label: string, color: string }> = {
  1: { label: '⏳ معلق', color: 'bg-yellow-50 text-yellow-700' },
  2: { label: '✅ موافق', color: 'bg-green-50 text-green-700' },
  3: { label: '❌ مرفوض', color: 'bg-red-50 text-red-700' },
  4: { label: '📦 موزّع', color: 'bg-blue-50 text-blue-700' },
}

export default function RequestsPage() {
  const [requests, setRequests] = useState<AidRequest[]>([])
  const [loading, setLoading] = useState(true)
  const [activeStatus, setActiveStatus] = useState(1)
  const [pageNumber, setPageNumber] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const [rejectModal, setRejectModal] = useState<{ id: string } | null>(null)
  const [rejectReason, setRejectReason] = useState('')

  const fetchRequests = async () => {
    setLoading(true)
    try {
      const res = await aidRequestApi.getByStatus(activeStatus, pageNumber, 20)
      const paged = res.data.data
      setRequests(paged.data)
      setTotalPages(paged.totalPages)
      setTotalCount(paged.totalCount)
    } catch {
      setRequests([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    setPageNumber(1)
    fetchRequests()
  }, [activeStatus])

  useEffect(() => { fetchRequests() }, [pageNumber])

  const handleApprove = async (id: string) => {
    try {
      await aidRequestApi.approve(id)
      fetchRequests()
    } catch { }
  }

  const handleReject = async () => {
    if (!rejectModal || !rejectReason.trim()) return
    try {
      await aidRequestApi.reject(rejectModal.id, rejectReason)
      setRejectModal(null)
      setRejectReason('')
      fetchRequests()
    } catch { }
  }

  const statusTabs = [
    { status: 1, label: 'معلقة', icon: '⏳' },
    { status: 2, label: 'موافق عليها', icon: '✅' },
    { status: 3, label: 'مرفوضة', icon: '❌' },
    { status: 4, label: 'موزّعة', icon: '📦' },
  ]

  return (
    <AdminLayout>
      <div dir="rtl">
        <div className="flex items-center justify-between mb-6">
          <h1 className="text-2xl font-bold text-gray-800">إدارة الطلبات</h1>
          <span className="bg-blue-100 text-blue-800 text-sm font-semibold px-3 py-1 rounded-full">
            {totalCount.toLocaleString('ar')} طلب
          </span>
        </div>

        {/* Tabs */}
        <div className="flex gap-2 mb-6 bg-white rounded-2xl p-2 shadow-sm overflow-x-auto">
          {statusTabs.map(tab => (
            <button
              key={tab.status}
              onClick={() => setActiveStatus(tab.status)}
              className={`flex-1 min-w-max py-2.5 px-4 rounded-xl text-sm font-semibold transition-colors ${
                activeStatus === tab.status
                  ? 'bg-primary text-white'
                  : 'text-gray-500 hover:bg-gray-50'
              }`}
            >
              {tab.icon} {tab.label}
            </button>
          ))}
        </div>

        {/* الجدول */}
        <div className="bg-white rounded-2xl shadow-sm overflow-hidden">
          {loading ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">⏳</div>
              <p>جاري التحميل...</p>
            </div>
          ) : requests.length === 0 ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">📋</div>
              <p>لا توجد طلبات</p>
            </div>
          ) : (
            <>
              {/* Desktop */}
              <div className="hidden md:block overflow-x-auto">
                <table className="w-full text-sm text-right">
                  <thead className="bg-gray-50 text-gray-500 border-b border-gray-100">
                    <tr>
                      <th className="px-5 py-4 font-semibold">العائلة</th>
                      <th className="px-5 py-4 font-semibold">نوع المساعدة</th>
                      <th className="px-5 py-4 font-semibold">الشهر</th>
                      <th className="px-5 py-4 font-semibold">الحالة</th>
                      <th className="px-5 py-4 font-semibold">التاريخ</th>
                      <th className="px-5 py-4 font-semibold">إجراءات</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-50">
                    {requests.map(req => (
                      <tr key={req.id} className="hover:bg-gray-50">
                        <td className="px-5 py-4 font-medium text-gray-800">
                          {req.familyHeadName}
                          {req.notes && (
                            <p className="text-xs text-gray-400 mt-0.5 truncate max-w-xs">
                              💬 {req.notes}
                            </p>
                          )}
                        </td>
                        <td className="px-5 py-4">
                          <span className="bg-blue-50 text-blue-800 px-3 py-1 rounded-full text-xs font-medium">
                            {aidTypeLabels[req.aidType]}
                          </span>
                        </td>
                        <td className="px-5 py-4 text-gray-500 text-xs font-mono">
                          {req.monthYear}
                        </td>
                        <td className="px-5 py-4">
                          <span className={`text-xs px-3 py-1 rounded-full font-medium ${statusConfig[req.status]?.color}`}>
                            {statusConfig[req.status]?.label}
                          </span>
                          {req.rejectionReason && (
                            <p className="text-xs text-red-400 mt-1">{req.rejectionReason}</p>
                          )}
                        </td>
                        <td className="px-5 py-4 text-gray-400 text-xs">
                          {new Date(req.requestedAt).toLocaleDateString('ar-PS')}
                        </td>
                        <td className="px-5 py-4 text-left">
                          {req.status === 1 && (
                            <div className="flex gap-2">
                              <button
                                onClick={() => handleApprove(req.id)}
                                className="bg-green-500 hover:bg-green-600 text-white text-xs px-3 py-1.5 rounded-lg"
                              >
                                موافقة ✓
                              </button>
                              <button
                                onClick={() => setRejectModal({ id: req.id })}
                                className="bg-red-500 hover:bg-red-600 text-white text-xs px-3 py-1.5 rounded-lg"
                              >
                                رفض ✗
                              </button>
                            </div>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              {/* Mobile Cards */}
              <div className="md:hidden divide-y divide-gray-100">
                {requests.map(req => (
                  <div key={req.id} className="p-4">
                    <div className="flex justify-between items-start mb-2">
                      <p className="font-semibold text-gray-800">{req.familyHeadName}</p>
                      <span className={`text-xs px-2 py-1 rounded-full ${statusConfig[req.status]?.color}`}>
                        {statusConfig[req.status]?.label}
                      </span>
                    </div>
                    <p className="text-sm text-gray-500 mb-3">
                      {aidTypeLabels[req.aidType]} | {new Date(req.requestedAt).toLocaleDateString('ar-PS')}
                    </p>
                    {req.status === 1 && (
                      <div className="flex gap-2">
                        <button onClick={() => handleApprove(req.id)}
                          className="flex-1 bg-green-500 text-white text-xs py-2 rounded-lg">موافقة ✓</button>
                        <button onClick={() => setRejectModal({ id: req.id })}
                          className="flex-1 bg-red-500 text-white text-xs py-2 rounded-lg">رفض ✗</button>
                      </div>
                    )}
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

      {/* Modal الرفض */}
      {rejectModal && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl p-6 w-full max-w-md" dir="rtl">
            <h3 className="text-lg font-bold text-gray-800 mb-4">سبب الرفض</h3>
            <textarea
              value={rejectReason}
              onChange={e => setRejectReason(e.target.value)}
              placeholder="اكتب سبب الرفض..."
              className="w-full px-4 py-3 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-red-400 h-24 resize-none mb-4"
            />
            <div className="flex gap-3">
              <button onClick={() => setRejectModal(null)}
                className="flex-1 border-2 border-gray-200 text-gray-600 font-semibold py-2.5 rounded-xl hover:bg-gray-50">
                إلغاء
              </button>
              <button onClick={handleReject}
                className="flex-1 bg-red-500 hover:bg-red-600 text-white font-semibold py-2.5 rounded-xl">
                تأكيد الرفض
              </button>
            </div>
          </div>
        </div>
      )}
    </AdminLayout>
  )
}