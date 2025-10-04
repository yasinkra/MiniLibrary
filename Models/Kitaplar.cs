using System;
using System.Collections.Generic;

namespace MiniLibrary.Models;

public partial class Kitaplar
{
    public int Id { get; set; }

    public string KitapAdi { get; set; } = null!;

    public int YazarId { get; set; }

    public virtual Yazarlar Yazar { get; set; } = null!;
}
