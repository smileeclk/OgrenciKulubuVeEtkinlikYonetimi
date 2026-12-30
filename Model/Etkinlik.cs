namespace Model;

public class Etkinlik : TemelVarlik
{
    public string Ad { get; set; } = "";

    public DateTime Tarih { get; set; }

    public int Kontenjan { get; set; }
}