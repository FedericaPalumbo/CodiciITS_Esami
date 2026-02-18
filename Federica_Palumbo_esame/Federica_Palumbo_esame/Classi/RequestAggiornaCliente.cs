namespace Federica_Palumbo_esame.Classi
{
    public class RequestAggiornaCliente
    {
        public int ClienteID { get; set; }
        public string? Cognome { get; set; }
        public string? Nome { get; set; }
        public DateTime DataNascita { get; set; }
        public string? Sesso { get; set; }
        public string? ComuneNascita { get; set; }
        public string? ProvinciaNascita { get; set; }
        public string? Telefono { get; set; }
    }
}
