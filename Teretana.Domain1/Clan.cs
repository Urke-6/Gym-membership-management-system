using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Teretana.Domain
{
    public enum PaketTreninga { JedanMesec = 1, TriMeseca = 3 }
    public enum StatusClanarine { Istekla, Aktivna }
    public class Clan
    {
        
            public int Id { get; set; }

            [Required, MaxLength(50)]
            public string Ime { get; set; } = string.Empty;

            [Required, MaxLength(50)]
            public string Prezime { get; set; } = string.Empty;

            [Required, StringLength(13, MinimumLength = 13)]
             public string Jmbg { get; set; } = string.Empty;

            [Required, MaxLength(100)]
            public string Email { get; set; } = string.Empty;

            [Required, MaxLength(20)]
            public string BrojTelefona { get; set; } = string.Empty;
            public PaketTreninga PaketTreninga {  get; set; }
            public StatusClanarine StatusClanarine {  get; set; }
            public DateTime DatumUclanjenja { get; set; }
            public DateTime DatumIstekaClanarine { get; set; }
        [NotMapped]
        public StatusClanarine Status_Clanarine => DatumIstekaClanarine.Date >= DateTime.Today ? StatusClanarine.Aktivna : StatusClanarine.Istekla;
        [NotMapped]
        public bool JeAktivna => DatumIstekaClanarine.Date >= DateTime.Today;

        [NotMapped]
        public string StatusTekst => JeAktivna ? "Aktivna" : "Istekla";

    }
}
