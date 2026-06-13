namespace GazaReliefHub.Application.DTOs.Employee
{
    public class UpdateSalaryDto
    {
        public decimal Salary { get; set; }        // الراتب الجديد
        public string? BankAccount { get; set; }   // رقم الحساب البنكي
    }
}