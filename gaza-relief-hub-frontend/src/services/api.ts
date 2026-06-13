import axios from 'axios'

// عنوان الـ API - غيّر الـ port حسب مشروعك
const API_URL = 'https://localhost:63685/api'

// إنشاء instance من axios مع إعدادات موحدة
const api = axios.create({
  baseURL: API_URL,
  headers: {
    'Content-Type': 'application/json',
  },
})

// Request Interceptor - يضيف التوكن تلقائياً لكل طلب
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('accessToken')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// Response Interceptor - يعالج انتهاء التوكن
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    if (error.response?.status === 401) {
      // التوكن انتهى - نجدده
      const refreshToken = localStorage.getItem('refreshToken')
      if (refreshToken) {
        try {
          const response = await axios.post(`${API_URL}/auth/refresh`, {
            refreshToken
          })
          const { accessToken } = response.data.data
          localStorage.setItem('accessToken', accessToken)
          // نعيد الطلب الأصلي بالتوكن الجديد
          error.config.headers.Authorization = `Bearer ${accessToken}`
          return api(error.config)
        } catch {
          // فشل التجديد - نسجل خروج
          localStorage.clear()
          window.location.href = '/admin/login'
        }
      }
    }
    return Promise.reject(error)
  }
)

// ===== Family APIs =====
export const familyApi = {
  register: (data: unknown) =>
    api.post('/families/register', data),

  login: (nationalId: string, pinCode: string) =>
    api.post('/families/login', { nationalId, pinCode }),

  getById: (id: string) =>
    api.get(`/families/${id}`),

  search: (params: {
    searchTerm?: string
    governorate?: string
    area?: string
    isVerified?: boolean
    pageNumber?: number
    pageSize?: number
  }) => api.get('/families', { params }),

  update: (id: string, data: unknown) =>
    api.put(`/families/${id}`, data),

  verify: (id: string) =>
    api.patch(`/families/${id}/verify`),

  delete: (id: string) =>
    api.delete(`/families/${id}`),
}

// ===== Auth APIs =====
export const authApi = {
  login: (nationalId: string, password: string) =>
    api.post('/auth/login', { nationalId, password }),

  logout: (refreshToken: string) =>
    api.post('/auth/logout', { refreshToken }),

  refresh: (refreshToken: string) =>
    api.post('/auth/refresh', { refreshToken }),
}

// ===== AidRequest APIs =====
export const aidRequestApi = {
  create: (data: unknown) =>
    api.post('/aidrequests', data),

  getByFamily: (familyId: string) =>
    api.get(`/aidrequests/family/${familyId}`),

  getByStatus: (status: number, pageNumber = 1, pageSize = 20) =>
    api.get(`/aidrequests/by-status/${status}`, {
      params: { pageNumber, pageSize }
    }),

  approve: (id: string) =>
    api.patch(`/aidrequests/${id}/approve`),

  reject: (id: string, reason: string) =>
    api.patch(`/aidrequests/${id}/reject`, { reason }),

  getDashboard: () =>
    api.get('/aidrequests/dashboard'),
}
export const inventoryApi = {
  getAll: (pageNumber = 1, pageSize = 20) =>
    api.get('/inventory', { params: { pageNumber, pageSize } }),

  getById: (id: string) =>
    api.get(`/inventory/${id}`),

  create: (data: unknown) =>
    api.post('/inventory', data),

  update: (id: string, data: unknown) =>
    api.put(`/inventory/${id}`, data),

  getLowStock: () =>
    api.get('/inventory/low-stock'),

  getExpiring: (days = 30) =>
    api.get('/inventory/expiring', { params: { days } }),

  delete: (id: string) =>
    api.delete(`/inventory/${id}`),
}
export const volunteerApi = {
  register: (data: unknown) =>
    api.post('/volunteers/register', data),

  search: (params: {
    searchTerm?: string
    area?: string
    isAvailable?: boolean
    isApproved?: boolean
    pageNumber?: number
    pageSize?: number
  }) => api.get('/volunteers', { params }),

  approve: (id: string) =>
    api.patch(`/volunteers/${id}/approve`),

  toggleAvailability: (id: string) =>
    api.patch(`/volunteers/${id}/toggle-availability`),

  delete: (id: string) =>
    api.delete(`/volunteers/${id}`),
}

export const employeeApi = {
  getAll: (params: {
    searchTerm?: string
    department?: string
    pageNumber?: number
    pageSize?: number
  }) => api.get('/employees', { params }),

  create: (data: unknown) =>
    api.post('/employees', data),

  toggleActive: (id: string) =>
    api.patch(`/employees/${id}/toggle-active`),

  delete: (id: string) =>
    api.delete(`/employees/${id}`),
}
export const distributionApi = {
  getAll: (pageNumber = 1, pageSize = 20) =>
    api.get('/distributions', { params: { pageNumber, pageSize } }),

  getByFamily: (familyId: string) =>
    api.get(`/distributions/family/${familyId}`),

  getByVolunteer: (volunteerId: string) =>
    api.get(`/distributions/volunteer/${volunteerId}`),

  create: (data: unknown) =>
    api.post('/distributions', data),
}

export default api