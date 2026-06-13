import { useEffect, useState } from 'react'
import AdminLayout from '../../components/common/AdminLayout'
import { inventoryApi } from '../../services/api'

interface InventoryItem {
  id: string
  name: string
  category: number
  aidType: number
  quantity: number
  unit: string
  minimumQuantity: number
  isLowStock: boolean
  expiryDate?: string
  supplier?: string
}

const aidTypeLabels: Record<number, string> = {
  1: '🍞 غذاء', 2: '💊 طبي', 3: '💰 مالي',
  4: '🏠 مأوى', 5: '👕 ملابس', 6: '📚 تعليم',
  7: '🚨 طوارئ', 8: '💧 مياه', 9: '⚡ كهرباء'
}

export default function InventoryPage() {
  const [items, setItems] = useState<InventoryItem[]>([])
  const [loading, setLoading] = useState(true)
  const [pageNumber, setPageNumber] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const [showAddModal, setShowAddModal] = useState(false)
  const [showEditModal, setShowEditModal] = useState<InventoryItem | null>(null)
  const [activeTab, setActiveTab] = useState<'all' | 'low' | 'expiring'>('all')

  const [newItem, setNewItem] = useState({
    name: '', category: 1, aidType: 1,
    quantity: 0, unit: '', minimumQuantity: 0,
    expiryDate: '', supplier: ''
  })

  const fetchItems = async () => {
    setLoading(true)
    try {
      let res
      if (activeTab === 'low') {
        res = await inventoryApi.getLowStock()
        setItems(res.data.data)
        setTotalCount(res.data.data.length)
      } else if (activeTab === 'expiring') {
        res = await inventoryApi.getExpiring(30)
        setItems(res.data.data)
        setTotalCount(res.data.data.length)
      } else {
        res = await inventoryApi.getAll(pageNumber, 20)
        setItems(res.data.data.data)
        setTotalPages(res.data.data.totalPages)
        setTotalCount(res.data.data.totalCount)
      }
    } catch {
      setItems([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchItems() }, [activeTab, pageNumber])

  const handleAdd = async () => {
    try {
      await inventoryApi.create({
        ...newItem,
        expiryDate: newItem.expiryDate || null,
        supplier: newItem.supplier || null
      })
      setShowAddModal(false)
      setNewItem({ name: '', category: 1, aidType: 1, quantity: 0, unit: '', minimumQuantity: 0, expiryDate: '', supplier: '' })
      fetchItems()
    } catch { }
  }

  const handleUpdate = async () => {
    if (!showEditModal) return
    try {
      await inventoryApi.update(showEditModal.id, {
        quantity: showEditModal.quantity,
        minimumQuantity: showEditModal.minimumQuantity,
        expiryDate: showEditModal.expiryDate || null,
        supplier: showEditModal.supplier || null
      })
      setShowEditModal(null)
      fetchItems()
    } catch { }
  }

  const handleDelete = async (id: string) => {
    if (!confirm('هل أنت متأكد من حذف هذا الصنف؟')) return
    try {
      await inventoryApi.delete(id)
      fetchItems()
    } catch { }
  }

  const inputClass = "w-full px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400"

  return (
    <AdminLayout>
      <div dir="rtl">
        <div className="flex items-center justify-between gap-3 mb-6">
          <div className="flex items-center gap-3">
            <h1 className="text-2xl font-bold text-gray-800">إدارة المخزون</h1>
            <span className="bg-blue-100 text-blue-800 text-sm font-semibold px-3 py-1 rounded-full">
              {totalCount.toLocaleString('ar')} صنف
            </span>
          </div>
          <button
            onClick={() => setShowAddModal(true)}
            className="bg-primary hover:bg-primary-dark text-white font-semibold px-5 py-2.5 rounded-xl text-sm transition-colors shrink-0"
          >
            ➕ إضافة صنف
          </button>
        </div>

        {/* Tabs */}
        <div className="flex gap-2 mb-6 bg-white rounded-2xl p-2 shadow-sm">
          {[
            { key: 'all', label: 'كل الأصناف', icon: '🏪' },
            { key: 'low', label: 'تحت الحد', icon: '⚠️' },
            { key: 'expiring', label: 'قاربت تنتهي', icon: '📅' },
          ].map(tab => (
            <button key={tab.key}
              onClick={() => setActiveTab(tab.key as any)}
              className={`flex-1 py-2.5 px-4 rounded-xl text-sm font-semibold transition-colors ${
                activeTab === tab.key ? 'bg-primary text-white' : 'text-gray-500 hover:bg-gray-50'
              }`}>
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
          ) : items.length === 0 ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">🏪</div>
              <p>لا توجد أصناف</p>
            </div>
          ) : (
            <>
              {/* Desktop */}
              <div className="hidden md:block overflow-x-auto">
                <table className="w-full text-sm text-right">
                  <thead className="bg-gray-50 text-gray-500 border-b border-gray-100">
                    <tr>
                      <th className="px-5 py-4 font-semibold">اسم الصنف</th>
                      <th className="px-5 py-4 font-semibold">النوع</th>
                      <th className="px-5 py-4 font-semibold">الكمية</th>
                      <th className="px-5 py-4 font-semibold">الحد الأدنى</th>
                      <th className="px-5 py-4 font-semibold">الحالة</th>
                      <th className="px-5 py-4 font-semibold">الصلاحية</th>
                      <th className="px-5 py-4 font-semibold">المورد</th>
                      <th className="px-5 py-4 font-semibold">إجراءات</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-50">
                    {items.map(item => (
                      <tr key={item.id} className={`hover:bg-gray-50 ${item.isLowStock ? 'bg-red-50' : ''}`}>
                        <td className="px-5 py-4 font-medium text-gray-800">{item.name}</td>
                        <td className="px-5 py-4">
                          <span className="bg-blue-50 text-blue-800 px-2 py-1 rounded-full text-xs">
                            {aidTypeLabels[item.aidType]}
                          </span>
                        </td>
                        <td className="px-5 py-4 font-semibold text-gray-700">
                          {item.quantity} {item.unit}
                        </td>
                        <td className="px-5 py-4 text-gray-500">
                          {item.minimumQuantity} {item.unit}
                        </td>
                        <td className="px-5 py-4">
                          {item.isLowStock ? (
                            <span className="bg-red-50 text-red-700 text-xs px-3 py-1 rounded-full font-medium">
                              ⚠️ تحت الحد
                            </span>
                          ) : (
                            <span className="bg-green-50 text-green-700 text-xs px-3 py-1 rounded-full font-medium">
                              ✅ كافٍ
                            </span>
                          )}
                        </td>
                        <td className="px-5 py-4 text-gray-400 text-xs">
                          {item.expiryDate
                            ? new Date(item.expiryDate).toLocaleDateString('ar-PS')
                            : '—'}
                        </td>
                        <td className="px-5 py-4 text-gray-500 text-xs">
                          {item.supplier || '—'}
                        </td>
                        <td className="px-5 py-4 text-left">
                          <div className="flex gap-2">
                            <button
                              onClick={() => setShowEditModal(item)}
                              className="bg-blue-500 hover:bg-blue-600 text-white text-xs px-3 py-1.5 rounded-lg">
                              تعديل
                            </button>
                            <button
                              onClick={() => handleDelete(item.id)}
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
                {items.map(item => (
                  <div key={item.id} className={`p-4 ${item.isLowStock ? 'bg-red-50' : ''}`}>
                    <div className="flex justify-between items-start mb-2">
                      <div>
                        <p className="font-semibold text-gray-800">{item.name}</p>
                        <p className="text-xs text-gray-400">{aidTypeLabels[item.aidType]}</p>
                      </div>
                      {item.isLowStock
                        ? <span className="bg-red-50 text-red-700 text-xs px-2 py-1 rounded-full">⚠️ تحت الحد</span>
                        : <span className="bg-green-50 text-green-700 text-xs px-2 py-1 rounded-full">✅ كافٍ</span>
                      }
                    </div>
                    <p className="text-sm text-gray-600 mb-3">
                      الكمية: {item.quantity} {item.unit} | الحد: {item.minimumQuantity} {item.unit}
                    </p>
                    <div className="flex gap-2">
                      <button onClick={() => setShowEditModal(item)}
                        className="flex-1 bg-blue-500 text-white text-xs py-2 rounded-lg">تعديل</button>
                      <button onClick={() => handleDelete(item.id)}
                        className="flex-1 bg-red-500 text-white text-xs py-2 rounded-lg">حذف</button>
                    </div>
                  </div>
                ))}
              </div>
            </>
          )}

          {/* Pagination */}
          {activeTab === 'all' && totalPages > 1 && (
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

      {/* Modal إضافة صنف */}
      {showAddModal && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl p-6 w-full max-w-lg max-h-screen overflow-y-auto" dir="rtl">
            <h3 className="text-lg font-bold text-gray-800 mb-4">➕ إضافة صنف جديد</h3>
            <div className="space-y-3">
              <div>
                <label className="block text-sm font-semibold text-gray-700 mb-1">اسم الصنف *</label>
                <input className={inputClass} placeholder="مثال: طحين"
                  value={newItem.name} onChange={e => setNewItem({ ...newItem, name: e.target.value })} />
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">نوع المساعدة</label>
                  <select className={inputClass} value={newItem.aidType}
                    onChange={e => setNewItem({ ...newItem, aidType: Number(e.target.value) })}>
                    {Object.entries(aidTypeLabels).map(([k, v]) => (
                      <option key={k} value={k}>{v}</option>
                    ))}
                  </select>
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">وحدة القياس *</label>
                  <input className={inputClass} placeholder="كيلو / قطعة / لتر"
                    value={newItem.unit} onChange={e => setNewItem({ ...newItem, unit: e.target.value })} />
                </div>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">الكمية *</label>
                  <input className={inputClass} type="number" min="0"
                    value={newItem.quantity} onChange={e => setNewItem({ ...newItem, quantity: Number(e.target.value) })} />
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">الحد الأدنى *</label>
                  <input className={inputClass} type="number" min="0"
                    value={newItem.minimumQuantity} onChange={e => setNewItem({ ...newItem, minimumQuantity: Number(e.target.value) })} />
                </div>
              </div>
              <div>
                <label className="block text-sm font-semibold text-gray-700 mb-1">تاريخ الصلاحية</label>
                <input className={inputClass} type="date"
                  value={newItem.expiryDate} onChange={e => setNewItem({ ...newItem, expiryDate: e.target.value })} />
              </div>
              <div>
                <label className="block text-sm font-semibold text-gray-700 mb-1">المورد</label>
                <input className={inputClass} placeholder="اسم المورد أو الجهة المانحة"
                  value={newItem.supplier} onChange={e => setNewItem({ ...newItem, supplier: e.target.value })} />
              </div>
            </div>
            <div className="flex gap-3 mt-5">
              <button onClick={() => setShowAddModal(false)}
                className="flex-1 border-2 border-gray-200 text-gray-600 font-semibold py-2.5 rounded-xl hover:bg-gray-50">
                إلغاء
              </button>
              <button onClick={handleAdd}
                className="flex-1 bg-primary hover:bg-primary-dark text-white font-semibold py-2.5 rounded-xl">
                ➕ إضافة
              </button>
            </div>
          </div>
        </div>
      )}

      {/* Modal تعديل صنف */}
      {showEditModal && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl p-6 w-full max-w-md" dir="rtl">
            <h3 className="text-lg font-bold text-gray-800 mb-4">✏️ تعديل: {showEditModal.name}</h3>
            <div className="space-y-3">
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">الكمية</label>
                  <input className={inputClass} type="number" min="0"
                    value={showEditModal.quantity}
                    onChange={e => setShowEditModal({ ...showEditModal, quantity: Number(e.target.value) })} />
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">الحد الأدنى</label>
                  <input className={inputClass} type="number" min="0"
                    value={showEditModal.minimumQuantity}
                    onChange={e => setShowEditModal({ ...showEditModal, minimumQuantity: Number(e.target.value) })} />
                </div>
              </div>
              <div>
                <label className="block text-sm font-semibold text-gray-700 mb-1">تاريخ الصلاحية</label>
                <input className={inputClass} type="date"
                  value={showEditModal.expiryDate?.split('T')[0] || ''}
                  onChange={e => setShowEditModal({ ...showEditModal, expiryDate: e.target.value })} />
              </div>
              <div>
                <label className="block text-sm font-semibold text-gray-700 mb-1">المورد</label>
                <input className={inputClass} placeholder="اسم المورد"
                  value={showEditModal.supplier || ''}
                  onChange={e => setShowEditModal({ ...showEditModal, supplier: e.target.value })} />
              </div>
            </div>
            <div className="flex gap-3 mt-5">
              <button onClick={() => setShowEditModal(null)}
                className="flex-1 border-2 border-gray-200 text-gray-600 font-semibold py-2.5 rounded-xl hover:bg-gray-50">
                إلغاء
              </button>
              <button onClick={handleUpdate}
                className="flex-1 bg-primary hover:bg-primary-dark text-white font-semibold py-2.5 rounded-xl">
                حفظ التعديلات
              </button>
            </div>
          </div>
        </div>
      )}
    </AdminLayout>
  )
}