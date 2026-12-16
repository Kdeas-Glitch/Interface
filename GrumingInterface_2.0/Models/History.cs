using System.Collections;

namespace GrumingInterface_2._0.Models;


public partial class History
{
    public int IdHistory { get; set; }

    public BitArray IsComplete { get; set; } = null!;

    public string? Comment { get; set; }

    public DateOnly PlanDate { get; set; }

    public int IdOrder { get; set; }

    public virtual OrderClient IdOrderNavigation { get; set; } = null!;
}