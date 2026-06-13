import { useEffect, useState } from 'react'
import AdminLayout from '../../components/common/AdminLayout'
import { volunteerApi } from '../../services/api'

interface Volunteer {
  id: string
  fullName: string
  nationalId: string
  phoneNumber: string
  gender: number
  address: string
  preferredArea: string
  skills?: string
  isAvailable: boolean
  isApproved: boolean
  totalDistributions: number
  joinedAt: string
}

export default function VolunteersPage() {
  const [volunteers, setVolunteers] = useState<Volunteer[]>([])
  const [loading, setLoading] = useState(true)
  const [searchTerm, setSearchTerm] = useState('')
  const [filterApproved, setFilterApproved] = useState('')
  const [pageNumber, setPageNumber] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [totalCount, setTotalCount] = useState(0)

  const fetchVolunteers = async () => {
    setLoading(true)
    try {
      const res = await volunteerApi.search({
        searchTerm: searchTerm || undefined,
        isApproved: filterApproved === '' ? undefined : filterApproved === 'true',
        pageNumber,
        pageSize: 20
      })
      const paged = res.data.data
      setVolunteers(paged.data)
      setTotalPages(paged.totalPages)
      setTotalCount(paged.totalCount)
    } catch {
      setVolunteers([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchVolunteers() }, [pageNumber])

  const handleApprove = async (id: string) => {
    try {
      await volunteerApi.approve(id)
      fetchVolunteers()
    } catch { }
  }

  const handleToggle = async (id: string) => {
    try {
      await volunteerApi.toggleAvailability(id)
      fetchVolunteers()
    } catch { }
  }

  const handleDelete = async (id: string) => {
    if (!confirm('هل أنت متأكد من حذف هذا المتطوع؟')) return
    try {
      await volunteerApi.delete(id)
      fetchVolunteers()
    } catch { }
  }

  return (
    <AdminLayout>
      <div dir="rtl">
        <div className="flex items-center justify-between mb-6">
          <h1 className="text-2xl font-bold text-gray-800">إدارة المتطوعين</h1>
          <span className="bg-blue-100 text-blue-800 text-sm font-semibold px-3 py-1 rounded-full">
            {totalCount.toLocaleString('ar')} متطوع
          </span>
        </div>

        {/* فلاتر */}
        <div className="bg-white rounded-2xl p-5 shadow-sm mb-6">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
            <input type="text" placeholder="🔍 بحث بالاسم أو الهوية"
              value={searchTerm}
              onChange={e => setSearchTerm(e.target.value)}
              onKeyDown={e => e.key === 'Enter' && fetchVolunteers()}
              className="px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400" />
            <select value={filterApproved} onChange={e => setFilterApproved(e.target.value)}
              className="px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400">
              <option value="">كل المتطوعين</option>
              <option value="true">مقبولون ✅</option>
              <option value="false">بانتظار الموافقة ⏳</option>
            </select>
            <button onClick={() => { setPageNumber(1); fetchVolunteers() }}
              className="bg-primary hover:bg-primary-dark text-white font-semibold py-2.5 px-6 rounded-xl text-sm">
              بحث
            </button>
          </div>
        </div>

        {/* الجدول */}
        <div className="bg-white rounded-2xl shadow-sm overflow-hidden">
          {loading ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">⏳</div><p>جاري التحميل...</p>
            </div>
          ) : volunteers.length === 0 ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">🤝</div><p>لا توجد نتائج</p>
            </div>
          ) : (
            <>
              {/* Desktop */}
              <div className="hidden md:block overflow-x-auto">
                <table className="w-full text-sm text-right">
                  <thead className="bg-gray-50 text-gray-500 border-b border-gray-100">
                    <tr>
                      <th className="px-5 py-4 font-semibold">الاسم</th>
                      <th className="px-5 py-4 font-semibold">الهوية</th>
                      <th className="px-5 py-4 font-semibold">المنطقة المفضلة</th>
                      <th className="px-5 py-4 font-semibold">التوزيعات</th>
                      <th className="px-5 py-4 font-semibold">الحالة</th>
                      <th className="px-5 py-4 font-semibold">التوفر</th>
                      <th className="px-5 py-4 font-semibold">إجراءات</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-50">
                    {volunteers.map(v => (
                      <tr key={v.id} className="hover:bg-gray-50">
                        <td className="px-5 py-4">
                          <p className="font-medium text-gray-800">{v.fullName}</p>
                          <p className="text-xs text-gray-400">{v.phoneNumber}</p>
                        </td>
                        <td className="px-5 py-4 text-gray-500 font-mono text-xs">{v.nationalId}</td>
                        <td className="px-5 py-4 text-gray-600 text-xs">{v.preferredArea}</td>
                        <td className="px-5 py-4 text-center">
                          <span className="bg-blue-50 text-blue-700 px-2 py-1 rounded-lg font-semibold">
                            {v.totalDistributions}
                          </span>
                        </td>
                        <td className="px-5 py-4">
                          {v.isApproved
                            ? <span className="bg-green-50 text-green-700 text-xs px-3 py-1 rounded-full">✅ مقبول</span>
                            : <span className="bg-yellow-50 text-yellow-700 text-xs px-3 py-1 rounded-full">⏳ انتظار</span>}
                        </td>
                        <td className="px-5 py-4">
                          {v.isAvailable
                            ? <span className="bg-green-50 text-green-700 text-xs px-3 py-1 rounded-full">🟢 متاح</span>
                            : <span className="bg-gray-100 text-gray-500 text-xs px-3 py-1 rounded-full">⚫ غير متاح</span>}
                        </td>
                        <td className="px-5 py-4 text-left">
                          <div className="flex gap-2">
                            {!v.isApproved && (
                              <button onClick={() => handleApprove(v.id)}
                                className="bg-green-500 hover:bg-green-600 text-white text-xs px-3 py-1.5 rounded-lg">
                                قبول ✓
                              </button>
                            )}
                            <button onClick={() => handleToggle(v.id)}
                              className="bg-blue-500 hover:bg-blue-600 text-white text-xs px-3 py-1.5 rounded-lg">
                              {v.isAvailable ? 'إيقاف' : 'تفعيل'}
                            </button>
                            <button onClick={() => handleDelete(v.id)}
                              className="bg-red-500 hover:bg-red-600 text-white text-xs px-3 py-1.5 rounded-lg">
                              حذف
                            </button>
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              {/* Mobile */}
              <div className="md:hidden divide-y divide-gray-100">
                {volunteers.map(v => (
                  <div key={v.id} className="p-4">
                    <div className="flex justify-between items-start mb-2">
                      <div>
                        <p className="font-semibold text-gray-800">{v.fullName}</p>
                        <p className="text-xs text-gray-400">{v.nationalId}</p>
                      </div>
                      {v.isApproved
                        ? <span className="bg-green-50 text-green-700 text-xs px-2 py-1 rounded-full">✅ مقبول</span>
                        : <span className="bg-yellow-50 text-yellow-700 text-xs px-2 py-1 rounded-full">⏳ انتظار</span>}
                    </div>
                    <p className="text-sm text-gray-500 mb-3">
                      📍 {v.preferredArea} | 📦 {v.totalDistributions} توزيع
                    </p>
                    <div className="flex gap-2">
                      {!v.isApproved && (
                        <button onClick={() => handleApprove(v.id)}
                          className="flex-1 bg-green-500 text-white text-xs py-2 rounded-lg">قبول ✓</button>
                      )}
                      <button onClick={() => handleToggle(v.id)}
                        className="flex-1 bg-blue-500 text-white text-xs py-2 rounded-lg">
                        {v.isAvailable ? 'إيقاف' : 'تفعيل'}
                      </button>
                      <button onClick={() => handleDelete(v.id)}
                        className="flex-1 bg-red-500 text-white text-xs py-2 rounded-lg">حذف</button>
                    </div>
                  </div>
                ))}
              </div>
            </>
          )}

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
    </AdminLayout>
  )
}