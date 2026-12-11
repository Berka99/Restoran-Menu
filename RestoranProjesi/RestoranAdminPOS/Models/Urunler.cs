using System;
using System.Collections.Generic;

namespace RestoranAdminPOS.Models;

public partial class Urunler
{
    public int UrunId { get; set; }

    public string UrunAdi { get; set; } = null!;

    public decimal BirimFiyat { get; set; }

    public int? KategoriId { get; set; }

    public string? Aciklama { get; set; }

    public virtual Kategoriler? Kategori { get; set; }
}
