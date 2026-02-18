namespace Federica_Palumbo_esame.Classi
{
    public class RequestInserisciTicket
    {
        public int ClienteID { get; set; }
        public string? Oggetto { get; set; }
        public DateTime DataApertura { get; set; }
        public string? Stato { get; set; }
    }
}
