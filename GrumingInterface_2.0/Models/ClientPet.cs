using System;
using System.Collections.Generic;

namespace GrumingInterface_2._0.Models;

public partial class ClientPet
{
    public int IdPet { get; set; }

    public int IdClient { get; set; }

    public int IdBreed { get; set; }

    public string Name { get; set; } = null!;

    public string? Comment { get; set; }

    public virtual Breed IdBreedNavigation { get; set; } = null!;

    //public virtual Client IdClientNavigation { get; set; } = null!;


}
