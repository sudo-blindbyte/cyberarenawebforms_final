using System;
using CyberArenaWebForms6.Models;

namespace CyberArenaWebForms6
{
    public partial class Profile : UserPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            txtFullName.Text = CurrentUser.FullName;
            txtUsername.Text = CurrentUser.Username;
            txtEmail.Text = CurrentUser.Email;
            txtInstitution.Text = "CyberArena Community";
            txtBio.Text = "Cybersecurity enthusiast interested in CTFs, OSINT and digital forensics.";

            lblDisplayName.Text = Server.HtmlEncode(CurrentUser.FullName);
            lblUsername.Text = Server.HtmlEncode(CurrentUser.Username);
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();

            AppUser other = UserStore.FindByIdentifier(username);
            if (other != null && other.Id != CurrentUser.Id)
            {
                lblProfileMessage.Text = "That username is already taken.";
                return;
            }
            other = UserStore.FindByIdentifier(email);
            if (other != null && other.Id != CurrentUser.Id)
            {
                lblProfileMessage.Text = "That email is already registered.";
                return;
            }

            UserStore.UpdateProfile(CurrentUser.Id, fullName, username, email);
            AuditLog.Write(username, "Updated profile", "Profile details changed", Context);

            lblDisplayName.Text = Server.HtmlEncode(fullName);
            lblUsername.Text = Server.HtmlEncode(username);
            lblProfileMessage.Text = "Profile updated.";
        }
    }
}
