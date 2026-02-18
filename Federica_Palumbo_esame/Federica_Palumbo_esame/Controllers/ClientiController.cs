using Azure;
using Azure.Core;
using Federica_Palumbo_esame.Classi;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Data;
using System.Numerics;
namespace Federica_Palumbo_esame.Controllers
{
    [Route("clienti")]
    [ApiController]
    public class ClientiController : ControllerBase
    {
        //1. Get: restituisce tutta la lista di clienti (non occorre classe request)
        [Route("listaClienti")]
        [HttpGet]
        public ResponseListaClienti GetListaClienti()
        {
            ResponseListaClienti response = new ResponseListaClienti();

            SqlConnection? mySqlConnection = null;

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                mySqlConnection = new SqlConnection(stringaConnessione);
                mySqlConnection.Open();

                SqlCommand mySqlCommand = new SqlCommand(
                    "SELECT * FROM tClienti",
                    mySqlConnection);

                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();

                while (mySqlDataReader.Read())
                {
                    Cliente myCliente = new Cliente
                    {
                        ClienteID = Convert.ToInt32(mySqlDataReader["ClienteID"]),
                        Cognome = Convert.ToString(mySqlDataReader["Cognome"]),
                        Nome = Convert.ToString(mySqlDataReader["Nome"]),
                        DataNascita = Convert.ToDateTime(mySqlDataReader["DataNascita"]),
                        Sesso = Convert.ToString(mySqlDataReader["Sesso"]),
                        ComuneNascita = Convert.ToString(mySqlDataReader["ComuneNascita"]),
                        ProvinciaNascita = Convert.ToString(mySqlDataReader["ProvinciaNascita"]),
                        Telefono = Convert.ToString(mySqlDataReader["Telefono"])
                    };

                    response.ListaClienti.Add(myCliente);
                }

                response.Messaggio = "Lista clienti recuperata correttamente";
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante il recupero dei clienti " + ex.Message;
            }
            finally
            {
                if (mySqlConnection != null)
                    mySqlConnection.Close();
            }

            return response;
        }

        //2. Get: restituisce un solo cliente tramite invio ClienteID (non occorre classe request)
        [Route("cliente")]
        [HttpGet]
        public ResponseCliente GetCliente(int ClienteID)
        {
            ResponseCliente response = new ResponseCliente();
            SqlConnection? mySqlConnection = null;

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                mySqlConnection = new SqlConnection(stringaConnessione);

                SqlCommand mySqlCommand = new SqlCommand(
                    "SELECT * FROM TClienti WHERE ClienteID = @ClienteID",
                    mySqlConnection);

                mySqlCommand.Parameters.AddWithValue("@ClienteID", ClienteID);

                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();

                if (mySqlDataReader.Read())
                {
                    response.Cliente = new Cliente
                    {
                        ClienteID = Convert.ToInt32(mySqlDataReader["ClienteID"]),
                        Cognome = Convert.ToString(mySqlDataReader["Cognome"]),
                        Nome = Convert.ToString(mySqlDataReader["Nome"]),
                        DataNascita = Convert.ToDateTime(mySqlDataReader["DataNascita"]),
                        Sesso = Convert.ToString(mySqlDataReader["Sesso"]),
                        ComuneNascita = Convert.ToString(mySqlDataReader["ComuneNascita"]),
                        ProvinciaNascita = Convert.ToString(mySqlDataReader["ProvinciaNascita"]),
                        Telefono = Convert.ToString(mySqlDataReader["Telefono"])
                    };

                    response.Messaggio = "Cliente trovato";
                }
                else
                {
                    response.Messaggio = "Cliente non trovato";
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante il recupero del cliente " + ex.Message;
            }
            finally
            {
                if (mySqlConnection != null)
                    mySqlConnection.Close();
            }

            return response;
        }
        //3. Post: Inserimento di un nuovo Cliente inviato tramite post
        [Route("inserisciCliente")]
        [HttpPost]
        public ResponseInserisciCliente PostInserisciCliente(RequestInserisciCliente request)
        {
            ResponseInserisciCliente response = new ResponseInserisciCliente();
            SqlConnection? mySqlConnection = null;

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                mySqlConnection = new SqlConnection(stringaConnessione);
                mySqlConnection.Open();

                SqlCommand mySqlCommandInsertCliente = new SqlCommand();
                mySqlCommandInsertCliente.Connection = mySqlConnection;

                mySqlCommandInsertCliente.Parameters.Add("@Cognome", SqlDbType.NVarChar).Value = request.Cognome;
                mySqlCommandInsertCliente.Parameters.Add("@Nome", SqlDbType.NVarChar).Value = request.Nome;
                mySqlCommandInsertCliente.Parameters.Add("@DataNascita", SqlDbType.Date).Value = request.DataNascita;
                mySqlCommandInsertCliente.Parameters.Add("@Sesso", SqlDbType.NVarChar).Value = request.Sesso;
                mySqlCommandInsertCliente.Parameters.Add("@ComuneNascita", SqlDbType.NVarChar).Value = request.ComuneNascita;
                mySqlCommandInsertCliente.Parameters.Add("@ProvinciaNascita", SqlDbType.NVarChar).Value = request.ProvinciaNascita;
                mySqlCommandInsertCliente.Parameters.Add("@Telefono", SqlDbType.NVarChar).Value = request.Telefono;

                string sql = @"
            INSERT INTO TClienti
            (Cognome, Nome, DataNascita, Sesso, ComuneNascita, ProvinciaNascita, Telefono)
            VALUES
            (@Cognome, @Nome, @DataNascita, @Sesso, @ComuneNascita, @ProvinciaNascita, @Telefono)
        ";

                mySqlCommandInsertCliente.CommandText = sql;

                int numClientiInseriti = mySqlCommandInsertCliente.ExecuteNonQuery();

                response.Messaggio = "Cliente inserito correttamente";
                response.NumeroClientiInseriti = numClientiInseriti;
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante l'inserimento del cliente " + ex.Message;
                response.NumeroClientiInseriti = 0;
            }
            finally
            {
                if (mySqlConnection != null)
                    mySqlConnection.Close();
            }

