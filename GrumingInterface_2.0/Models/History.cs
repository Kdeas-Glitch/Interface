using System.Collections;

namespace GrumingInterface_2._0.Models;


public partial class History
{
    public int IdHistory { get; set; }

    public string? Comment { get; set; }

    public DateOnly PlanDate { get; set; }

    public int IdOrder { get; set; }

    public string? Status { get; set; }

    public TimeOnly Time { get; set; }

    public virtual OrderClient IdOrderNavigation { get; set; } = null!;
}