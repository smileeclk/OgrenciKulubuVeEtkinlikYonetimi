namespace Model;

public class Etkinlik
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public DateTime Tarih { get; set; }
    public int Kontenjan { get; set; }
}
