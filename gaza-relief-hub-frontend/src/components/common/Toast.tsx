import { useEffect } from 'react'

interface ToastProps {
  message: string
  type: 'success' | 'error' | 'warning' | 'info'
  onClose: () => void
}

const toastConfig = {
  success: { icon: '✅', bg: 'bg-green-50', border: 'border-green-200', text: 'text-green-700' },
  error: { icon: '❌', bg: 'bg-red-50', border: 'border-red-200', text: 'text-red-700' },
  warning: { icon: '⚠️', bg: 'bg-yellow-50', border: 'border-yellow-200', text: 'text-yellow-700' },
  info: { icon: 'ℹ️', bg: 'bg-blue-50', border: 'border-blue-200', text: 'text-blue-700' },
}

export default function Toast({ message, type, onClose }: ToastProps) {
  const config = toastConfig[type]

  useEffect(() => {
    const timer = setTimeout(onClose, 4000)
    return () => clearTimeout(timer)
  }, [])

  return (
    <div className={`
      fixed top-4 left-1/2 -translate-x-1/2 z-50
      flex items-center gap-3 px-5 py-3 rounded-xl border shadow-lg
      ${config.bg} ${config.border} ${config.text}
      animate-bounce-in min-w-72 max-w-sm
    `} dir="rtl">
      <span className="text-lg">{config.icon}</span>
      <p className="text-sm font-medium flex-1">{message}</p>
      <button onClick={onClose} className="text-lg opacity-60 hover:opacity-100">✕</button>
    </div>
  )
}