namespace Federica_Palumbo_esame.Classi
{
    public class ResponseConteggioTicket
    {
        public string Messaggio { get; set; } = string.Empty;

        public int TicketAperti { get; set; }
        public int TicketInLavorazione { get; set; }
        public int TicketSospesi { get; set; }
        public int TicketChiusi { get; set; }
    }
}
