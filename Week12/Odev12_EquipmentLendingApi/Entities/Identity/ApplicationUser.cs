using System;
using Microsoft.AspNetCore.Identity;

namespace EquipmentLendingApi.Entities.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public ICollection<BorrowRecord> BorrowRecords { get; set; }
        = new List<BorrowRecord>();
}
