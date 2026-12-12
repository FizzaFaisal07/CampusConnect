using System;
using System.Collections.Generic;

namespace CampusConnect.Models;

public partial class ApplicationStatusHistory
{
    public int HistoryId { get; set; }

    public int ApplicationId { get; set; }

    public string? OldStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public string ChangedBy { get; set; } = null!;

    public DateTime ChangedAt { get; set; }

    public string? Note { get; set; }

    public virtual Application Application { get; set; } = null!;
}
