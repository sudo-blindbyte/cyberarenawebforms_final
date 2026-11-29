using System;
using CyberArenaWebForms6.Models;

namespace CyberArenaWebForms6
{
    public partial class Register : PublicPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            string error = CheckAvailability(username, email);
            if (error != null)
            {
                ShowMessage(error, "error");
                return;
            }

            // Self-registration can only ever create a Player account.
            AppUser user = UserStore.Create(username, fullName, email, password, "Player");
            AuditLog.Write(user.Username, "Registered account", "New player account", Context);

            Response.Redirect("~/Login.aspx?registered=1", true);
        }

        // Format rules live in the validator controls on Register.aspx.
        // Only the database uniqueness lookups stay here (no validator control can query the DB).
        private static string CheckAvailability(string username, string email)
        {
            if (UserStore.IsUsernameTaken(username))
                return "That username is already taken.";
            if (UserStore.IsEmailTaken(email))
                return "That email is already registered.";
            return null;
        }

        private void ShowMessage(string text, string kind)
        {
            lblMessage.Text = Server.HtmlEncode(text);
            lblMessage.CssClass = "message " + kind;
        }
    }
}
