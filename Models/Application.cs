using System;
using System.Collections.Generic;

namespace CampusConnect.Models;

public partial class Application
{
    public int ApplicationId { get; set; }

    public int StudentLoginId { get; set; }

    public int OpportunityId { get; set; }

    public DateTime AppliedAt { get; set; }

    public string Status { get; set; } = null!;

    public string? CoverLetter { get; set; }

    public string? CvPath { get; set; }

    public DateTime? WithdrawnAt { get; set; }

    public virtual ICollection<ApplicationStatusHistory> ApplicationStatusHistories { get; set; } = new List<ApplicationStatusHistory>();

    public virtual Opportunity Opportunity { get; set; } = null!;

    public virtual Login StudentLogin { get; set; } = null!;
}
