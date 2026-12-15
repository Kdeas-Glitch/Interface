using System;
using System.Collections.Generic;

namespace GrumingInterface_2._0.Models;

public partial class Breed
{
    public int IdBreed { get; set; }

    public string Name { get; set; } = null!;

    /// <summary>
    /// Наценка
    /// </summary>
    public int Markup { get; set; }

    /// <summary>
    /// Доп время
    /// </summary>
    public int AddTime { get; set; }

    public int IdType { get; set; }

    public virtual ICollection<ClientPet> ClientPets { get; set; } = new List<ClientPet>();

    public virtual TypeAnimal IdTypeNavigation { get; set; } = null!;
}
