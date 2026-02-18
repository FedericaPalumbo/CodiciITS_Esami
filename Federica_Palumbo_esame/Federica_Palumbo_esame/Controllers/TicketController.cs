using Azure;
using Federica_Palumbo_esame.Classi;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System.Data;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Federica_Palumbo_esame.Controllers
{
    [Route("tickets")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        [Route("listaTicketCliente")]
        [HttpGet]
        public ResponseListaTicketCliente GetListaTicketCliente(int clienteID)
        {
            ResponseListaTicketCliente response = new ResponseListaTicketCliente();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    string sql = @"
                SELECT 
                    t.TicketID,
                    t.ClienteID,
                    t.Oggetto,
                    t.DataApertura,
                    t.DataChiusura,
                    t.Stato,
                    c.Cognome,
                    c.Nome
                FROM TTicket t
                INNER JOIN TClienti c ON t.ClienteID = c.ClienteID
                WHERE t.ClienteID = @ClienteID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@ClienteID", SqlDbType.Int).Value = clienteID;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Ticket ticket = new Ticket
                                {
                                    TicketID = Convert.ToInt32(reader["TicketID"]),
                                    ClienteID = Convert.ToInt32(reader["ClienteID"]),
                                    Oggetto = Convert.ToString(reader["Oggetto"]),
                                    DataApertura = Convert.ToDateTime(reader["DataApertura"]),
                                    DataChiusura = reader["DataChiusura"] == DBNull.Value
                                        ? DateTime.MinValue
                                        : Convert.ToDateTime(reader["DataChiusura"]),
                                    Stato = Convert.ToString(reader["Stato"]),
                                    Cognome = Convert.ToString(reader["Cognome"]),
                                    Nome = Convert.ToString(reader["Nome"])
                                };

                                response.ListaTicket.Add(ticket);
                            }
                        }
                    }
                }

                response.Messaggio = response.ListaTicket.Count > 0
                    ? "Ticket trovati"
                    : "Nessun ticket trovato per il cliente indicato";
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante il recupero dei ticket: " + ex.Message;
            }

            return response;
        }
        //2. Get: restituisce un solo Ticket tramite invio TicketID (non occorre classe request).
        //Nel risultato deve visualizzarsi anche ClienteID,Cognome e Nome del cliente
        [Route("dettaglioTicket")]
        [HttpGet]
        public ResponseTicket GetTicket(int ticketID)
        {
            ResponseTicket response = new ResponseTicket();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    string sql = @"SELECT t.TicketID, t.ClienteID,t.Oggetto,t.DataApertura,t.DataChiusura,t.Stato,c.Cognome,c.Nome
                FROM TTicket t INNER JOIN TClienti c ON t.ClienteID = c.ClienteID WHERE t.TicketID = @TicketID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TicketID", SqlDbType.Int).Value = ticketID;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                response.Ticket = new Ticket
                                {
                                    TicketID = Convert.ToInt32(reader["TicketID"]),
                                    ClienteID = Convert.ToInt32(reader["ClienteID"]),
                                    Oggetto = Convert.ToString(reader["Oggetto"]),
                                    DataApertura = Convert.ToDateTime(reader["DataApertura"]),
                                    DataChiusura = reader["DataChiusura"] == DBNull.Value
                                        ? DateTime.MinValue
                                        : Convert.ToDateTime(reader["DataChiusura"]),
                                    Stato = Convert.ToString(reader["Stato"]),
                                    Cognome = Convert.ToString(reader["Cognome"]),
                                    Nome = Convert.ToString(reader["Nome"])
                                };

                                response.Messaggio = "Ticket trovato";
                            }
                            else
                            {
                                response.Messaggio = "Ticket non trovato";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante il recupero del ticket: " + ex.Message;
            }

            return response;
        }
        //3. Post: Inserimento di un nuovo Ticket inviato tramite post: se il ClienteID non esiste in TClienti deve comunicarlo nel messaggio
        [Route("inserisciTicket")]
        [HttpPost]
        public ResponseInserisciTicket PostInserisciTicket([FromBody] RequestInserisciTicket request)
        {
            ResponseInserisciTicket response = new ResponseInserisciTicket();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    // 1️⃣ Controllo esistenza Cliente
                    string sqlCheckCliente = "SELECT COUNT(*) FROM TClienti WHERE ClienteID = @ClienteID";
                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheckCliente, conn))
                    {
                        cmdCheck.Parameters.Add("@ClienteID", SqlDbType.Int).Value = request.ClienteID;

                        int clienteEsiste = (int)cmdCheck.ExecuteScalar();

                        if (clienteEsiste == 0)
                        {
                            response.Messaggio = "ClienteID non esistente";
                            response.NumeroTicketInseriti = 0;
                            return response;
                        }
                    }

                    // 2️⃣ Inserimento Ticket
                    string sqlInsert = @"
                INSERT INTO TTicket (ClienteID, Oggetto, DataApertura, Stato)
                VALUES (@ClienteID, @Oggetto, @DataApertura, @Stato)";

                    using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn))
                    {
                        cmdInsert.Parameters.Add("@ClienteID", SqlDbType.Int).Value = request.ClienteID;
                        cmdInsert.Parameters.Add("@Oggetto", SqlDbType.NVarChar).Value = request.Oggetto ?? "";
                        cmdInsert.Parameters.Add("@DataApertura", SqlDbType.DateTime).Value = request.DataApertura;
                        cmdInsert.Parameters.Add("@Stato", SqlDbType.NVarChar).Value = request.Stato ?? "Aperto";

                        int inseriti = cmdInsert.ExecuteNonQuery();

                        response.NumeroTicketInseriti = inseriti;
                        response.Messaggio = "Ticket inserito correttamente";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante l'inserimento del ticket: " + ex.Message;
                response.NumeroTicketInseriti = 0;
            }

            return response;
        }
        //4. Put: riceve un TicketID e tutti i dati del Ticket e aggiorna i dati. Se il TicketID non esiste lo comunica tramite messaggio nel response.Se il
        //nuovo stato del Ticket è “Chiuso” deve in automatico aggiornare la DataChiusura del Ticket alla data del sistema.
        [Route("aggiornaTicket")]
        [HttpPut]
        public ResponseAggiornaTicket PutAggiornaTicket([FromBody] RequestAggiornaTicket request)
        {
            ResponseAggiornaTicket response = new ResponseAggiornaTicket();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    // Controllo esistenza Ticket
                    string sqlCheck = "SELECT COUNT(*) FROM TTicket WHERE TicketID = @TicketID";
                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                    {
                        cmdCheck.Parameters.Add("@TicketID", SqlDbType.Int).Value = request.TicketID;

                        int esiste = (int)cmdCheck.ExecuteScalar();

                        if (esiste == 0)
                        {
                            response.Messaggio = "TicketID non esistente";
                            response.NumeroTicketAggiornati = 0;
                            return response;
                        }
                    }

                    // Costruzione query con logica Stato
                    bool statoChiuso = request.Stato != null &&
                                       request.Stato.Equals("Chiuso", StringComparison.OrdinalIgnoreCase);

                    string sqlUpdate = statoChiuso
                        ? @"
                    UPDATE TTicket
                    SET
                        ClienteID = @ClienteID,
                        Oggetto = @Oggetto,
                        DataApertura = @DataApertura,
                        Stato = @Stato,
                        DataChiusura = GETDATE()
                    WHERE TicketID = @TicketID"
                        : @"
                    UPDATE TTicket
                    SET
                        ClienteID = @ClienteID,
                        Oggetto = @Oggetto,
                        DataApertura = @DataApertura,
                        Stato = @Stato
                    WHERE TicketID = @TicketID";

                    // Aggiornamento
                    using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn))
                    {
                        cmdUpdate.Parameters.Add("@TicketID", SqlDbType.Int).Value = request.TicketID;
                        cmdUpdate.Parameters.Add("@ClienteID", SqlDbType.Int).Value = request.ClienteID;
                        cmdUpdate.Parameters.Add("@Oggetto", SqlDbType.NVarChar).Value = request.Oggetto ?? "";
                        cmdUpdate.Parameters.Add("@DataApertura", SqlDbType.DateTime).Value = request.DataApertura;
                        cmdUpdate.Parameters.Add("@Stato", SqlDbType.NVarChar).Value = request.Stato ?? "";

                        int aggiornati = cmdUpdate.ExecuteNonQuery();

                        response.NumeroTicketAggiornati = aggiornati;
                        response.Messaggio = "Ticket aggiornato correttamente";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante l'aggiornamento del ticket: " + ex.Message;
                response.NumeroTicketAggiornati = 0;
            }

            return response;
        }
        //5. Delete: riceve un TicketID e lo elimina. Se il TicketID non esiste lo comunica tramite messaggio nel response
        [Route("eliminaTicket")]
        [HttpDelete]
        public ResponseEliminaTicket DeleteEliminaTicket([FromBody] RequestEliminaTicket request)
        {
            ResponseEliminaTicket response = new ResponseEliminaTicket();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    //Controllo esistenza Ticket
                    string sqlCheck = "SELECT COUNT(*) FROM TTicket WHERE TicketID = @TicketID";
                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                    {
                        cmdCheck.Parameters.Add("@TicketID", SqlDbType.Int).Value = request.TicketID;

                        int esiste = (int)cmdCheck.ExecuteScalar();

                        if (esiste == 0)
                        {
                            response.Messaggio = "TicketID non esistente";
                            response.NumeroTicketEliminati = 0;
                            return response;
                        }
                    }

                    //Eliminazione Ticket
                    string sqlDelete = "DELETE FROM TTicket WHERE TicketID = @TicketID";
                    using (SqlCommand cmdDelete = new SqlCommand(sqlDelete, conn))
                    {
                        cmdDelete.Parameters.Add("@TicketID", SqlDbType.Int).Value = request.TicketID;

                        int eliminati = cmdDelete.ExecuteNonQuery();

                        response.NumeroTicketEliminati = eliminati;
                        response.Messaggio = "Ticket eliminato correttamente";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante l'eliminazione del ticket: " + ex.Message;
                response.NumeroTicketEliminati = 0;
            }

            return response;
        }
        //6. Get: riceve DataMin e DataMax e uno StatoInput e restituisce i Ticket con con Stato= StatoInput e DataApertura compresa fra DataMin e
        //DataMax(non occorre classe request). Nel risultato deve visualizzarsi anche ClienteID, Cognome e Nome del cliente
        [Route("ricercaPerStatoEData")]
        [HttpGet]
        public ResponseListaTicket GetTicketPerStatoEData(
DateTime dataMin,
DateTime dataMax,
string statoInput)
        {
            ResponseListaTicket response = new ResponseListaTicket();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    string sql = @"
                SELECT
                    t.TicketID,
                    t.ClienteID,
                    c.Cognome,
                    c.Nome,
                    t.Oggetto,
                    t.DataApertura,
                    t.DataChiusura,
                    t.Stato
                FROM TTicket t
                INNER JOIN TClienti c ON t.ClienteID = c.ClienteID
                WHERE t.Stato = @Stato
                  AND t.DataApertura BETWEEN @DataMin AND @DataMax";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Stato", SqlDbType.NVarChar).Value = statoInput;
                        cmd.Parameters.Add("@DataMin", SqlDbType.DateTime).Value = dataMin;
                        cmd.Parameters.Add("@DataMax", SqlDbType.DateTime).Value = dataMax;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Ticket ticket = new Ticket
                                {
                                    TicketID = Convert.ToInt32(reader["TicketID"]),
                                    ClienteID = Convert.ToInt32(reader["ClienteID"]),
                                    Cognome = reader["Cognome"].ToString(),
                                    Nome = reader["Nome"].ToString(),
                                    Oggetto = reader["Oggetto"].ToString(),
                                    DataApertura = Convert.ToDateTime(reader["DataApertura"]),
                                    DataChiusura = reader["DataChiusura"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["DataChiusura"])
                                        : null,
                                    Stato = reader["Stato"].ToString()
                                };

                                response.ListaTicket.Add(ticket);
                            }
                        }
                    }
                }

                response.Messaggio = response.ListaTicket.Count > 0
                    ? "Ticket trovati correttamente"
                    : "Nessun ticket trovato";
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante la ricerca ticket: " + ex.Message;
            }

            return response;
        }


        //7. Chiamata da fare con metodo a scelta: riceve DataMin e DataMax e restituisce il conteggio del numero di Ticket Aperti, In lavorazione,
        //Sospesi, Chiusi fra due DataMin e DataMax(4 numeri interi in output)
        [Route("conteggioTicketPerPeriodo")]
        [HttpPost]
        public ResponseConteggioTicket PostConteggioTicketPerPeriodo(
    [FromBody] RequestConteggioTicket request)
        {
            ResponseConteggioTicket response = new ResponseConteggioTicket();

            try
            {
                string stringaConnessione =
                    "Server=localhost\\SQLEXPRESS;Database=dbTicket;Trusted_Connection=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(stringaConnessione))
                {
                    conn.Open();

                    string sql = @"
                SELECT
                    SUM(CASE WHEN Stato = 'Aperto' THEN 1 ELSE 0 END) AS TicketAperti,
                    SUM(CASE WHEN Stato = 'In lavorazione' THEN 1 ELSE 0 END) AS TicketInLavorazione,
                    SUM(CASE WHEN Stato = 'Sospeso' THEN 1 ELSE 0 END) AS TicketSospesi,
                    SUM(CASE WHEN Stato = 'Chiuso' THEN 1 ELSE 0 END) AS TicketChiusi
                FROM TTicket
                WHERE DataApertura BETWEEN @DataMin AND @DataMax";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@DataMin", SqlDbType.DateTime).Value = request.DataMin;
                        cmd.Parameters.Add("@DataMax", SqlDbType.DateTime).Value = request.DataMax;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                response.TicketAperti = reader["TicketAperti"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TicketAperti"])
                                    : 0;

                                response.TicketInLavorazione = reader["TicketInLavorazione"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TicketInLavorazione"])
                                    : 0;

                                response.TicketSospesi = reader["TicketSospesi"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TicketSospesi"])
                                    : 0;

                                response.TicketChiusi = reader["TicketChiusi"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TicketChiusi"])
                                    : 0;
                            }
                        }
                    }
                }

                response.Messaggio = "Conteggio ticket eseguito correttamente";
            }
            catch (Exception ex)
            {
                response.Messaggio = "Errore durante il conteggio dei ticket: " + ex.Message;
            }

            return response;
        }
    }
}
