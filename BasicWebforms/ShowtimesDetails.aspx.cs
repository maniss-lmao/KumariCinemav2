using System;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemas
{
    public partial class ShowtimesDetails : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                // Format the date so it plays nice with the HTML5 date picker
                string query = "SELECT ShowID, TO_CHAR(ShowDate, 'YYYY-MM-DD') AS ShowDate, ShowTime FROM SHOWS ORDER BY ShowID";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        gvShows.DataSource = dt;
                        gvShows.DataBind();
                    }
                }
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "INSERT INTO SHOWS (ShowID, ShowDate, ShowTime) VALUES (:ShowID, :ShowDate, :ShowTime)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("ShowID", txtShowId.Text));

                        // Parse date properly
                        DateTime parsedDate;
                        if (DateTime.TryParse(txtShowDate.Text, out parsedDate))
                        {
                            cmd.Parameters.Add(new OracleParameter("ShowDate", parsedDate));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter("ShowDate", DBNull.Value));
                        }

                        cmd.Parameters.Add(new OracleParameter("ShowTime", txtShowTime.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMessage.Text = "Show added successfully!";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        BindGrid();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "UPDATE SHOWS SET ShowDate = :ShowDate, ShowTime = :ShowTime WHERE ShowID = :ShowID";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        DateTime parsedDate;
                        if (DateTime.TryParse(txtShowDate.Text, out parsedDate))
                        {
                            cmd.Parameters.Add(new OracleParameter("ShowDate", parsedDate));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter("ShowDate", DBNull.Value));
                        }

                        cmd.Parameters.Add(new OracleParameter("ShowTime", txtShowTime.Text));
                        cmd.Parameters.Add(new OracleParameter("ShowID", txtShowId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMessage.Text = "Show updated successfully!";
                        lblMessage.ForeColor = System.Drawing.Color.Blue;
                        BindGrid();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();

                using (OracleTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // Clean up child tables to avoid FK constraint errors
                        string[] dependentTables = { "UMTHST", "USER_MOVIE_THEATRE_HALL_SHOW" };

                        foreach (string table in dependentTables)
                        {
                            string delChildQuery = $"DELETE FROM {table} WHERE ShowID = :ShowID";
                            using (OracleCommand cmdChild = new OracleCommand(delChildQuery, con))
                            {
                                cmdChild.Parameters.Add(new OracleParameter("ShowID", txtShowId.Text));
                                cmdChild.ExecuteNonQuery();
                            }
                        }

                        // Now delete the actual show
                        string delMainQuery = "DELETE FROM SHOWS WHERE ShowID = :ShowID";
                        using (OracleCommand cmdMain = new OracleCommand(delMainQuery, con))
                        {
                            cmdMain.Parameters.Add(new OracleParameter("ShowID", txtShowId.Text));
                            cmdMain.ExecuteNonQuery();
                        }

                        trans.Commit();

                        lblMessage.Text = "Show deleted along with linked tickets!";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                        BindGrid();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        lblMessage.Text = "Delete failed: " + ex.Message;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        protected void gvShows_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvShows.SelectedRow;
            txtShowId.Text = row.Cells[1].Text;

            // Fill date if available
            string dateStr = row.Cells[2].Text == "&nbsp;" ? "" : row.Cells[2].Text;
            if (!string.IsNullOrEmpty(dateStr))
            {
                DateTime parsedDate;
                if (DateTime.TryParse(dateStr, out parsedDate))
                {
                    txtShowDate.Text = parsedDate.ToString("yyyy-MM-dd");
                }
            }

            txtShowTime.Text = row.Cells[3].Text == "&nbsp;" ? "" : row.Cells[3].Text;

            txtShowId.Enabled = false; // Lock the primary key
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtShowId.Text = "";
            txtShowDate.Text = "";
            txtShowTime.Text = "";
            txtShowId.Enabled = true;
            gvShows.SelectedIndex = -1;
        }
    }
}