using System;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemas
{
    public partial class UserDetails : System.Web.UI.Page
    {
        // get connection from web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        // fetch users to grid
        private void BindGrid()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                using (OracleCommand cmd = new OracleCommand("SELECT UserID, UserName, Address, PhoneNumber, Email FROM Users ORDER BY UserID", con))
                {
                    using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        gvUsers.DataSource = dt;
                        gvUsers.DataBind();
                    }
                }
            }
        }

        // add new user record
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "INSERT INTO Users (UserID, UserName, Address, PhoneNumber, Email) VALUES (:UserID, :UserName, :Address, :PhoneNumber, :Email)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("UserID", txtUserId.Text));
                        cmd.Parameters.Add(new OracleParameter("UserName", txtUsername.Text));
                        cmd.Parameters.Add(new OracleParameter("Address", txtAddress.Text));
                        cmd.Parameters.Add(new OracleParameter("PhoneNumber", txtPhone.Text));
                        cmd.Parameters.Add(new OracleParameter("Email", txtEmail.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMessage.Text = "User added!";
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

        // update existing user
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    string query = "UPDATE Users SET UserName = :UserName, Address = :Address, PhoneNumber = :PhoneNumber, Email = :Email WHERE UserID = :UserID";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("UserName", txtUsername.Text));
                        cmd.Parameters.Add(new OracleParameter("Address", txtAddress.Text));
                        cmd.Parameters.Add(new OracleParameter("PhoneNumber", txtPhone.Text));
                        cmd.Parameters.Add(new OracleParameter("Email", txtEmail.Text));
                        cmd.Parameters.Add(new OracleParameter("UserID", txtUserId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMessage.Text = "User updated!";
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

        // delete user with cascading cleanup
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                using (OracleTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // table list for cascading delete (order matters for FKs)
                        string[] tables = { "UMTHST", "USER_MOVIE_THEATRE_HALL_SHOW", "USER_MOVIE_THEATRE_HALL", "USER_MOVIE_THEATRE", "USER_MOVIE" };

                        foreach (string table in tables)
                        {
                            using (OracleCommand cmd = new OracleCommand($"DELETE FROM {table} WHERE UserID = :id", con))
                            {
                                cmd.Parameters.Add(new OracleParameter("id", txtUserId.Text));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // finally delete the actual user
                        using (OracleCommand cmdUser = new OracleCommand("DELETE FROM Users WHERE UserID = :id", con))
                        {
                            cmdUser.Parameters.Add(new OracleParameter("id", txtUserId.Text));
                            cmdUser.ExecuteNonQuery();
                        }

                        trans.Commit();
                        lblMessage.Text = "User and related records removed.";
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

        // load row data to textboxes
        protected void gvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvUsers.SelectedRow;
            txtUserId.Text = row.Cells[1].Text;
            txtUsername.Text = row.Cells[2].Text == "&nbsp;" ? "" : row.Cells[2].Text;
            txtAddress.Text = row.Cells[3].Text == "&nbsp;" ? "" : row.Cells[3].Text;
            txtPhone.Text = row.Cells[4].Text == "&nbsp;" ? "" : row.Cells[4].Text;
            txtEmail.Text = row.Cells[5].Text == "&nbsp;" ? "" : row.Cells[5].Text;

            txtUserId.Enabled = false; // lock ID
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtUserId.Text = "";
            txtUsername.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtUserId.Enabled = true;
            gvUsers.SelectedIndex = -1;
        }
    }
}