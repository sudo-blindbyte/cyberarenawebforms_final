<%@ Page Title="Sign in" Language="C#"
    MasterPageFile="~/Auth.Master"
    AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="CyberArenaWebForms6.Login" %>

<asp:Content ID="TitleBlock" ContentPlaceHolderID="TitleContent" runat="server">
    Sign in | CyberArena
</asp:Content>

<asp:Content ID="MainBlock" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="auth-title">Welcome back</h1>
    <p class="auth-sub">Sign in to continue to your CyberArena account.</p>

    <asp:Label ID="lblMessage" runat="server" CssClass="message" EnableViewState="false" />

    <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnLogin">

        <div class="field-group">
            <label for="<%= txtIdentifier.ClientID %>">Username or email</label>
            <asp:TextBox ID="txtIdentifier" runat="server" CssClass="team-input"
                MaxLength="100" placeholder="you@example.com" autocomplete="username" />
            <asp:RequiredFieldValidator ID="rfvIdentifier" runat="server" ControlToValidate="txtIdentifier"
                ErrorMessage="Please enter your username or email." Display="Dynamic" CssClass="field-error" />
        </div>

        <div class="field-group" style="margin-top:14px;">
            <label for="<%= txtPassword.ClientID %>">Password</label>
            <div style="display: flex; justify-content: space-between; align-items: center;">
                <asp:TextBox ID="txtPassword" runat="server" CssClass="team-input"
                    TextMode="Password" MaxLength="100" placeholder="########" autocomplete="current-password"
                    style="flex: 1; margin-right: 10px;" />
                <a href="ForgotPassword.aspx" style="font-size: 12px; white-space: nowrap;">Forgot?</a>
            </div>
            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                ErrorMessage="Please enter your password." Display="Dynamic" CssClass="field-error" />
        </div>

        <asp:Button ID="btnLogin" runat="server" Text="Sign in"
            CssClass="button-primary auth-submit" OnClick="btnLogin_Click" />
    </asp:Panel>

    <p class="auth-switch">New to CyberArena? <a href="Register.aspx">Create an account</a></p>


</asp:Content>
