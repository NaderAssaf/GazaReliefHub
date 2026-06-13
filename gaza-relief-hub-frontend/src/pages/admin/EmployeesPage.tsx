import { useEffect, useState } from 'react'
import AdminLayout from '../../components/common/AdminLayout'
import { employeeApi } from '../../services/api'
import { useAuth } from '../../context/AuthContext'

interface Employee {
  id: string
  fullName: string
  nationalId: string
  phoneNumber: string
  role: string
  isActive: boolean
  jobTitle: string
  department: string
  hireDate: string
  gender: number
}

const roleLabels: Record<string, string> = {
  SuperAdmin: '👑 سوبر أدمن',
  Manager: '👔 مدير',
  Employee: '🧑‍💼 موظف'
}

export default function EmployeesPage() {
  const { user } = useAuth()
  const [employees, setEmployees] = useState<Employee[]>([])
  const [loading, setLoading] = useState(true)
  const [searchTerm, setSearchTerm] = useState('')
  const [department, setDepartment] = useState('')
  const [pageNumber, setPageNumber] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const [showAddModal, setShowAddModal] = useState(false)

  const [newEmployee, setNewEmployee] = useState({
    fullName: '', nationalId: '', password: '',
    phoneNumber: '', role: 3,
    dateOfBirth: '', gender: 1, address: '',
    jobTitle: '', department: '', hireDate: '',
    salary: 0, emergencyContact: ''
  })

  const fetchEmployees = async () => {
    setLoading(true)
    try {
      const res = await employeeApi.getAll({
        searchTerm: searchTerm || undefined,
        department: department || undefined,
        pageNumber, pageSize: 20
      })
      const paged = res.data.data
      setEmployees(paged.data)
      setTotalPages(paged.totalPages)
      setTotalCount(paged.totalCount)
    } catch {
      setEmployees([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchEmployees() }, [pageNumber])

  const handleToggleActive = async (id: string) => {
    try {
      await employeeApi.toggleActive(id)
      fetchEmployees()
    } catch { }
  }

  const handleDelete = async (id: string) => {
    if (!confirm('هل أنت متأكد من حذف هذا الموظف؟')) return
    try {
      await employeeApi.delete(id)
      fetchEmployees()
    } catch { }
  }

  const handleAdd = async () => {
    try {
      await employeeApi.create(newEmployee)
      setShowAddModal(false)
      fetchEmployees()
    } catch { }
  }

  const isSuperAdmin = user?.role === 'SuperAdmin'
  const inputClass = "w-full px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400"

  return (
    <AdminLayout>
      <div dir="rtl">
        <div className="flex flex-wrap items-center justify-between gap-3 mb-6">
          <h1 className="text-2xl font-bold text-gray-800">إدارة الموظفين</h1>
          <div className="flex items-center gap-3">
            <span className="bg-blue-100 text-blue-800 text-sm font-semibold px-3 py-1 rounded-full">
              {totalCount.toLocaleString('ar')} موظف
            </span>
            {isSuperAdmin && (
              <button onClick={() => setShowAddModal(true)}
                className="bg-primary hover:bg-primary-dark text-white font-semibold px-5 py-2.5 rounded-xl text-sm">
                ➕ إضافة موظف
              </button>
            )}
          </div>
        </div>

        {/* فلاتر */}
        <div className="bg-white rounded-2xl p-5 shadow-sm mb-6">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
            <input type="text" placeholder="🔍 بحث بالاسم أو الهوية"
              value={searchTerm}
              onChange={e => setSearchTerm(e.target.value)}
              onKeyDown={e => e.key === 'Enter' && fetchEmployees()}
              className="px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400" />
            <input type="text" placeholder="القسم"
              value={department}
              onChange={e => setDepartment(e.target.value)}
              className="px-4 py-2.5 border border-gray-200 rounded-xl text-right text-sm focus:outline-none focus:border-blue-400" />
            <button onClick={() => { setPageNumber(1); fetchEmployees() }}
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
          ) : employees.length === 0 ? (
            <div className="text-center py-20 text-gray-400">
              <div className="text-4xl mb-3">👔</div><p>لا توجد نتائج</p>
            </div>
          ) : (
            <>
              {/* Desktop */}
              <div className="hidden md:block overflow-x-auto">
                <table className="w-full text-sm text-right">
                  <thead className="bg-gray-50 text-gray-500 border-b border-gray-100">
                    <tr>
                      <th className="px-5 py-4 font-semibold">الموظف</th>
                      <th className="px-5 py-4 font-semibold">الهوية</th>
                      <th className="px-5 py-4 font-semibold">المسمى الوظيفي</th>
                      <th className="px-5 py-4 font-semibold">القسم</th>
                      <th className="px-5 py-4 font-semibold">الصلاحية</th>
                      <th className="px-5 py-4 font-semibold">الحالة</th>
                      {isSuperAdmin && <th className="px-5 py-4 font-semibold">إجراءات</th>}
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-50">
                    {employees.map(emp => (
                      <tr key={emp.id} className="hover:bg-gray-50">
                        <td className="px-5 py-4">
                          <p className="font-medium text-gray-800">{emp.fullName}</p>
                          <p className="text-xs text-gray-400">{emp.phoneNumber}</p>
                        </td>
                        <td className="px-5 py-4 text-gray-500 font-mono text-xs">{emp.nationalId}</td>
                        <td className="px-5 py-4 text-gray-600 text-xs">{emp.jobTitle}</td>
                        <td className="px-5 py-4 text-gray-600 text-xs">{emp.department}</td>
                        <td className="px-5 py-4">
                          <span className="bg-purple-50 text-purple-700 text-xs px-3 py-1 rounded-full">
                            {roleLabels[emp.role] || emp.role}
                          </span>
                        </td>
                        <td className="px-5 py-4">
                          {emp.isActive
                            ? <span className="bg-green-50 text-green-700 text-xs px-3 py-1 rounded-full">🟢 نشط</span>
                            : <span className="bg-red-50 text-red-700 text-xs px-3 py-1 rounded-full">🔴 موقوف</span>}
                        </td>
                        {isSuperAdmin && (
                          <td className="px-5 py-4 text-left">
                            <div className="flex gap-2">
                              <button onClick={() => handleToggleActive(emp.id)}
                                className={`text-white text-xs px-3 py-1.5 rounded-lg ${
                                  emp.isActive ? 'bg-yellow-500 hover:bg-yellow-600' : 'bg-green-500 hover:bg-green-600'
                                }`}>
                                {emp.isActive ? 'إيقاف' : 'تفعيل'}
                              </button>
                              <button onClick={() => handleDelete(emp.id)}
                                className="bg-red-500 hover:bg-red-600 text-white text-xs px-3 py-1.5 rounded-lg">
                                حذف
                              </button>
                            </div>
                          </td>
                        )}
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              {/* Mobile */}
              <div className="md:hidden divide-y divide-gray-100">
                {employees.map(emp => (
                  <div key={emp.id} className="p-4">
                    <div className="flex justify-between items-start mb-2">
                      <div>
                        <p className="font-semibold text-gray-800">{emp.fullName}</p>
                        <p className="text-xs text-gray-400">{emp.jobTitle} — {emp.department}</p>
                      </div>
                      {emp.isActive
                        ? <span className="bg-green-50 text-green-700 text-xs px-2 py-1 rounded-full">🟢 نشط</span>
                        : <span className="bg-red-50 text-red-700 text-xs px-2 py-1 rounded-full">🔴 موقوف</span>}
                    </div>
                    <p className="text-xs text-purple-600 mb-3">{roleLabels[emp.role]}</p>
                    {isSuperAdmin && (
                      <div className="flex gap-2">
                        <button onClick={() => handleToggleActive(emp.id)}
                          className={`flex-1 text-white text-xs py-2 rounded-lg ${
                            emp.isActive ? 'bg-yellow-500' : 'bg-green-500'
                          }`}>
                          {emp.isActive ? 'إيقاف' : 'تفعيل'}
                        </button>
                        <button onClick={() => handleDelete(emp.id)}
                          className="flex-1 bg-red-500 text-white text-xs py-2 rounded-lg">حذف</button>
                      </div>
                    )}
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

      {/* Modal إضافة موظف */}
      {showAddModal && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl p-6 w-full max-w-lg max-h-screen overflow-y-auto" dir="rtl">
            <h3 className="text-lg font-bold text-gray-800 mb-4">➕ إضافة موظف جديد</h3>
            <div className="space-y-3">
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">الاسم الكامل *</label>
                  <input className={inputClass} value={newEmployee.fullName}
                    onChange={e => setNewEmployee({ ...newEmployee, fullName: e.target.value })} />
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">رقم الهوية *</label>
                  <input className={inputClass} maxLength={9} value={newEmployee.nationalId}
                    onChange={e => setNewEmployee({ ...newEmployee, nationalId: e.target.value.replace(/\D/g, '') })} />
                </div>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">كلمة السر *</label>
                  <input className={inputClass} type="password" value={newEmployee.password}
                    onChange={e => setNewEmployee({ ...newEmployee, password: e.target.value })} />
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">رقم الهاتف *</label>
                  <input className={inputClass} value={newEmployee.phoneNumber}
                    onChange={e => setNewEmployee({ ...newEmployee, phoneNumber: e.target.value })} />
                </div>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">الصلاحية</label>
                  <select className={inputClass} value={newEmployee.role}
                    onChange={e => setNewEmployee({ ...newEmployee, role: Number(e.target.value) })}>
                    <option value={3}>موظف</option>
                    <option value={2}>مدير</option>
                    <option value={1}>سوبر أدمن</option>
                  </select>
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">الجنس</label>
                  <select className={inputClass} value={newEmployee.gender}
                    onChange={e => setNewEmployee({ ...newEmployee, gender: Number(e.target.value) })}>
                    <option value={1}>ذكر</option>
                    <option value={2}>أنثى</option>
                  </select>
                </div>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">المسمى الوظيفي *</label>
                  <input className={inputClass} value={newEmployee.jobTitle}
                    onChange={e => setNewEmployee({ ...newEmployee, jobTitle: e.target.value })} />
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">القسم *</label>
                  <input className={inputClass} value={newEmployee.department}
                    onChange={e => setNewEmployee({ ...newEmployee, department: e.target.value })} />
                </div>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">تاريخ الميلاد *</label>
                  <input className={inputClass} type="date" value={newEmployee.dateOfBirth}
                    onChange={e => setNewEmployee({ ...newEmployee, dateOfBirth: e.target.value })} />
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">تاريخ التعيين *</label>
                  <input className={inputClass} type="date" value={newEmployee.hireDate}
                    onChange={e => setNewEmployee({ ...newEmployee, hireDate: e.target.value })} />
                </div>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">الراتب</label>
                  <input className={inputClass} type="number" value={newEmployee.salary}
                    onChange={e => setNewEmployee({ ...newEmployee, salary: Number(e.target.value) })} />
                </div>
                <div>
                  <label className="block text-sm font-semibold text-gray-700 mb-1">العنوان</label>
                  <input className={inputClass} value={newEmployee.address}
                    onChange={e => setNewEmployee({ ...newEmployee, address: e.target.value })} />
                </div>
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
    </AdminLayout>
  )
}