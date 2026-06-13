import { useEffect, useState } from 'react'
import AdminLayout from '../../components/common/AdminLayout'
import { aidRequestApi } from '../../services/api'

interface DashboardStats {
  totalFamilies: number
  totalMembers: number
  pendingRequests: number
  approvedRequests: number
  totalDistributions: number
  activeVolunteers: number
  lowStockItems: number
  requestsByType: Record<string, number>
}

const aidTypeLabels: Record<string, string> = {
  Food: '🍞 غذاء', Medical: '💊 طبي',
  Financial: '💰 مالي', Shelter: '🏠 مأوى',
  Clothes: '👕 ملابس', Education: '📚 تعليم',
  Emergency: '🚨 طوارئ', Water: '💧 مياه',
  Electricity: '⚡ كهرباء'
}

function StatCard({ icon, label, value, color }: {
  icon: string, label: string,
  value: number | string, color: string
}) {
  return (
    <div className="bg-white rounded-2xl p-6 shadow-sm flex items-center gap-4">
      <div className={`w-14 h-14 rounded-2xl flex items-center justify-center text-2xl ${color}`}>
        {icon}
      </div>
      <div>
        <p className="text-gray-400 text-sm">{label}</p>
        <p className="text-2xl font-bold text-gray-800">{value.toLocaleString('ar')}</p>
      </div>
    </div>
  )
}

export default function DashboardPage() {
  const [stats, setStats] = useState<DashboardStats | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const fetchStats = async () => {
      try {
        const res = await aidRequestApi.getDashboard()
        setStats(res.data.data)
      } catch {
        // في حال فشل الاتصال نعرض بيانات تجريبية
        setStats({
          totalFamilies: 0,
          totalMembers: 0,
          pendingRequests: 0,
          approvedRequests: 0,
          totalDistributions: 0,
          activeVolunteers: 0,
          lowStockItems: 0,
          requestsByType: {}
        })
      } finally {
        setLoading(false)
      }
    }
    fetchStats()
  }, [])

  return (
    <AdminLayout>
      <div dir="rtl">
        <h1 className="text-2xl font-bold text-gray-800 mb-6">لوحة التحكم</h1>

        {loading ? (
          <div className="text-center py-20 text-gray-400">
            <div className="text-4xl mb-4">⏳</div>
            <p>جاري تحميل البيانات...</p>
          </div>
        ) : (
          <>
            {/* إحصائيات رئيسية */}
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
              <StatCard icon="👨‍👩‍👧‍👦" label="إجمالي العائلات"
                value={stats?.totalFamilies || 0} color="bg-blue-50" />
              <StatCard icon="👥" label="إجمالي الأفراد"
                value={stats?.totalMembers || 0} color="bg-indigo-50" />
              <StatCard icon="📋" label="طلبات معلقة"
                value={stats?.pendingRequests || 0} color="bg-yellow-50" />
              <StatCard icon="📦" label="توزيعات منجزة"
                value={stats?.totalDistributions || 0} color="bg-green-50" />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 mb-8">
              <StatCard icon="✅" label="طلبات موافق عليها"
                value={stats?.approvedRequests || 0} color="bg-green-50" />
              <StatCard icon="🤝" label="متطوعون نشطون"
                value={stats?.activeVolunteers || 0} color="bg-purple-50" />
              <StatCard icon="⚠️" label="أصناف تحت الحد"
                value={stats?.lowStockItems || 0} color="bg-red-50" />
            </div>

            {/* توزيع الطلبات حسب النوع */}
            {stats?.requestsByType && Object.keys(stats.requestsByType).length > 0 && (
              <div className="bg-white rounded-2xl p-6 shadow-sm">
                <h2 className="text-gray-800 font-bold mb-4">📊 الطلبات حسب النوع</h2>
                <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-3">
                  {Object.entries(stats.requestsByType).map(([type, count]) => (
                    <div key={type}
                      className="bg-gray-50 rounded-xl p-4 text-center">
                      <p className="text-lg">{aidTypeLabels[type] || type}</p>
                      <p className="text-2xl font-bold text-primary mt-1">
                        {count.toLocaleString('ar')}
                      </p>
                    </div>
                  ))}
                </div>
              </div>
            )}

            {/* تنبيه المخزون */}
            {(stats?.lowStockItems || 0) > 0 && (
              <div className="mt-4 bg-red-50 border border-red-200 rounded-2xl p-4 flex items-center gap-3">
                <span className="text-2xl">⚠️</span>
                <p className="text-red-700 font-medium">
                  يوجد {stats?.lowStockItems} صنف في المخزون تحت الحد الأدنى — يرجى المراجعة
                </p>
              </div>
            )}
          </>
        )}
      </div>
    </AdminLayout>
  )
}