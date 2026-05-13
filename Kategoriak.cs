using System;
using System.Collections.Generic;

namespace vizprog_beadando.Modellek;

public partial class Kategoriak
{
    public int Id { get; set; }

    public string Megnevezes { get; set; } = null!;

    public virtual ICollection<Termekek> Termekeks { get; set; } = new List<Termekek>();
}