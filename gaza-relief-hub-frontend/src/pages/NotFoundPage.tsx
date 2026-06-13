import { useNavigate } from 'react-router-dom'

export default function NotFoundPage() {
  const navigate = useNavigate()

  return (
    <div className="min-h-screen bg-gray-100 flex items-center justify-center p-4" dir="rtl">
      <div className="bg-white rounded-2xl shadow-lg p-10 text-center max-w-md w-full">
        <div className="text-7xl mb-4">🔍</div>
        <h1 className="text-4xl font-bold text-primary mb-2">404</h1>
        <p className="text-gray-500 mb-6">الصفحة التي تبحث عنها غير موجودة</p>
        <div className="flex gap-3 justify-center">
          <button
            onClick={() => navigate('/')}
            className="bg-primary hover:bg-primary-dark text-white font-bold px-6 py-3 rounded-xl transition-colors"
          >
            الصفحة الرئيسية
          </button>
          <button
            onClick={() => navigate(-1)}
            className="border-2 border-primary text-primary font-bold px-6 py-3 rounded-xl hover:bg-blue-50 transition-colors"
          >
            رجوع
          </button>
        </div>
      </div>
    </div>
  )
}