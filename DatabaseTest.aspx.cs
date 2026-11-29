using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using CyberArenaWebForms6.Models;

namespace CyberArenaWebForms6
{
    public partial class DatabaseTest : Page
    {
        // Helper properties to access controls in content placeholders
        private Label LblConnectionStatus => (Label)FindControl("lblConnectionStatus");
        private Label LblConnectionDetails => (Label)FindControl("lblConnectionDetails");
        private Label LblLastConnection => (Label)FindControl("lblLastConnection");
        private Label LblDatabaseSize => (Label)FindControl("lblDatabaseSize");
        private Label LblTableCount => (Label)FindControl("lblTableCount");
        private Label LblAppUserRows => (Label)FindControl("lblAppUserRows");
        private Label LblAppUserCheck => (Label)FindControl("lblAppUserCheck");
        private Label LblTeamRows => (Label)FindControl("lblTeamRows");
        private Label LblTeamCheck => (Label)FindControl("lblTeamCheck");
        private Label LblChallengeRows => (Label)FindControl("lblChallengeRows");
        private Label LblChallengeCheck => (Label)FindControl("lblChallengeCheck");
        private Label LblSubmissionRows => (Label)FindControl("lblSubmissionRows");
        private Label LblSubmissionCheck => (Label)FindControl("lblSubmissionCheck");
        private Label LblTeamMemberRows => (Label)FindControl("lblTeamMemberRows");
        private Label LblTeamMemberCheck => (Label)FindControl("lblTeamMemberCheck");
        private Label LblAuditLogRows => (Label)FindControl("lblAuditLogRows");
        private Label LblAuditLogCheck => (Label)FindControl("lblAuditLogCheck");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                btnTestConnection_Click(null, null);
            }
        }

        protected void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                // Get connection string from config
                string connStr = ConfigurationManager.ConnectionStrings["CyberArenaDb"]?.ConnectionString;

                if (string.IsNullOrEmpty(connStr))
                {
                    ShowConnectionError("Connection string 'CyberArenaDb' not found in Web.config");
                    return;
                }

                // Try to open connection
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Connection successful
                    LblConnectionStatus.Text = "✅ Connection Successful";
                    LblConnectionStatus.Style["color"] = "green";
                    LblConnectionStatus.Style["font-weight"] = "bold";

                    LblConnectionDetails.Text = $"Successfully connected to database at {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

                    LblLastConnection.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    // Get database info
                    GetDatabaseInfo(conn);

                    // Load table information
                    LoadTableInfo(conn);

                    conn.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                ShowConnectionError($"SQL Server Error: {sqlEx.Message} (Error Code: {sqlEx.Number})");
            }
            catch (Exception ex)
            {
                ShowConnectionError($"Connection Error: {ex.Message}");
            }
        }

        protected void btnRefreshStatus_Click(object sender, EventArgs e)
        {
            btnTestConnection_Click(null, null);
        }

        private void ShowConnectionError(string errorMessage)
        {
            LblConnectionStatus.Text = "❌ Connection Failed";
            LblConnectionStatus.Style["color"] = "red";
            LblConnectionStatus.Style["font-weight"] = "bold";

            LblConnectionDetails.Text = errorMessage;
            LblConnectionDetails.Style["color"] = "red";

            LblDatabaseSize.Text = "N/A - Connection Failed";
            LblTableCount.Text = "N/A - Connection Failed";
        }

        private void GetDatabaseInfo(SqlConnection conn)
        {
            try
            {
                // Get database size
                string sizeQuery = @"
                    SELECT 
                        CAST(SUM(size) * 8 / 1024.0 AS DECIMAL(10,2)) as SizeMB
                    FROM sys.database_files";

                using (SqlCommand cmd = new SqlCommand(sizeQuery, conn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        LblDatabaseSize.Text = $"{result} MB";
                    }
                    else
                    {
                        LblDatabaseSize.Text = "< 1 MB";
                    }
                }

                // Get table count
                string tableCountQuery = @"
                    SELECT COUNT(*) 
                    FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_TYPE = 'BASE TABLE'";

                using (SqlCommand cmd = new SqlCommand(tableCountQuery, conn))
                {
                    object result = cmd.ExecuteScalar();
                    LblTableCount.Text = result != null ? result.ToString() : "0";
                }
            }
            catch (Exception ex)
            {
                LblDatabaseSize.Text = "Error retrieving info";
                LblTableCount.Text = "Error retrieving info";
            }
        }

        private void LoadTableInfo(SqlConnection conn)
        {
            var tables = new[]
            {
                new { Name = "AppUser", Label = LblAppUserRows, CheckLabel = LblAppUserCheck },
                new { Name = "Team", Label = LblTeamRows, CheckLabel = LblTeamCheck },
                new { Name = "Challenge", Label = LblChallengeRows, CheckLabel = LblChallengeCheck },
                new { Name = "Submission", Label = LblSubmissionRows, CheckLabel = LblSubmissionCheck },
                new { Name = "TeamMember", Label = LblTeamMemberRows, CheckLabel = LblTeamMemberCheck },
                new { Name = "AuditLog", Label = LblAuditLogRows, CheckLabel = LblAuditLogCheck }
            };

            foreach (var table in tables)
            {
                try
                {
                    // Check if table exists
                    string existsQuery = $@"
                        SELECT COUNT(*) 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_NAME = '{table.Name}' AND TABLE_TYPE = 'BASE TABLE'";

                    using (SqlCommand cmd = new SqlCommand(existsQuery, conn))
                    {
                        int exists = (int)cmd.ExecuteScalar();

                        if (exists == 0)
                        {
                            table.Label.Text = "0";
                            table.CheckLabel.Text = "<span style='color: red;'>✗ Missing</span>";
                            table.CheckLabel.EnableViewState = false;
                            continue;
                        }
                    }

                    // Get row count
                    string rowCountQuery = $"SELECT COUNT(*) FROM dbo.{table.Name}";
                    using (SqlCommand cmd = new SqlCommand(rowCountQuery, conn))
                    {
                        int rowCount = (int)cmd.ExecuteScalar();
                        table.Label.Text = rowCount.ToString();

                        if (rowCount > 0)
                        {
                            table.CheckLabel.Text = "<span style='color: green;'>✓ OK</span>";
                        }
                        else
                        {
                            table.CheckLabel.Text = "<span style='color: orange;'>⚠ Empty</span>";
                        }
                        table.CheckLabel.EnableViewState = false;
                    }
                }
                catch (Exception ex)
                {
                    table.Label.Text = "Error";
                    table.CheckLabel.Text = "<span style='color: red;'>✗ Error</span>";
                    table.CheckLabel.EnableViewState = false;
                }
            }
        }
    }
}
