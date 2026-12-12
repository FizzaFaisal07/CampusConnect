using System;
using System.Collections.Generic;

namespace CampusConnect.Models;

public partial class Company
{
    public int CompanyId { get; set; }

    public string Name { get; set; } = null!;

    public string? Website { get; set; }

    public string? ContactEmail { get; set; }

    public string? Description { get; set; }

    public string? VerificationNotes { get; set; }

    public bool IsArchived { get; set; }

    public virtual ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
}
