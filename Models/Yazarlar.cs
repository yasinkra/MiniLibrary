using System;
using System.Collections.Generic;

namespace MiniLibrary.Models;

public partial class Yazarlar
{
    public int Id { get; set; }

    public string YazarAdi { get; set; } = null!;

    public string YazarSoyadi { get; set; } = null!;

    public virtual ICollection<Kitaplar> Kitaplars { get; set; } = new List<Kitaplar>();
}
