namespace Teretana.Domain 
{
    public class Clan 
    {
        public int Id { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Jmbg { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string BrojTelefona { get; set; } = string.Empty;
        public DateTime DatumUclanjenja { get; set; }
        public DateTime IsteklaClanarina { get; set; }
    }
}
