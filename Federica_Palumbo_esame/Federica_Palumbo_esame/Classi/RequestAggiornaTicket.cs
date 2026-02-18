namespace Federica_Palumbo_esame.Classi
{
    public class RequestAggiornaTicket
    {
        public int TicketID { get; set; }
        public int ClienteID { get; set; }
        public string? Oggetto { get; set; }
        public DateTime DataApertura { get; set; }
        public string? Stato { get; set; }
    }
}
