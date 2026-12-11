using System;
using System.Collections.Generic;

namespace RestoranAdminPOS.Models;

public partial class Siparisler
{
    public int SiparisId { get; set; }

    public int MasaId { get; set; }

    public int UrunId { get; set; }

    public int? Adet { get; set; }

    public decimal Tutar { get; set; }

    public DateTime? SiparisZamani { get; set; }

    public int? Durum { get; set; }

    public string? SiparisNotu { get; set; }

    public bool Odendi { get; set; }

    public string SandalyeNo { get; set; }
}
