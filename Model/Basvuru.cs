namespace Model;

public class Basvuru : TemelVarlik
{
    public int UyeId { get; set; }

    public int EtkinlikId { get; set; }

    public DateTime BasvuruTarihi { get; set; }

    public string UyeAdi { get; set; } = "";

    public string EtkinlikAdi { get; set; } = "";
}