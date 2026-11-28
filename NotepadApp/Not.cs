namespace NotepadApp;

// Not bilgilerini saklayan temel sınıf
public class Not
{
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime DuzenlemeTarihi { get; set; }

    // ListBox içinde not başlığının görünmesini sağlar
    public override string ToString()
    {
        return Baslik;
    }
}
