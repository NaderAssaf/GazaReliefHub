using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty; // الاسم الكامل

        public string NationalId { get; set; } = string.Empty; // رقم الهوية الفلسطينية - 9 أرقام - لا يتكرر

        public string PasswordHash { get; set; } = string.Empty; // كلمة السر مشفرة - لا تُحفظ أبداً كنص عادي

        public string PhoneNumber { get; set; } = string.Empty; // رقم الهاتف

        public UserRole Role { get; set; } // الدور: SuperAdmin / Manager / Employee

        public bool IsActive { get; set; } = true; // هل الحساب مفعّل - الأدمن يقدر يوقفه

        // العلاقات
        public Employee? Employee { get; set; } // بيانات الموظف التفصيلية
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}