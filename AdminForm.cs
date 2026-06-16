using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AudioPlayerV2
{
    public partial class AdminForm : BaseForm
    {
        private readonly string _admin;
        private const string PWD_PH = "New password...";

        public AdminForm(string admin)
        {
            InitializeComponent();
            _admin = admin;
            lblFormTitle.Text = "Admin Panel";
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            _ = AnimationHelper.FadeIn(this);
            lblWelcome.Text = "Administrator: " + _admin;
            SetupHovers();
            SetupPwd();
            SetupSearch();
            _ = LoadAsync();
        }

        private void SetupHovers()
        {
            AnimationHelper.AddHover(btnBan, AppTheme.BtnWarning, AppTheme.BtnWarnHover, AppTheme.BtnWarnPress);
            AnimationHelper.AddHover(btnUnban, AppTheme.BtnSuccess, AppTheme.BtnSuccHover, AppTheme.BtnSuccPress);
            AnimationHelper.AddHover(btnDelete, AppTheme.BtnDanger, AppTheme.BtnDangerHover, AppTheme.BtnDangerPress);
            AnimationHelper.AddHover(btnReset, AppTheme.BtnPurple, AppTheme.BtnPurpHover, AppTheme.BtnPurpPress);
            AnimationHelper.AddHover(btnRefresh, AppTheme.BtnBlue, AppTheme.BtnBlueHover, AppTheme.BtnBluePress);
            AnimationHelper.AddHover(btnPromote, Color.FromArgb(28, 90, 180), AppTheme.BtnBlueHover, AppTheme.BtnBluePress);
            AnimationHelper.AddHover(btnLogout, AppTheme.BtnDanger, AppTheme.BtnDangerHover, AppTheme.BtnDangerPress);
        }

        private void SetupPwd()
        {
            txtPwd.Text = PWD_PH;
            txtPwd.ForeColor = AppTheme.TextHint;
            txtPwd.UseSystemPasswordChar = false;
            txtPwd.Enter += (_, _) =>
            {
                if (txtPwd.Text == PWD_PH)
                {
                    txtPwd.Text = "";
                    txtPwd.ForeColor = AppTheme.TextPrimary;
                    txtPwd.UseSystemPasswordChar = true;
                }
                txtPwd.BackColor = AppTheme.BgInputFocus;
            };
            txtPwd.Leave += (_, _) =>
            {
                if (string.IsNullOrEmpty(txtPwd.Text))
                {
                    txtPwd.Text = PWD_PH;
                    txtPwd.ForeColor = AppTheme.TextHint;
                    txtPwd.UseSystemPasswordChar = false;
                }
                txtPwd.BackColor = AppTheme.BgInput;
            };
        }

        private void SetupSearch()
        {
            txtSearch.Enter += (_, _) => txtSearch.BackColor = AppTheme.BgInputFocus;
            txtSearch.Leave += (_, _) => txtSearch.BackColor = AppTheme.BgInput;
        }

        private async Task LoadAsync()
        {
            DataTable table = new DataTable();
            try
            {
                var usersJson = await Database.GetAsync("users", "select=*");
                var rolesJson = await Database.GetAsync("roles", "select=*");

                var users = JsonSerializer.Deserialize<List<User>>(usersJson.GetRawText());
                var roles = JsonSerializer.Deserialize<List<Role>>(rolesJson.GetRawText());

                var query = from u in users
                            join r in roles on u.RoleID equals r.RoleID
                            orderby u.CreatedAt descending
                            select new
                            {
                                u.UserID,
                                u.Username,
                                u.CreatedAt,
                                Role = r.RoleName,
                                Status = u.IsBanned ? "Banned" : "Active"
                            };

                table.Columns.Add("UserID", typeof(int));
                table.Columns.Add("Username", typeof(string));
                table.Columns.Add("CreatedAt", typeof(DateTime));
                table.Columns.Add("Role", typeof(string));
                table.Columns.Add("Status", typeof(string));

                foreach (var row in query)
                    table.Rows.Add(row.UserID, row.Username, row.CreatedAt, row.Role, row.Status);

                grid.DataSource = table;

                if (grid.Columns["UserID"] != null) grid.Columns["UserID"].Visible = false;
                if (grid.Columns["Username"] != null) grid.Columns["Username"].HeaderText = "Username";
                if (grid.Columns["CreatedAt"] != null) grid.Columns["CreatedAt"].HeaderText = "Registered";
                if (grid.Columns["Role"] != null) grid.Columns["Role"].HeaderText = "Role";
                if (grid.Columns["Status"] != null) grid.Columns["Status"].HeaderText = "Status";

                lblStats.Text = $"Total: {table.Rows.Count}   |   Banned: {table.Select("Status='Banned'").Length}";
            }
            catch (Exception ex)
            {
                lblStats.Text = "Error: " + ex.Message;
            }
        }

        private int SelID() =>
            grid.SelectedRows.Count == 0 ? -1 : Convert.ToInt32(grid.SelectedRows[0].Cells["UserID"].Value);
        private string SelName() =>
            grid.SelectedRows.Count == 0 ? "" : grid.SelectedRows[0].Cells["Username"].Value?.ToString() ?? "";
        private string SelRole() =>
            grid.SelectedRows.Count == 0 ? "" : grid.SelectedRows[0].Cells["Role"].Value?.ToString() ?? "";

        private async void btnBan_Click(object s, EventArgs e)
        {
            int id = SelID(); if (id < 0) { Tip("Select a user"); return; }
            if (SelName() == _admin) { Tip("Cannot ban yourself"); return; }
            if (!Confirm($"Ban {SelName()}?")) return;
            await Database.PatchAsync("users", $"userid=eq.{id}", new { isbanned = true });
            await LoadAsync();
        }

        private async void btnUnban_Click(object s, EventArgs e)
        {
            int id = SelID(); if (id < 0) { Tip("Select a user"); return; }
            if (!Confirm($"Unban {SelName()}?")) return;
            await Database.PatchAsync("users", $"userid=eq.{id}", new { isbanned = false });
            await LoadAsync();
        }

        private async void btnDelete_Click(object s, EventArgs e)
        {
            int id = SelID(); if (id < 0) { Tip("Select a user"); return; }
            if (SelName() == _admin) { Tip("Cannot delete yourself"); return; }
            if (!Confirm($"Delete {SelName()}? Irreversible!")) return;
            await Database.DeleteAsync("users", $"userid=eq.{id}");
            await LoadAsync();
        }

        private async void btnReset_Click(object s, EventArgs e)
        {
            int id = SelID(); if (id < 0) { Tip("Select a user"); return; }
            string pwd = txtPwd.Text.Trim();
            if (string.IsNullOrEmpty(pwd) || pwd == PWD_PH) { Tip("Enter new password"); return; }
            if (pwd.Length < 6) { Tip("Password min 6 characters"); return; }
            if (!Confirm($"Reset password for {SelName()}?")) return;

            await Database.PatchAsync("users", $"userid=eq.{id}", new { passwordhash = HashHelper.Sha256(pwd) });

            txtPwd.Text = PWD_PH;
            txtPwd.ForeColor = AppTheme.TextHint;
            txtPwd.UseSystemPasswordChar = false;
            Tip("Password reset successfully");
        }

        private async void btnPromote_Click(object s, EventArgs e)
        {
            int id = SelID(); if (id < 0) { Tip("Select a user"); return; }
            if (SelName() == _admin) { Tip("You are already admin"); return; }
            if (SelRole() == "Admin") { Tip(SelName() + " is already Admin"); return; }
            if (!Confirm($"Promote {SelName()} to Admin?")) return;
            await Database.PatchAsync("users", $"userid=eq.{id}", new { roleid = 2 });
            await LoadAsync();
        }

        private async void btnRefresh_Click(object s, EventArgs e) => await LoadAsync();

        private void btnLogout_Click(object s, EventArgs e) =>
            AnimationHelper.SwitchForms(this, new StartForm());

        private void txtSearch_TextChanged(object s, EventArgs e)
        {
            if (grid.DataSource is DataTable t)
                t.DefaultView.RowFilter = $"Username LIKE '%{txtSearch.Text}%'";
        }

        private void grid_CellContentClick(object s, DataGridViewCellEventArgs e) { }

        private static void Tip(string m) =>
            MessageBox.Show(m, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static bool Confirm(string m) =>
            MessageBox.Show(m, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
    }
}