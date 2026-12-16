namespace GrumingInterface_2._0.Models;
public partial class OrderClient
{
    public int IdOrder { get; set; }

    public int IdComp { get; set; }

    public int IdPet { get; set; }

    public string? Comment { get; set; }

    public bool Open { get; set; }

    public virtual ICollection<History> Histories { get; set; } = new List<History>();

    public virtual Complex IdCompNavigation { get; set; } = null!;

    public virtual ClientPet IdPetNavigation { get; set; } = null!;
}