namespace Teretana.Domain
{
    public enum PaketTreninga { JedanMesec = 1, TriMeseca = 3 }
    public enum StatusClanarine { Neplacena, Placena }
    public class Clan
    {
        
            public int Id { get; set; }
            public string Ime { get; set; } = string.Empty;
            public string Prezime { get; set; } = string.Empty;
            public string Jmbg { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string BrojTelefona { get; set; } = string.Empty;
            public PaketTreninga PaketTreninga {  get; set; }
            public StatusClanarine StatusClanarine {  get; set; }
            public DateTime DatumUclanjenja { get; set; }
            public DateTime DatumIstekaClanarine { get; set; }
        
    }
}
