using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Script.Serialization;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemav2
{
    public partial class Default : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        // Data strings for the JavaScript Charts
        public string MovieLabels = "[]";
        public string MovieData = "[]";
        public string StatusLabels = "[]";
        public string StatusData = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
                LoadChartData();
            }
        }

        private void LoadStats()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                try
                {
                    con.Open();
                    litTotalUsers.Text = new OracleCommand("SELECT COUNT(*) FROM USERS", con).ExecuteScalar().ToString();
                    litTotalMovies.Text = new OracleCommand("SELECT COUNT(*) FROM MOVIE", con).ExecuteScalar().ToString();
                    litTotalTickets.Text = new OracleCommand("SELECT COUNT(*) FROM TICKET", con).ExecuteScalar().ToString();
                    litTotalHalls.Text = new OracleCommand("SELECT COUNT(*) FROM HALL", con).ExecuteScalar().ToString();
                }
                catch { /* Default values already set to 0 in Literal controls */ }
            }
        }

        private void LoadChartData()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                try
                {
                    con.Open();
                    JavaScriptSerializer js = new JavaScriptSerializer();

                    // 1. Movie Performance Query
                    var movies = new List<string>();
                    var counts = new List<int>();
                    string movieSql = "SELECT m.MovieTitle, COUNT(ut.TicketID) FROM MOVIE m LEFT JOIN UMTHST ut ON m.MovieID = ut.MovieID GROUP BY m.MovieTitle";
                    using (OracleCommand cmd = new OracleCommand(movieSql, con))
                    using (OracleDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            movies.Add(r.GetString(0));
                            counts.Add(Convert.ToInt32(r.GetValue(1)));
                        }
                    }
                    MovieLabels = js.Serialize(movies);
                    MovieData = js.Serialize(counts);

                    // 2. Ticket Status Query
                    var statuses = new List<string>();
                    var statCounts = new List<int>();
                    string statSql = "SELECT TicketStatus, COUNT(*) FROM TICKET GROUP BY TicketStatus";
                    using (OracleCommand cmd = new OracleCommand(statSql, con))
                    using (OracleDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            statuses.Add(r.GetString(0));
                            statCounts.Add(Convert.ToInt32(r.GetValue(1)));
                        }
                    }
                    StatusLabels = js.Serialize(statuses);
                    StatusData = js.Serialize(statCounts);
                }
                catch { /* Charts will render empty if query fails */ }
            }
        }
    }
}