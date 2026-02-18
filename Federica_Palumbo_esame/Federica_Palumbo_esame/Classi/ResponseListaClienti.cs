namespace Federica_Palumbo_esame.Classi
{
    public class ResponseListaClienti
    {
        public String? Messaggio { get; set; }
        public List<Cliente> ListaClienti { get; set; } = new();
    }
}
