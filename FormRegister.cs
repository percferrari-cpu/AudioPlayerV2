using System;
using System.Drawing;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AudioPlayerV2
{
    public partial class FormRegister : BaseForm
    {
        public FormRegister()
        {
            InitializeComponent();
            lblFormTitle.Text = "Create Account";
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {
            _ = AnimationHelper.FadeIn(this);
            AnimationHelper.AddHover(btnRegister, AppTheme.BtnBlue, AppTheme.BtnBlueHover, AppTheme.BtnBluePress);
            AnimationHelper.AddHover(btnBack, AppTheme.BgCard, AppTheme.BgMid, AppTheme.BgInput);
            txtUser.Enter += (_, _) => txtUser.BackColor = AppTheme.BgInputFocus;
            txtUser.Leave += (_, _) => txtUser.BackColor = AppTheme.BgInput;
            txtPass.Enter += (_, _) => txtPass.BackColor = AppTheme.BgInputFocus;
            txtPass.Leave += (_, _) => txtPass.BackColor = AppTheme.BgInput;
            txtPass.TextChanged += (_, _) => UpdateHints(txtPass.Text);
        }

        private void UpdateHints(string p)
        {
            SetHint(lH1, p.Length >= 8, "Min 8 characters");
            SetHint(lH2, Regex.IsMatch(p, "[A-Z]"), "Uppercase letter");
            SetHint(lH3, Regex.IsMatch(p, "[0-9]"), "Number");
            SetHint(lH4, Regex.IsMatch(p, @"[!@#$%^&*()_+=\-\[\]]"), "Special character");
        }

        private static void SetHint(Label l, bool ok, string t)
        {
            l.Text = (ok ? "✓  " : "✗  ") + t;
            l.ForeColor = ok ? AppTheme.AccentGreen : AppTheme.TextHint;
        }

        private static bool PwdValid(string p)
            => p.Length >= 8
               && Regex.IsMatch(p, "[A-Z]")
               && Regex.IsMatch(p, "[0-9]")
               && Regex.IsMatch(p, @"[!@#$%^&*()_+=\-\[\]]");

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string u = txtUser.Text.Trim(), p = txtPass.Text;
            if (u.Length < 3)
            {
                ShowError("Username min 3 characters");
                return;
            }
            if (!PwdValid(p))
            {
                ShowError("Password doesn't meet requirements");
                return;
            }

            btnRegister.Enabled = false;
            btnRegister.Text = "Creating...";

            try
            {
                var newUser = new
                {
                    username = u,
                    passwordhash = HashHelper.Sha256(p),
                    createdat = DateTime.UtcNow,
                    roleid = 1,
                    isbanned = false
                };
                await Database.PostAsync("users", newUser);

                MessageBox.Show("Account created!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AnimationHelper.SwitchForms(this, new StartForm());
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("409"))
            {
                ShowError("User already exists");
                btnRegister.Enabled = true;
                btnRegister.Text = "Create Account";
            }
            catch (HttpRequestException ex)
            {
                // Сетевая ошибка или другой HTTP-статус
                ShowError("Connection error: " + ex.Message);
                btnRegister.Enabled = true;
                btnRegister.Text = "Create Account";
            }
            catch (Exception ex)
            {
                ShowError("Unexpected error: " + ex.Message);
                btnRegister.Enabled = true;
                btnRegister.Text = "Create Account";
            }
        }

        private void ShowError(string msg)
        {
            lblStatus.Text = msg;
            lblStatus.ForeColor = AppTheme.ErrorRed;
        }

        private void btnBack_Click(object sender, EventArgs e) =>
            AnimationHelper.SwitchForms(this, new StartForm());
    }
}