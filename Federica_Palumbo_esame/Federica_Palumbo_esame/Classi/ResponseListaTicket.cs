namespace Federica_Palumbo_esame.Classi
{
    public class ResponseListaTicket
    {
        public string Messaggio { get; set; } = string.Empty;
        public List<Ticket> ListaTicket { get; set; } = new();
    }
}
