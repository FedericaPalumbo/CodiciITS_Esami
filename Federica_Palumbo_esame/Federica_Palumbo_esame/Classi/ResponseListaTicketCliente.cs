namespace Federica_Palumbo_esame.Classi
{
    public class ResponseListaTicketCliente
    {
        public string Messaggio { get; set; } = string.Empty;
        public List<Ticket> ListaTicket { get; set; } = new List<Ticket>();
    }
}
