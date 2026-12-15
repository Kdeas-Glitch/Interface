namespace GrumingInterface_2._0.Models;

public class Complex
{
    public int IdComp { get; set; }

    public int Name { get; set; }

    public virtual ICollection<Service> IdServices { get; set; } = new List<Service>();
}


