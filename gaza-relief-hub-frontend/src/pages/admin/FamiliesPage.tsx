import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import AdminLayout from '../../components/common/AdminLayout'
import { familyApi } from '../../services/api'
import Toast from '../../components/common/Toast'
import { useToast } from '../../hooks/useToast'

interface Family {
  id: string
  familyHeadName: string
  nationalId: string
  phoneNumber: string
  governorate: string
  area: string
  membersCount: number
  isVerified: boolean
  registeredAt: string
  specialCase: number
}

const specialCaseLabels: Record<number, string> = {
  0: '', 1: '👩 أرملة', 2: '♿ معاق',
  3: '🏥 مريض مزمن', 4: '👶 يتيم'
}

export default function FamiliesPage() {
  const navigate = useNavigate()
  const { toast, showToast, hideToast } = useToast()
  const [families, setFamilies] = useState<Family[]>([])
  const [loading, setLoading] = useState(true)
  const [searchTerm, setSearchTerm] = useState('')
  const [governorate, setGovernorate] = useState('')
  const [isVerified, setIsVerified] = useState<string>('')
  const [pageNumber, setPageNumber] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const pageSize = 20

  const fetchFamilies = async () => {
    setLoading(true)
    try {
      const res = await familyApi.search({
        searchTerm: searchTerm || undefined,
        governorate: governorate || undefined,
        isVerified: isVerified === '' ? undefined : isVerified === 'true',
        pageNumber,
        pageSize
      })
      const paged = res.data.data
      setFamilies(paged.data)
      setTotalPages(paged.totalPages)
      setTotalCount(paged.totalCount)
    } catch {
      setFamilies([])
      showToast('حدث خطأ في تحميل البيانات', 'error')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchFamilies() }, [pageNumber])

  const handleSearch = () => {
    setPageNumber(1)
    fetchFamilies()
  }

  const handleVerify = async (id: string) => {
    try {
      await familyApi.verify(id)
      showToast('تم التحقق من العائلة بنجاح ✅', 'success')
      fetchFamilies()
    } catch {
      showToast('حدث خطأ في التحقق', 'error')
    }
  }

  const handleDelete = async (id: string) => {
    if (!confirm('هل أنت متأكد من حذف هذه العائلة؟')) return
    try {
      await familyApi.delete(id)
      showToast('تم حذف العائلة بنجاح', 'success')
      fetchFamilies()
    } catch {
      showToast('حدث خطأ في الحذف', 'error')
    }
  }

  return (
    <AdminLayout>
      <div dir="rtl">
        <div className="flex items-center justify-between mb-6">
          <h1 className="text-2xl font-bold text-gray-800">إدارة العائلات</h1>
          <span className="bg-blue-100 text-blue-800 text-sm font-semibold px-3 py-1 rounded-full">
            {totalCount.toLocaleString('ar')} عائلة
          </span>
        </div>

        {/* فلاتر البحث */}
        <div className="bg-white rounded-2xl p-5 shadow-sm mb-6">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-3">
            <input
              type="text"
              placeholder="🔍 بحث بالاسم أو الهوية"
              value={searchTerm}
              onChange={e => setSearchTerm(e.target.value)}
              onKeyDown={e => e.key === 'Enter' && handleSearch()}
              className="px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400"
            />
            <select
              value={governorate}
              onChange={e => setGovernorate(e.target.value)}
              className="px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400"
            >
              <option value="">كل المحافظات</option>
              <option value="غزة">غزة</option>
              <option value="الشمال">الشمال</option>
              <option value="الوسطى">الوسطى</option>
              <option value="خانيونس">خانيونس</option>
              <option value="رفح">رفح</option>
            </select>
            <select
              value={isVerified}
              onChange={e => setIsVerified(e.target.value)}
              className="px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400"
            >
              <option value="">كل العائلات</option>
              <option value="true">تم التحقق ✅</option>
              <option value="false">لم يتم التحقق ⏳</option>
            </select>
            <button
              onClick={handleSearch}
              className="bg-primary hover:bg-primary-dark text-white font-semibold py-2.5 px-6 rounded-xl text-sm transition-colors"
            >
              بحث
            </button>
          </div>
        </div>

        {/* جدول العائلات */}
        <div className="bg-white rounded-2xl shadow-sm overflow-hidden">
          {loading ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">⏳</div>
              <p>جاري تحميل البيانات...</p>
            </div>
          ) : families.length === 0 ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">🔍</div>
              <p>لا توجد نتائج</p>
            </div>
          ) : (
            <>
              {/* Desktop Table */}
              <div className="hidden md:block overflow-x-auto">
                <table className="w-full text-sm text-right">
                  <thead className="bg-gray-50 text-gray-500 border-b border-gray-100">
                    <tr>
                      <th className="px-5 py-4 font-semibold">رب العائلة</th>
                      <th className="px-5 py-4 font-semibold">رقم الهوية</th>
                      <th className="px-5 py-4 font-semibold">المحافظة</th>
                      <th className="px-5 py-4 font-semibold">الأفراد</th>
                      <th className="px-5 py-4 font-semibold">الحالة الخاصة</th>
                      <th className="px-5 py-4 font-semibold">التحقق</th>
                      <th className="px-5 py-4 font-semibold">التاريخ</th>
                      <th className="px-5 py-4 font-semibold">إجراءات</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-50">
                    {families.map(family => (
                      <tr key={family.id} className="hover:bg-gray-50 transition-colors">
                        <td className="px-5 py-4 font-medium text-gray-800">
                          {family.familyHeadName}
                        </td>
                        <td className="px-5 py-4 text-gray-500 font-mono text-xs">
                          {family.nationalId}
                        </td>
                        <td className="px-5 py-4 text-gray-600">
                          {family.governorate} — {family.area}
                        </td>
                        <td className="px-5 py-4 text-center">
                          <span className="bg-blue-50 text-blue-700 px-2 py-1 rounded-lg font-semibold">
                            {family.membersCount}
                          </span>
                        </td>
                        <td className="px-5 py-4 text-xs text-gray-500">
                          {specialCaseLabels[family.specialCase] || '—'}
                        </td>
                        <td className="px-5 py-4">
                          {family.isVerified ? (
                            <span className="bg-green-50 text-green-700 text-xs px-3 py-1 rounded-full font-medium">
                              ✅ تم التحقق
                            </span>
                          ) : (
                            <span className="bg-yellow-50 text-yellow-700 text-xs px-3 py-1 rounded-full font-medium">
                              ⏳ بانتظار
                            </span>
                          )}
                        </td>
                        <td className="px-5 py-4 text-gray-400 text-xs">
                          {new Date(family.registeredAt).toLocaleDateString('ar-PS')}
                        </td>
                        <td className="px-5 py-4 text-left">
                          <div className="flex gap-2">
                            {!family.isVerified && (
                              <button
                                onClick={() => handleVerify(family.id)}
                                className="bg-green-500 hover:bg-green-600 text-white text-xs px-3 py-1.5 rounded-lg transition-colors"
                              >
                                تحقق ✓
                              </button>
                            )}
                            <button
                              onClick={() => navigate(`/admin/families/${family.id}`)}
                              className="bg-blue-500 hover:bg-blue-600 text-white text-xs px-3 py-1.5 rounded-lg transition-colors"
                            >
                              تفاصيل
                            </button>
                            <button
                              onClick={() => handleDelete(family.id)}
                              className="bg-red-500 hover:bg-red-600 text-white text-xs px-3 py-1.5 rounded-lg transition-colors"
                            >
                              حذف
                            </button>
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              {/* Mobile Cards */}
              <div className="md:hidden divide-y divide-gray-100">
                {families.map(family => (
                  <div key={family.id} className="p-4">
                    <div className="flex justify-between items-start mb-2">
                      <div>
                        <p className="font-semibold text-gray-800">{family.familyHeadName}</p>
                        <p className="text-xs text-gray-400 font-mono mt-0.5">{family.nationalId}</p>
                      </div>
                      {family.isVerified ? (
                        <span className="bg-green-50 text-green-700 text-xs px-2 py-1 rounded-full">✅ محقق</span>
                      ) : (
                        <span className="bg-yellow-50 text-yellow-700 text-xs px-2 py-1 rounded-full">⏳ انتظار</span>
                      )}
                    </div>
                    <p className="text-sm text-gray-500 mb-3">
                      📍 {family.governorate} — {family.area} | 👥 {family.membersCount} أفراد
                    </p>
                    <div className="flex gap-2">
                      {!family.isVerified && (
                        <button onClick={() => handleVerify(family.id)}
                          className="flex-1 bg-green-500 text-white text-xs py-2 rounded-lg">تحقق ✓</button>
                      )}
                      <button onClick={() => navigate(`/admin/families/${family.id}`)}
                        className="flex-1 bg-blue-500 text-white text-xs py-2 rounded-lg">تفاصيل</button>
                      <button onClick={() => handleDelete(family.id)}
                        className="flex-1 bg-red-500 text-white text-xs py-2 rounded-lg">حذف</button>
                    </div>
                  </div>
                ))}
              </div>
            </>
          )}

          {/* Pagination */}
          {totalPages > 1 && (
            <div className="flex items-center justify-center gap-2 p-4 border-t border-gray-100">
              <button
                onClick={() => setPageNumber(p => Math.max(1, p - 1))}
                disabled={pageNumber === 1}
                className="px-4 py-2 text-sm border border-gray-200 rounded-lg disabled:opacity-40 hover:bg-gray-50"
              >
                ← السابق
              </button>
              <span className="text-sm text-gray-500 px-4">
                {pageNumber} من {totalPages}
              </span>
              <button
                onClick={() => setPageNumber(p => Math.min(totalPages, p + 1))}
                disabled={pageNumber === totalPages}
                className="px-4 py-2 text-sm border border-gray-200 rounded-lg disabled:opacity-40 hover:bg-gray-50"
              >
                التالي →
              </button>
            </div>
          )}
        </div>
      </div>

      {/* Toast */}
      {toast.visible && (
        <Toast message={toast.message} type={toast.type} onClose={hideToast} />
      )}
    </AdminLayout>
  )
}