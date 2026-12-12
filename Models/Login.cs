using System;
using System.Collections.Generic;

namespace CampusConnect.Models;

public partial class Login
{
    public int PkId { get; set; }

    public string StrUserName { get; set; } = null!;

    public string StrUserPass { get; set; } = null!;

    public string StrRole { get; set; } = null!;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual StudentProfile? StudentProfile { get; set; }
}
