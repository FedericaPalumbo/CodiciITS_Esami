namespace Federica_Palumbo_esame.Classi
{
    public class Ticket
    {
        public Int32 TicketID { get; set; }
        public Int32 ClienteID { get; set; }
        public String? Oggetto { get; set; }
        public DateTime? DataApertura { get; set; }
        public DateTime? DataChiusura { get; set; }
        public String? Stato { get; set; }
        public string Cognome { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public Ticket()
        {
        }
    }
}
