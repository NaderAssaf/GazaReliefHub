using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public Guid UserId { get; set; } // FK - مرتبط بحساب المستخدم

        // البيانات الشخصية
        public string ProfileImagePath { get; set; } = string.Empty; // مسار صورة الموظف على السيرفر

        public DateTime DateOfBirth { get; set; } // تاريخ الميلاد

        public Gender Gender { get; set; } // الجنس

        public string Address { get; set; } = string.Empty; // العنوان السكني

        public string? EmergencyContact { get; set; } // رقم شخص يُتصل به في الطوارئ

        // البيانات الوظيفية
        public string JobTitle { get; set; } = string.Empty; // المسمى الوظيفي (مثال: مسؤول توزيع)

        public string Department { get; set; } = string.Empty; // القسم (مثال: قسم التوزيع / قسم المخزون)

        public DateTime HireDate { get; set; } // تاريخ التعيين

        public decimal Salary { get; set; } // الراتب الشهري - لا يراه إلا SuperAdmin

        public string? BankAccount { get; set; } // رقم الحساب البنكي لصرف الراتب

        // الـ CV والمؤهلات
        public string? CvFilePath { get; set; } // مسار ملف الـ CV على السيرفر

        public string? Qualifications { get; set; } // المؤهلات العلمية بالعربي

        public string? PreviousExperience { get; set; } // الخبرات السابقة

        public string? Notes { get; set; } // ملاحظات الإدارة على الموظف

        // العلاقات
        public User User { get; set; } = null!; // حساب المستخدم المرتبط
    }
}