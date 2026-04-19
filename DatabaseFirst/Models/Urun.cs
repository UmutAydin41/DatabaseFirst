using System;
using System.Collections.Generic;

namespace DatabaseFirst.Models;

public partial class Urun
{
    public int Id { get; set; }

    public string? UrunAd { get; set; }

    public decimal? UrunFiyat { get; set; }

    public int? UrunStok { get; set; }
}
