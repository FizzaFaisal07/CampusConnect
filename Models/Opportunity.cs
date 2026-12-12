using System;
using System.Collections.Generic;

namespace CampusConnect.Models;

public partial class Opportunity
{
    public int OpportunityId { get; set; }

    public int CompanyId { get; set; }

    public string Title { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? Location { get; set; }

    public DateTime Deadline { get; set; }

    public int Positions { get; set; }

    public decimal MinCgpa { get; set; }

    public int MinSemester { get; set; }

    public string? DepartmentRule { get; set; }

    public string? RequiredSkills { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual Company Company { get; set; } = null!;
}
