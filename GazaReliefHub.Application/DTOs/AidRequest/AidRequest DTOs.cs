using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.AidRequest
{
    public class CreateAidRequestDto
    {
        public Guid FamilyId { get; set; }
        public AidType AidType { get; set; }
        public string? Notes { get; set; }
    }

    public class AidRequestResponseDto
    {
        public Guid Id { get; set; }
        public Guid FamilyId { get; set; }
        public string FamilyHeadName { get; set; } = string.Empty;
        public AidType AidType { get; set; }
        public string? Notes { get; set; }
        public RequestStatus Status { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string MonthYear { get; set; } = string.Empty;
    }

    public class DashboardStatsDto
    {
        public int TotalFamilies { get; set; }         // إجمالي العائلات
        public int TotalMembers { get; set; }          // إجمالي الأفراد
        public int PendingRequests { get; set; }       // طلبات بانتظار المراجعة
        public int ApprovedRequests { get; set; }      // طلبات موافق عليها
        public int TotalDistributions { get; set; }    // إجمالي التوزيعات
        public int ActiveVolunteers { get; set; }      // متطوعون نشطون
        public int LowStockItems { get; set; }         // أصناف تحت حد التنبيه
        public Dictionary<string, int> RequestsByType { get; set; } = new();
    }
}