using System;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemas
{
    public partial class TicketDetails : System.Web.UI.Page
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
                // Format the timestamp precisely as YYYY-MM-DDTHH:MM so the HTML5 datetime-local input understands it
                string query = "SELECT TicketID, TicketPrice, TicketStatus, TO_CHAR(BookingTime, 'YYYY-MM-DD\"T\"HH24:MI') AS BookingTime, PaymentStatus FROM TICKET ORDER BY TicketID";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        gvTickets.DataSource = dt;
                        gvTickets.DataBind();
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
                    string query = "INSERT INTO TICKET (TicketID, TicketPrice, TicketStatus, BookingTime, PaymentStatus) VALUES (:id, :price, :status, :bTime, :pStatus)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", txtTicketId.Text));
                        cmd.Parameters.Add(new OracleParameter("price", txtTicketPrice.Text));
                        cmd.Parameters.Add(new OracleParameter("status", ddlTicketStatus.SelectedValue));

                        // Parse datetime properly
                        DateTime parsedTime;
                        if (DateTime.TryParse(txtBookingTime.Text, out parsedTime))
                        {
                            cmd.Parameters.Add(new OracleParameter("bTime", parsedTime));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter("bTime", DBNull.Value));
                        }

                        cmd.Parameters.Add(new OracleParameter("pStatus", ddlPaymentStatus.SelectedValue));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMessage.Text = "Ticket generated successfully!";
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
                    string query = "UPDATE TICKET SET TicketPrice = :price, TicketStatus = :status, BookingTime = :bTime, PaymentStatus = :pStatus WHERE TicketID = :id";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("price", txtTicketPrice.Text));
                        cmd.Parameters.Add(new OracleParameter("status", ddlTicketStatus.SelectedValue));

                        DateTime parsedTime;
                        if (DateTime.TryParse(txtBookingTime.Text, out parsedTime))
                        {
                            cmd.Parameters.Add(new OracleParameter("bTime", parsedTime));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter("bTime", DBNull.Value));
                        }

                        cmd.Parameters.Add(new OracleParameter("pStatus", ddlPaymentStatus.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter("id", txtTicketId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMessage.Text = "Ticket details updated!";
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
                        // Clean up child table first to prevent referential integrity errors
                        string delChildQuery = "DELETE FROM UMTHST WHERE TicketID = :id";
                        using (OracleCommand cmdChild = new OracleCommand(delChildQuery, con))
                        {
                            cmdChild.Parameters.Add(new OracleParameter("id", txtTicketId.Text));
                            cmdChild.ExecuteNonQuery();
                        }

                        // Finally, delete the actual ticket record
                        string delMainQuery = "DELETE FROM TICKET WHERE TicketID = :id";
                        using (OracleCommand cmdMain = new OracleCommand(delMainQuery, con))
                        {
                            cmdMain.Parameters.Add(new OracleParameter("id", txtTicketId.Text));
                            cmdMain.ExecuteNonQuery();
                        }

                        trans.Commit();

                        lblMessage.Text = "Ticket and its linking records deleted safely.";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                        BindGrid();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        lblMessage.Text = "Failed to delete: " + ex.Message;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        protected void gvTickets_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvTickets.SelectedRow;
            txtTicketId.Text = row.Cells[1].Text;
            txtTicketPrice.Text = row.Cells[2].Text == "&nbsp;" ? "" : row.Cells[2].Text;

            // Set Dropdown for Ticket Status
            string tStatus = row.Cells[3].Text == "&nbsp;" ? "" : row.Cells[3].Text;
            if (ddlTicketStatus.Items.FindByValue(tStatus) != null)
            {
                ddlTicketStatus.SelectedValue = tStatus;
            }

            // Fill datetime picker if available
            string dateStr = row.Cells[4].Text == "&nbsp;" ? "" : row.Cells[4].Text;
            txtBookingTime.Text = dateStr; // Already formatted as YYYY-MM-DDTHH:MM in the SELECT query

            // Set Dropdown for Payment Status
            string pStatus = row.Cells[5].Text == "&nbsp;" ? "" : row.Cells[5].Text;
            if (ddlPaymentStatus.Items.FindByValue(pStatus) != null)
            {
                ddlPaymentStatus.SelectedValue = pStatus;
            }

            txtTicketId.Enabled = false; // Lock the primary key from edits
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtTicketId.Text = "";
            txtTicketPrice.Text = "";
            ddlTicketStatus.SelectedIndex = 0;
            txtBookingTime.Text = "";
            ddlPaymentStatus.SelectedIndex = 0;

            txtTicketId.Enabled = true;
            gvTickets.SelectedIndex = -1;
        }
    }
}