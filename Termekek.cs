using System;
using System.Collections.Generic;

namespace vizprog_beadando.Modellek;

public partial class Termekek
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;
    public int Egysegar { get; set; }

    public int KategoriaId { get; set; }

    public virtual Kategoriak Kategoria { get; set; } = null!;

    public virtual ICollection<RaktarKeszlet> RaktarKeszlet { get; set; } = new List<RaktarKeszlet>();
}