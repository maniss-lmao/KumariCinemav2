using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemas
{
    public partial class UserTicketReport : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Load the dropdown list with users when the page first loads
                LoadUserDropdown();
            }
        }

        private void LoadUserDropdown()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                // We combine the ID and Name so the admin can clearly see who they are selecting
                string query = "SELECT UserID, UserID || ' - ' || UserName AS DisplayName FROM USERS ORDER BY UserID";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        ddlUsers.DataSource = dt;
                        ddlUsers.DataTextField = "DisplayName"; // What the user sees
                        ddlUsers.DataValueField = "UserID";     // The actual foreign key value
                        ddlUsers.DataBind();
                    }
                }
            }
        }

        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlUsers.SelectedValue))
            {
                lblMessage.Text = "Please select a user first.";
                return;
            }

            lblMessage.Text = ""; // Clear old errors

            using (OracleConnection con = new OracleConnection(connStr))
            {
                // This is the complex query from your report, adjusted to use the UMTHST bridging table.
                // It joins 7 tables together and filters for tickets booked in the last 6 months.
                string query = @"
                    SELECT 
                        u.USERID, 
                        u.USERNAME, 
                        u.PHONENUMBER, 
                        t.TICKETID, 
                        t.TICKETPRICE, 
                        t.TICKETSTATUS, 
                        TO_CHAR(t.BOOKINGTIME, 'YYYY-MM-DD HH24:MI') AS BOOKINGTIME, 
                        t.PAYMENTSTATUS, 
                        m.MovieTitle AS MOVIE,
                        th.TheatreName AS THEATRE,
                        h.HallName AS HALL,
                        TO_CHAR(s.ShowDate, 'YYYY-MM-DD') AS SHOWDATE, 
                        s.ShowTime AS SHOWTIME
                    FROM USERS u
                    JOIN UMTHST ut ON u.USERID = ut.USERID
                    JOIN TICKET t ON t.TICKETID = ut.TICKETID
                    JOIN SHOWS s ON ut.SHOWID = s.SHOWID
                    JOIN MOVIE m ON ut.MOVIEID = m.MOVIEID
                    JOIN THEATRE th ON ut.THEATREID = th.THEATREID
                    JOIN HALL h ON ut.HALLID = h.HALLID
                    WHERE u.USERID = :UserID
                    AND t.BOOKINGTIME >= ADD_MONTHS(SYSDATE, -6)
                    ORDER BY t.BOOKINGTIME DESC";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    // Pass the selected UserID from the dropdown as a parameter
                    cmd.Parameters.Add(new OracleParameter("UserID", ddlUsers.SelectedValue));

                    using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        // Bind the complex joined data directly to the grid
                        gvUserTickets.DataSource = dt;
                        gvUserTickets.DataBind();
                    }
                }
            }
        }
    }
}