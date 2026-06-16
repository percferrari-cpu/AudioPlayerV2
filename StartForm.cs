using System;
using System.Drawing;
using System.Windows.Forms;

namespace AudioPlayerV2
{
    public partial class StartForm : BaseForm
    {
        public StartForm()
        {
            InitializeComponent();
            lblFormTitle.Text = "";
        }

        private async void StartForm_Load(object sender, EventArgs e)
        {
            _ = AnimationHelper.FadeIn(this);
            AnimationHelper.AddHover(btnLogin, AppTheme.BtnBlue, AppTheme.BtnBlueHover, AppTheme.BtnBluePress);
            AnimationHelper.AddHover(btnRegister, AppTheme.BtnNormal, AppTheme.BtnHover, AppTheme.BtnPress);
            AnimationHelper.AddHover(btnExit, AppTheme.BgCard, AppTheme.BgMid, AppTheme.BgInput);

            // Проверяем подключение к Supabase
            bool connected = await Database.CheckConnectionAsync();
            if (!connected)
                MessageBox.Show("Нет подключения к базе данных. Проверьте интернет.", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnLogin_Click(object sender, EventArgs e) =>
            AnimationHelper.SwitchForms(this, new FormLogin());
        private void btnRegister_Click(object sender, EventArgs e) =>
            AnimationHelper.SwitchForms(this, new FormRegister());
        private void btnExit_Click(object sender, EventArgs e) =>
            Environment.Exit(0);
    }
}