            return response;
        }
        //4. Put: riceve un ClienteID e tutti i dati del cliente e aggiorna i dati. Se il ClienteID non esiste lo comunica tramite messaggio nel response
        [Route("aggiornaCliente")]
        [HttpPut]
        public ResponseAggiornaCliente PutAggiornaCliente(RequestAggiornaCliente request)
        {
            ResponseAggiornaCliente response = new ResponseAggiornaCliente();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    string sql = @"
                UPDATE TClienti
                SET
                    Cognome = @Cognome,
                    Nome = @Nome,
                    DataNascita = @DataNascita,
                    Sesso = @Sesso,
                    ComuneNascita = @ComuneNascita,
                    ProvinciaNascita = @ProvinciaNascita,
                    Telefono = @Telefono
                WHERE ClienteID = @ClienteID
            ";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@ClienteID", SqlDbType.Int).Value = request.ClienteID;
                        cmd.Parameters.Add("@Cognome", SqlDbType.NVarChar).Value = request.Cognome ?? "";
                        cmd.Parameters.Add("@Nome", SqlDbType.NVarChar).Value = request.Nome ?? "";
                        cmd.Parameters.Add("@DataNascita", SqlDbType.Date).Value = request.DataNascita.Date;
                        cmd.Parameters.Add("@Sesso", SqlDbType.NVarChar).Value = request.Sesso ?? "";
                        cmd.Parameters.Add("@ComuneNascita", SqlDbType.NVarChar).Value = request.ComuneNascita ?? "";
                        cmd.Parameters.Add("@ProvinciaNascita", SqlDbType.NVarChar).Value = request.ProvinciaNascita ?? "";
                        cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar).Value = request.Telefono ?? "";

                        int aggiornati = cmd.ExecuteNonQuery();

                        response.NumeroClientiAggiornati = aggiornati;
                        response.Messaggio = aggiornati > 0
                            ? "Cliente aggiornato correttamente"
                            : "ClienteID non trovato";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante l'aggiornamento: " + ex.Message;
                response.NumeroClientiAggiornati = 0;
            }

            return response;
        }
        //5. Delete: riceve un ClienteID e lo elimina. Se il ClienteID non esiste lo comunica tramite messaggio nel response.Se al cliente sono associati
        // dei Ticket deve comunicarlo tramite messaggio nel response e non deve eliminare il Cliente(integrità referenziale)

        [Route("eliminaCliente")]
        [HttpDelete]
        public ResponseEliminaCliente DeleteEliminaCliente([FromBody] RequestEliminaCliente request)
        {
            ResponseEliminaCliente response = new ResponseEliminaCliente();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    // Controllo esistenza cliente
                    string sqlCheckCliente = "SELECT COUNT(*) FROM TClienti WHERE ClienteID = @ClienteID";
                    using (SqlCommand cmdCheckCliente = new SqlCommand(sqlCheckCliente, conn))
                    {
                        cmdCheckCliente.Parameters.Add("@ClienteID", SqlDbType.Int).Value = request.ClienteID;

                        int clienteEsiste = (int)cmdCheckCliente.ExecuteScalar();
                        if (clienteEsiste == 0)
                        {
                            response.Messaggio = "ClienteID non esistente";
                            response.NumeroClientiEliminati = 0;
                            return response;
                        }
                    }

                    // Controllo ticket associati
                    string sqlCheckTicket = "SELECT COUNT(*) FROM TTicket WHERE ClienteID = @ClienteID";
                    using (SqlCommand cmdCheckTicket = new SqlCommand(sqlCheckTicket, conn))
                    {
                        cmdCheckTicket.Parameters.Add("@ClienteID", SqlDbType.Int).Value = request.ClienteID;

                        int ticketAssociati = (int)cmdCheckTicket.ExecuteScalar();

                        if (ticketAssociati > 0)
                        {
                            response.Messaggio = "Impossibile eliminare il cliente: esistono ticket associati";
                            response.NumeroClientiEliminati = 0;
                            return response;
                        }
                    }

                    // Eliminazione cliente
                    string sqlDelete = "DELETE FROM TClienti WHERE ClienteID = @ClienteID";
                    using (SqlCommand cmdDelete = new SqlCommand(sqlDelete, conn))
                    {
                        cmdDelete.Parameters.Add("@ClienteID", SqlDbType.Int).Value = request.ClienteID;

                        int eliminati = cmdDelete.ExecuteNonQuery();

                        response.NumeroClientiEliminati = eliminati;
                        response.Messaggio = "Cliente eliminato correttamente";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante l'eliminazione: " + ex.Message;
                response.NumeroClientiEliminati = 0;
            }

            return response;
        }

        //6. Get: riceve una stringa e restituisce i clienti che nel cognome contengono quella stringa(ricerca parziale like) (non occorre classe request)
        [Route("ricercaPerCognome")]
        [HttpGet]
        public ResponseCognome GetClientiPerCognome(string testo)
        {
            ResponseCognome response = new ResponseCognome();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    string sql = @"
                SELECT * FROM TClienti WHERE Cognome LIKE @Testo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Testo", SqlDbType.NVarChar).Value = "%" + testo + "%";

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Cliente cliente = new Cliente
                                {
                                    ClienteID = Convert.ToInt32(reader["ClienteID"]),
                                    Cognome = Convert.ToString(reader["Cognome"]),
                                    Nome = Convert.ToString(reader["Nome"]),
                                    DataNascita = Convert.ToDateTime(reader["DataNascita"]),
                                    Sesso = Convert.ToString(reader["Sesso"]),
                                    ComuneNascita = Convert.ToString(reader["ComuneNascita"]),
                                    ProvinciaNascita = Convert.ToString(reader["ProvinciaNascita"]),
                                    Telefono = Convert.ToString(reader["Telefono"])
                                };

                                response.ListaClienti.Add(cliente);
                            }
                        }
                    }
                }

                response.Messaggio = response.ListaClienti.Count > 0
                    ? "Clienti trovati"
                    : "Nessun cliente trovato";
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante la ricerca: " + ex.Message;
            }

            return response;
        }
        //7. Get: riceve una stringa con una provincia. Resituisce il numero di clienti  di quella provincia(non occorre classe request)
        [Route("numeroClientiProvincia")]
        [HttpGet]
        public ResponseNumeroClientiPerProvincia GetNumeroClientiProvincia(string provincia)
        {
            ResponseNumeroClientiPerProvincia response = new ResponseNumeroClientiPerProvincia();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    string sql = @"
                SELECT COUNT(*) FROM TClienti WHERE ProvinciaNascita = @Provincia";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Provincia", SqlDbType.NVarChar).Value = provincia;

                        int numeroClienti = (int)cmd.ExecuteScalar();

                        response.NumeroClienti = numeroClienti;
                        response.Messaggio = numeroClienti > 0
                            ? "Clienti trovati"
                            : "Nessun cliente trovato per la provincia indicata";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante la ricerca: " + ex.Message;
                response.NumeroClienti = 0;
            }

            return response;
        }



        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //ESERCIZIO BONUS
        //1. FATTO

        //2. Creare in ClientiController un chiamata in Get (no classe request, solo classe Response) che riceve un ClienteID e restituisce CodiceFiscale
        //(completo di codice catastale e codice di controllo) e Messaggio
        [Route("codiceFiscale")]
        [HttpGet]
        public ResponseCodiceFiscale GetCodiceFiscale(int clienteID)
        {
            ResponseCodiceFiscale response = new ResponseCodiceFiscale();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    string sql = @"
                SELECT c.Cognome,c.Nome,c.DataNascita,c.Sesso,cc.CodiceCatastale
                FROM TClienti c INNER JOIN TCodiciCatastali cc ON c.ComuneNascita = cc.Comune WHERE c.ClienteID = @ClienteID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@ClienteID", SqlDbType.Int).Value = clienteID;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                response.Messaggio = "Cliente non trovato";
                                return response;
                            }

                            string cognome = reader["Cognome"].ToString()!;
                            string nome = reader["Nome"].ToString()!;
                            DateTime dataNascita = Convert.ToDateTime(reader["DataNascita"]);
                            string sesso = reader["Sesso"].ToString()!;
                            string codiceCatastale = reader["CodiceCatastale"].ToString()!;

                            string cfParziale = CalcolaParteAnagrafica(
                                cognome, nome, dataNascita, sesso);

                            string cfSenzaControllo = cfParziale + codiceCatastale;

                            string carattereControllo = CalcolaCarattereControllo(cfSenzaControllo);

                            response.CodiceFiscale = cfSenzaControllo + carattereControllo;
                            response.Messaggio = "Codice fiscale calcolato correttamente";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore: " + ex.Message;
            }

            return response;
        }

        //Metodi privati di supporto
        private string CalcolaParteAnagrafica(
    string cognome, string nome, DateTime dataNascita, string sesso)
        {
            string cognomeCF = EstraiConsonantiCognome(cognome);
            string nomeCF = EstraiConsonantiNome(nome);

            int anno = dataNascita.Year % 100;
            string mese = "ABCDEHLMPRST"[dataNascita.Month - 1].ToString();

            int giorno = dataNascita.Day;
            if (sesso.ToUpper() == "F")
                giorno += 40;

            return $"{cognomeCF}{nomeCF}{anno:00}{mese}{giorno:00}";
        }
        private string EstraiConsonantiNome(string nome)
        {
            string consonanti = new string(
                nome.ToUpper().Where(c => "BCDFGHJKLMNPQRSTVWXYZ".Contains(c)).ToArray());

            string vocali = new string(
                nome.ToUpper().Where(c => "AEIOU".Contains(c)).ToArray());

            if (consonanti.Length >= 4)
            {
                return $"{consonanti[0]}{consonanti[2]}{consonanti[3]}";
            }

            string risultato = consonanti + vocali + "XXX";
            return risultato.Substring(0, 3);
        }
        private string EstraiConsonantiCognome(string cognome)
        {
            string consonanti = new string(
                cognome.ToUpper().Where(c => "BCDFGHJKLMNPQRSTVWXYZ".Contains(c)).ToArray());

            string vocali = new string(
                cognome.ToUpper().Where(c => "AEIOU".Contains(c)).ToArray());

            string risultato = consonanti + vocali + "XXX";
            return risultato.Substring(0, 3);
        }

        private string CalcolaCarattereControllo(string cf)
        {
            Dictionary<char, int> pari = new()
            {
                ['0'] = 0,
                ['1'] = 1,
                ['2'] = 2,
                ['3'] = 3,
                ['4'] = 4,
                ['5'] = 5,
                ['6'] = 6,
                ['7'] = 7,
                ['8'] = 8,
                ['9'] = 9,
                ['A'] = 0,
                ['B'] = 1,
                ['C'] = 2,
                ['D'] = 3,
                ['E'] = 4,
                ['F'] = 5,
                ['G'] = 6,
                ['H'] = 7,
                ['I'] = 8,
                ['J'] = 9,
                ['K'] = 10,
                ['L'] = 11,
                ['M'] = 12,
                ['N'] = 13,
                ['O'] = 14,
                ['P'] = 15,
                ['Q'] = 16,
                ['R'] = 17,
                ['S'] = 18,
                ['T'] = 19,
                ['U'] = 20,
                ['V'] = 21,
                ['W'] = 22,
                ['X'] = 23,
                ['Y'] = 24,
                ['Z'] = 25
            };

            Dictionary<char, int> dispari = new()
            {
                ['0'] = 1,
                ['1'] = 0,
                ['2'] = 5,
                ['3'] = 7,
                ['4'] = 9,
                ['5'] = 13,
                ['6'] = 15,
                ['7'] = 17,
                ['8'] = 19,
                ['9'] = 21,
                ['A'] = 1,
                ['B'] = 0,
                ['C'] = 5,
                ['D'] = 7,
                ['E'] = 9,
                ['F'] = 13,
                ['G'] = 15,
                ['H'] = 17,
                ['I'] = 19,
                ['J'] = 21,
                ['K'] = 2,
                ['L'] = 4,
                ['M'] = 18,
                ['N'] = 20,
                ['O'] = 11,
                ['P'] = 3,
                ['Q'] = 6,
                ['R'] = 8,
                ['S'] = 12,
                ['T'] = 14,
                ['U'] = 16,
                ['V'] = 10,
                ['W'] = 22,
                ['X'] = 25,
                ['Y'] = 24,
                ['Z'] = 23
            };

            int somma = 0;

            for (int i = 0; i < cf.Length; i++)
            {
                if ((i + 1) % 2 == 0)
                    somma += pari[cf[i]];
                else
                    somma += dispari[cf[i]];
            }

            return ((char)('A' + (somma % 26))).ToString();
        }

    }
}
