using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AudioPlayerV2
{
    public partial class FormLogin : BaseForm
    {
        public FormLogin()
        {
            InitializeComponent();
            lblFormTitle.Text = "Sign In";
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            _ = AnimationHelper.FadeIn(this);
            AnimationHelper.AddHover(btnLogin, AppTheme.BtnBlue, AppTheme.BtnBlueHover, AppTheme.BtnBluePress);
            AnimationHelper.AddHover(btnBack, AppTheme.BgCard, AppTheme.BgMid, AppTheme.BgInput);
            txtUser.Enter += (_, _) => txtUser.BackColor = AppTheme.BgInputFocus;
            txtUser.Leave += (_, _) => txtUser.BackColor = AppTheme.BgInput;
            txtPass.Enter += (_, _) => txtPass.BackColor = AppTheme.BgInputFocus;
            txtPass.Leave += (_, _) => txtPass.BackColor = AppTheme.BgInput;
            txtPass.KeyDown += (_, ke) => { if (ke.KeyCode == Keys.Return) btnLogin_Click(this, ke); };
            txtUser.KeyDown += (_, ke) => { if (ke.KeyCode == Keys.Return) txtPass.Focus(); };
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                ShowError("Enter username and password");
                return;
            }

            SetLoading(true);
            try
            {
                string hash = HashHelper.Sha256(pass);
                string query = $"username=eq.{Uri.EscapeDataString(user)}&passwordhash=eq.{Uri.EscapeDataString(hash)}&select=*";
                var json = await Database.GetAsync("users", query);
                var users = JsonSerializer.Deserialize<List<User>>(json.GetRawText());

                if (users == null || users.Count == 0)
                {
                    ShowError("Invalid username or password");
                    return;
                }

                var loggedUser = users[0];
                if (loggedUser.IsBanned)
                {
                    ShowError("Account is banned");
                    return;
                }

                // Получаем роль
                var roleJson = await Database.GetAsync("roles", $"roleid=eq.{loggedUser.RoleID}&select=rolename");
                var roles = JsonSerializer.Deserialize<List<Role>>(roleJson.GetRawText());
                string roleName = roles?.FirstOrDefault()?.RoleName ?? "User";

                if (roleName == "Admin")
                    AnimationHelper.SwitchForms(this, new AdminForm(user));
                else
                    AnimationHelper.SwitchForms(this, new AudioForm());
            }
            catch (Exception ex)
            {
                ShowError("Connection error");
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void ShowError(string msg)
        {
            lblStatus.Text = msg;
            lblStatus.ForeColor = AppTheme.ErrorRed;
        }

        private void SetLoading(bool on)
        {
            btnLogin.Enabled = !on;
            btnLogin.Text = on ? "Signing in..." : "Sign In";
            if (on)
            {
                lblStatus.Text = "Connecting...";
                lblStatus.ForeColor = AppTheme.TextSecondary;
            }
        }

        private void btnBack_Click(object sender, EventArgs e) =>
            AnimationHelper.SwitchForms(this, new StartForm());
    }
}