using System;
using System.Collections.Generic;
using System.Text;

namespace GazaReliefHub.Domain.Enums
{
    public enum RequestStatus
    {
        Pending = 1,      // بانتظار المراجعة
Approved = 2,     // تمت الموافقة
Rejected = 3,     // مرفوض
Distributed = 4  // تم التوزيع
    }
}
