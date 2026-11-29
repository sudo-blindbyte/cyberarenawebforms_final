<%@ Page Title="Create account" Language="C#"
    MasterPageFile="~/Auth.Master"
    AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="CyberArenaWebForms6.Register" %>

<asp:Content ID="TitleBlock" ContentPlaceHolderID="TitleContent" runat="server">
    Create account | CyberArena
</asp:Content>

<asp:Content ID="MainBlock" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="auth-title">Create your account</h1>
    <p class="auth-sub">Join CyberArena and start solving challenges today.</p>

    <asp:Label ID="lblMessage" runat="server" CssClass="message" EnableViewState="false" />

    <asp:Panel ID="pnlRegister" runat="server" DefaultButton="btnRegister">

        <div class="field-group">
            <label for="<%= txtFullName.ClientID %>">Full name</label>
            <asp:TextBox ID="txtFullName" runat="server" CssClass="team-input" MaxLength="60" placeholder="Jane Doe" autocomplete="name" />
            <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                ErrorMessage="Please enter your full name." Display="Dynamic" CssClass="field-error" />
            <asp:RegularExpressionValidator ID="revFullName" runat="server" ControlToValidate="txtFullName"
                ValidationExpression="^\s*.{2,60}\s*$"
                ErrorMessage="Full name must be 2–60 characters." Display="Dynamic" CssClass="field-error" />
        </div>

        <div class="auth-two">
            <div class="field-group">
                <label for="<%= txtUsername.ClientID %>">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="team-input" MaxLength="20" placeholder="jane_doe" autocomplete="username" />
                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                ErrorMessage="Please choose a username." Display="Dynamic" CssClass="field-error" />
                <asp:RegularExpressionValidator ID="revUsername" runat="server" ControlToValidate="txtUsername"
                ValidationExpression="^\s*[A-Za-z0-9_]{3,20}\s*$"
                ErrorMessage="Username must be 3–20 characters: letters, numbers or underscore." Display="Dynamic" CssClass="field-error" />
            </div>
            <div class="field-group">
                <label for="<%= txtEmail.ClientID %>">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="team-input" MaxLength="100" placeholder="jane@example.com" autocomplete="email" />
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                ErrorMessage="Please enter your email address." Display="Dynamic" CssClass="field-error" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                ValidationExpression="^\s*[^@\s]+@[^@\s]+\.[^@\s]+\s*$"
                ErrorMessage="Please enter a valid email address." Display="Dynamic" CssClass="field-error" />
            </div>
        </div>

        <div class="auth-two">
            <div class="field-group">
                <label for="<%= txtPassword.ClientID %>">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="team-input" TextMode="Password" MaxLength="100" placeholder="At least 8 characters" autocomplete="new-password" />
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                ErrorMessage="Please enter a password." Display="Dynamic" CssClass="field-error" />
                <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword"
                ValidationExpression="^(?=.*[A-Z])(?=.*[a-z])(?=.*[0-9]).{8,100}$"
                ErrorMessage="Password needs 8+ characters with an uppercase letter, a lowercase letter and a number." Display="Dynamic" CssClass="field-error" />
            </div>
            <div class="field-group">
                <label for="<%= txtConfirm.ClientID %>">Confirm password</label>
                <asp:TextBox ID="txtConfirm" runat="server" CssClass="team-input" TextMode="Password" MaxLength="100" placeholder="Repeat password" autocomplete="new-password" />
                <asp:RequiredFieldValidator ID="rfvConfirm" runat="server" ControlToValidate="txtConfirm"
                ErrorMessage="Please confirm your password." Display="Dynamic" CssClass="field-error" />
                <asp:CompareValidator ID="cvConfirm" runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword"
                Operator="Equal" Type="String"
                ErrorMessage="The two passwords do not match." Display="Dynamic" CssClass="field-error" />
            </div>
        </div>

        <p class="auth-hint">Use at least 8 characters with an uppercase letter, a lowercase letter and a number.</p>

        <asp:Button ID="btnRegister" runat="server" Text="Create account"
            CssClass="button-primary auth-submit" OnClick="btnRegister_Click" />
    </asp:Panel>

    <p class="auth-switch">Already have an account? <a href="Login.aspx">Sign in</a></p>

</asp:Content>
