using System;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemas
{
    public partial class MovieDetails : System.Web.UI.Page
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
                // Updated 'Language' to 'MovieLanguage' to match your Oracle schema
                string query = "SELECT MovieID, MovieTitle, Duration, MovieLanguage, Genre, TO_CHAR(ReleaseDate, 'YYYY-MM-DD') AS ReleaseDate FROM Movie ORDER BY MovieID";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    using (OracleDataAdapter sda = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        gvMovies.DataSource = dt;
                        gvMovies.DataBind();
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
                    // Updated 'Language' to 'MovieLanguage'
                    string query = "INSERT INTO Movie (MovieID, MovieTitle, Duration, MovieLanguage, Genre, ReleaseDate) VALUES (:MovieID, :MovieTitle, :Duration, :MovieLanguage, :Genre, :ReleaseDate)";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("MovieID", txtMovieId.Text));
                        cmd.Parameters.Add(new OracleParameter("MovieTitle", txtTitle.Text));
                        cmd.Parameters.Add(new OracleParameter("Duration", txtDuration.Text));
                        cmd.Parameters.Add(new OracleParameter("MovieLanguage", txtLanguage.Text));
                        cmd.Parameters.Add(new OracleParameter("Genre", txtGenre.Text));

                        // Parse HTML5 date string to DateTime
                        DateTime parsedDate;
                        if (DateTime.TryParse(txtReleaseDate.Text, out parsedDate))
                        {
                            cmd.Parameters.Add(new OracleParameter("ReleaseDate", parsedDate));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter("ReleaseDate", DBNull.Value));
                        }

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMessage.Text = "Movie inserted successfully!";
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
                    // Updated 'Language' to 'MovieLanguage'
                    string query = "UPDATE Movie SET MovieTitle = :MovieTitle, Duration = :Duration, MovieLanguage = :MovieLanguage, Genre = :Genre, ReleaseDate = :ReleaseDate WHERE MovieID = :MovieID";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("MovieTitle", txtTitle.Text));
                        cmd.Parameters.Add(new OracleParameter("Duration", txtDuration.Text));
                        cmd.Parameters.Add(new OracleParameter("MovieLanguage", txtLanguage.Text));
                        cmd.Parameters.Add(new OracleParameter("Genre", txtGenre.Text));

                        DateTime parsedDate;
                        if (DateTime.TryParse(txtReleaseDate.Text, out parsedDate))
                        {
                            cmd.Parameters.Add(new OracleParameter("ReleaseDate", parsedDate));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter("ReleaseDate", DBNull.Value));
                        }

                        cmd.Parameters.Add(new OracleParameter("MovieID", txtMovieId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMessage.Text = "Movie updated successfully!";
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

        // ---------- CASCADING DELETE IMPLEMENTED HERE ----------
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();

                // Start a database transaction. If anything fails, it cancels the whole process.
                using (OracleTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // Updated to match YOUR exact table names from your SQL file!
                        string[] dependentTables = {
                            "UMTHST",
                            "USER_MOVIE_THEATRE_HALL_SHOW",
                            "USER_MOVIE_THEATRE_HALL",
                            "USER_MOVIE_THEATRE",
                            "USER_MOVIE"
                        };

                        // 1. Delete from child (associative) tables first to satisfy Foreign Keys
                        foreach (string table in dependentTables)
                        {
                            string delChildQuery = $"DELETE FROM {table} WHERE MovieID = :MovieID";
                            using (OracleCommand cmdChild = new OracleCommand(delChildQuery, con))
                            {
                                cmdChild.Parameters.Add(new OracleParameter("MovieID", txtMovieId.Text));
                                cmdChild.ExecuteNonQuery();
                            }
                        }

                        // 2. Finally, delete the main Movie record
                        string delMainQuery = "DELETE FROM Movie WHERE MovieID = :MovieID";
                        using (OracleCommand cmdMain = new OracleCommand(delMainQuery, con))
                        {
                            cmdMain.Parameters.Add(new OracleParameter("MovieID", txtMovieId.Text));
                            cmdMain.ExecuteNonQuery();
                        }

                        // Commit the transaction to save all changes
                        trans.Commit();

                        lblMessage.Text = "Movie and all associated records deleted successfully (Cascading Delete)!";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                        BindGrid();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        // If any error happens, roll back the changes to prevent half-deleted data
                        trans.Rollback();
                        lblMessage.Text = "Cascade Delete Error: " + ex.Message;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        protected void gvMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvMovies.SelectedRow;
            txtMovieId.Text = row.Cells[1].Text;
            txtTitle.Text = row.Cells[2].Text == "&nbsp;" ? "" : row.Cells[2].Text;
            txtDuration.Text = row.Cells[3].Text == "&nbsp;" ? "" : row.Cells[3].Text;
            txtLanguage.Text = row.Cells[4].Text == "&nbsp;" ? "" : row.Cells[4].Text;
            txtGenre.Text = row.Cells[5].Text == "&nbsp;" ? "" : row.Cells[5].Text;

            // Handle date format for HTML5 input (needs format yyyy-MM-dd)
            string dateStr = row.Cells[6].Text == "&nbsp;" ? "" : row.Cells[6].Text;
            if (!string.IsNullOrEmpty(dateStr))
            {
                DateTime parsedDate;
                if (DateTime.TryParse(dateStr, out parsedDate))
                {
                    txtReleaseDate.Text = parsedDate.ToString("yyyy-MM-dd");
                }
            }

            txtMovieId.Enabled = false; // Prevent ID modification on update/delete
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtMovieId.Text = "";
            txtTitle.Text = "";
            txtDuration.Text = "";
            txtLanguage.Text = "";
            txtGenre.Text = "";
            txtReleaseDate.Text = "";
            txtMovieId.Enabled = true;
            gvMovies.SelectedIndex = -1;
        }
    }
}