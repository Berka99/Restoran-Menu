using System;
using System.Collections.Generic;

namespace RestoranAdminPOS.Models;

public partial class Masalar
{
    public int MasaId { get; set; }

    public string MasaNo { get; set; } = null!;

    public string Bolge { get; set; } = null!;

    public int? Durum { get; set; }

    public decimal OdenenTutar { get; set; }
}
