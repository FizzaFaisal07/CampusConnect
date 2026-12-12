using System;
using System.Collections.Generic;

namespace CampusConnect.Models;

public partial class StudentProfile
{
    public int ProfileId { get; set; }

    public int LoginId { get; set; }

    public string FullName { get; set; } = null!;

    public string UniversityEmail { get; set; } = null!;

    public string Department { get; set; } = null!;

    public int Semester { get; set; }

    public decimal Cgpa { get; set; }

    public string? Skills { get; set; }

    public string? CvPath { get; set; }

    public virtual Login Login { get; set; } = null!;
}
