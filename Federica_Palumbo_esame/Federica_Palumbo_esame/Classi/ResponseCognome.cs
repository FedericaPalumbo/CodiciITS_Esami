namespace Federica_Palumbo_esame.Classi
{
    public class ResponseCognome
    {
        public string Messaggio { get; set; } = string.Empty;
        public List<Cliente> ListaClienti { get; set; } = new List<Cliente>();
    }
}
