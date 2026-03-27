using System;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemas
{
    public partial class TheaterCityHallDetails : System.Web.UI.Page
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
                // full outer join on a row number to show two unlinked tables side-by-side cleanly
                string query = @"
                    SELECT 
                        t.TheatreID, t.TheatreName, t.TheatreLocation, t.TheatreNumber,
                        h.HallID, h.HallName, h.HallType, h.HallNumber, h.HallCapacity
                    FROM 
                        (SELECT TheatreID, TheatreName, TheatreLocation, TheatreNumber, ROW_NUMBER() OVER (ORDER BY TheatreID) as rn FROM THEATRE) t
                    FULL OUTER JOIN 
                        (SELECT HallID, HallName, HallType, HallNumber, HallCapacity, ROW_NUMBER() OVER (ORDER BY HallID) as rn FROM HALL) h
                    ON t.rn = h.rn";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        gvTheaterHall.DataSource = dt;
                        gvTheaterHall.DataBind();
                    }
                }
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                using (OracleTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // insert theatre if data is provided
                        if (!string.IsNullOrEmpty(txtTheatreId.Text))
                        {
                            string tQuery = "INSERT INTO THEATRE (TheatreID, TheatreName, TheatreLocation, TheatreNumber) VALUES (:id, :name, :loc, :num)";
                            using (OracleCommand cmd = new OracleCommand(tQuery, con))
                            {
                                cmd.Parameters.Add(new OracleParameter("id", txtTheatreId.Text));
                                cmd.Parameters.Add(new OracleParameter("name", txtTheatreName.Text));
                                cmd.Parameters.Add(new OracleParameter("loc", txtTheatreLocation.Text));
                                cmd.Parameters.Add(new OracleParameter("num", string.IsNullOrEmpty(txtTheatreNumber.Text) ? (object)DBNull.Value : txtTheatreNumber.Text));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // insert hall if data is provided
                        if (!string.IsNullOrEmpty(txtHallId.Text))
                        {
                            string hQuery = "INSERT INTO HALL (HallID, HallName, HallType, HallNumber, HallCapacity) VALUES (:id, :name, :type, :num, :cap)";
                            using (OracleCommand cmd = new OracleCommand(hQuery, con))
                            {
                                cmd.Parameters.Add(new OracleParameter("id", txtHallId.Text));
                                cmd.Parameters.Add(new OracleParameter("name", txtHallName.Text));
                                cmd.Parameters.Add(new OracleParameter("type", txtHallType.Text));
                                cmd.Parameters.Add(new OracleParameter("num", string.IsNullOrEmpty(txtHallNumber.Text) ? (object)DBNull.Value : txtHallNumber.Text));
                                cmd.Parameters.Add(new OracleParameter("cap", string.IsNullOrEmpty(txtHallCapacity.Text) ? (object)DBNull.Value : txtHallCapacity.Text));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        lblMessage.Text = "Records saved.";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        BindGrid();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        lblMessage.Text = "Error: " + ex.Message;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                using (OracleTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(txtTheatreId.Text))
                        {
                            string tQuery = "UPDATE THEATRE SET TheatreName = :name, TheatreLocation = :loc, TheatreNumber = :num WHERE TheatreID = :id";
                            using (OracleCommand cmd = new OracleCommand(tQuery, con))
                            {
                                cmd.Parameters.Add(new OracleParameter("name", txtTheatreName.Text));
                                cmd.Parameters.Add(new OracleParameter("loc", txtTheatreLocation.Text));
                                cmd.Parameters.Add(new OracleParameter("num", string.IsNullOrEmpty(txtTheatreNumber.Text) ? (object)DBNull.Value : txtTheatreNumber.Text));
                                cmd.Parameters.Add(new OracleParameter("id", txtTheatreId.Text));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (!string.IsNullOrEmpty(txtHallId.Text))
                        {
                            string hQuery = "UPDATE HALL SET HallName = :name, HallType = :type, HallNumber = :num, HallCapacity = :cap WHERE HallID = :id";
                            using (OracleCommand cmd = new OracleCommand(hQuery, con))
                            {
                                cmd.Parameters.Add(new OracleParameter("name", txtHallName.Text));
                                cmd.Parameters.Add(new OracleParameter("type", txtHallType.Text));
                                cmd.Parameters.Add(new OracleParameter("num", string.IsNullOrEmpty(txtHallNumber.Text) ? (object)DBNull.Value : txtHallNumber.Text));
                                cmd.Parameters.Add(new OracleParameter("cap", string.IsNullOrEmpty(txtHallCapacity.Text) ? (object)DBNull.Value : txtHallCapacity.Text));
                                cmd.Parameters.Add(new OracleParameter("id", txtHallId.Text));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        lblMessage.Text = "Records updated.";
                        lblMessage.ForeColor = System.Drawing.Color.Blue;
                        BindGrid();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        lblMessage.Text = "Error: " + ex.Message;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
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
                        // cascade delete theatre and its links
                        if (!string.IsNullOrEmpty(txtTheatreId.Text))
                        {
                            string[] tTables = { "UMTHST", "USER_MOVIE_THEATRE_HALL_SHOW", "USER_MOVIE_THEATRE_HALL", "USER_MOVIE_THEATRE" };
                            foreach (string table in tTables)
                            {
                                using (OracleCommand cmd = new OracleCommand($"DELETE FROM {table} WHERE TheatreID = :id", con))
                                {
                                    cmd.Parameters.Add(new OracleParameter("id", txtTheatreId.Text));
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            using (OracleCommand cmd = new OracleCommand("DELETE FROM THEATRE WHERE TheatreID = :id", con))
                            {
                                cmd.Parameters.Add(new OracleParameter("id", txtTheatreId.Text));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // cascade delete hall and its links
                        if (!string.IsNullOrEmpty(txtHallId.Text))
                        {
                            string[] hTables = { "UMTHST", "USER_MOVIE_THEATRE_HALL_SHOW", "USER_MOVIE_THEATRE_HALL" };
                            foreach (string table in hTables)
                            {
                                using (OracleCommand cmd = new OracleCommand($"DELETE FROM {table} WHERE HallID = :id", con))
                                {
                                    cmd.Parameters.Add(new OracleParameter("id", txtHallId.Text));
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            using (OracleCommand cmd = new OracleCommand("DELETE FROM HALL WHERE HallID = :id", con))
                            {
                                cmd.Parameters.Add(new OracleParameter("id", txtHallId.Text));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        lblMessage.Text = "Records and dependencies deleted.";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                        BindGrid();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        lblMessage.Text = "Error: " + ex.Message;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        protected void gvTheaterHall_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvTheaterHall.SelectedRow;

            // grab theatre data (cells 1 to 4)
            txtTheatreId.Text = row.Cells[1].Text == "&nbsp;" ? "" : row.Cells[1].Text;
            txtTheatreName.Text = row.Cells[2].Text == "&nbsp;" ? "" : row.Cells[2].Text;
            txtTheatreLocation.Text = row.Cells[3].Text == "&nbsp;" ? "" : row.Cells[3].Text;
            txtTheatreNumber.Text = row.Cells[4].Text == "&nbsp;" ? "" : row.Cells[4].Text;

            // grab hall data (cells 5 to 9)
            txtHallId.Text = row.Cells[5].Text == "&nbsp;" ? "" : row.Cells[5].Text;
            txtHallName.Text = row.Cells[6].Text == "&nbsp;" ? "" : row.Cells[6].Text;
            txtHallType.Text = row.Cells[7].Text == "&nbsp;" ? "" : row.Cells[7].Text;
            txtHallNumber.Text = row.Cells[8].Text == "&nbsp;" ? "" : row.Cells[8].Text;
            txtHallCapacity.Text = row.Cells[9].Text == "&nbsp;" ? "" : row.Cells[9].Text;

            txtTheatreId.Enabled = false;
            txtHallId.Enabled = false;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtTheatreId.Text = "";
            txtTheatreName.Text = "";
            txtTheatreLocation.Text = "";
            txtTheatreNumber.Text = "";

            txtHallId.Text = "";
            txtHallName.Text = "";
            txtHallType.Text = "";
            txtHallNumber.Text = "";
            txtHallCapacity.Text = "";

            txtTheatreId.Enabled = true;
            txtHallId.Enabled = true;
            gvTheaterHall.SelectedIndex = -1;
        }
    }
}