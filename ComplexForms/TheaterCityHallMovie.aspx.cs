using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemas
{
    public partial class TheaterCityHallMovie : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheatres();
            }
        }

        private void LoadTheatres()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                string query = "SELECT TheatreID, TheatreName FROM THEATRE ORDER BY TheatreName";
                OracleDataAdapter sda = new OracleDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                ddlTheatre.DataSource = dt;
                ddlTheatre.DataTextField = "TheatreName";
                ddlTheatre.DataValueField = "TheatreID";
                ddlTheatre.DataBind();
                ddlTheatre.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Theatre --", "0"));
            }
        }

        // happens when theatre changes to update hall list
        protected void ddlTheatre_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                // Note: According to your SQL, halls aren't directly linked to theatre 
                // but for this form we display them together.
                string query = "SELECT HallID, HallName FROM HALL ORDER BY HallName";
                OracleDataAdapter sda = new OracleDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                ddlHall.DataSource = dt;
                ddlHall.DataTextField = "HallName";
                ddlHall.DataValueField = "HallID";
                ddlHall.DataBind();
                ddlHall.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Hall --", "0"));
            }
        }

        protected void btnShowMovies_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                // Joins the bridge table with Movie and Shows to get the details
                string query = @"
                    SELECT 
                        m.MovieTitle, 
                        m.MovieLanguage, 
                        m.Genre, 
                        TO_CHAR(s.ShowDate, 'YYYY-MM-DD') AS ShowDate, 
                        s.ShowTime 
                    FROM USER_MOVIE_THEATRE_HALL_SHOW bridge
                    JOIN MOVIE m ON bridge.MovieID = m.MovieID
                    JOIN SHOWS s ON bridge.ShowID = s.ShowID
                    WHERE bridge.TheatreID = :tID AND bridge.HallID = :hID";

                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(new OracleParameter("tID", ddlTheatre.SelectedValue));
                cmd.Parameters.Add(new OracleParameter("hID", ddlHall.SelectedValue));

                OracleDataAdapter sda = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                gvSchedule.DataSource = dt;
                gvSchedule.DataBind();

                lblInfo.Text = "Showing results for: " + ddlTheatre.SelectedItem.Text + " - " + ddlHall.SelectedItem.Text;
            }
        }
    }
}