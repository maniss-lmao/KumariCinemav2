using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemas
{
    public partial class OccupancyReport : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        private void LoadMovies()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                string query = "SELECT MovieID, MovieTitle FROM MOVIE ORDER BY MovieTitle";
                OracleDataAdapter sda = new OracleDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                ddlMovies.DataSource = dt;
                ddlMovies.DataTextField = "MovieTitle";
                ddlMovies.DataValueField = "MovieID";
                ddlMovies.DataBind();
                ddlMovies.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Movie --", "0"));
            }
        }

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                // We wrap the whole logic in a subquery to use ROWNUM <= 3
                // This is the easiest way to get the "Top 3" in Oracle
                string query = @"
                    SELECT * FROM (
                        SELECT 
                            th.TheatreName, 
                            h.HallName, 
                            h.HallCapacity,
                            COUNT(t.TicketID) as PaidTickets,
                            ROUND((COUNT(t.TicketID) / h.HallCapacity) * 100, 2) as OccupancyPercent
                        FROM UMTHST ut
                        JOIN TICKET t ON ut.TicketID = t.TicketID
                        JOIN THEATRE th ON ut.TheatreID = th.TheatreID
                        JOIN HALL h ON ut.HallID = h.HallID
                        WHERE ut.MovieID = :movieID 
                        AND t.PaymentStatus = 'Paid'
                        GROUP BY th.TheatreName, h.HallName, h.HallCapacity
                        ORDER BY OccupancyPercent DESC
                    ) WHERE ROWNUM <= 3";

                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(new OracleParameter("movieID", ddlMovies.SelectedValue));

                OracleDataAdapter sda = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                gvOccupancy.DataSource = dt;
                gvOccupancy.DataBind();
            }
        }
    }
}