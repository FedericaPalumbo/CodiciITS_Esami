namespace Federica_Palumbo_esame.Classi
{
    public class Cliente
    {
        public Int32 ClienteID { get; set; }
        public String? Cognome { get; set; }
        public String? Nome { get; set; }
        public DateTime DataNascita { get; set; }
        public String? Sesso { get; set; }
        public String? ComuneNascita { get; set; }
        public String? ProvinciaNascita { get; set; }
        public String? Telefono { get; set; }
        public Cliente()
        {
        }
    }
}
