using System;
using System.Collections.Generic;

namespace vizprog_beadando.Modellek;

public partial class RaktarKeszlet
{
    public int Id { get; set; }

    public int TermekId { get; set; }

    public int Mennyiseg { get; set; }

    public string? PolcHelye { get; set; }

    public virtual Termekek Termek { get; set; } = null!;
}
