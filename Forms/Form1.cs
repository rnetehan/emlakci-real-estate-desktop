using System;
using System.Drawing;
using System.Windows.Forms;
using emlakci.Forms;

namespace emlakci
{
    public partial class Form1 : Form
    {
        private Button btnAdminPanel;
        private Button btnKullaniciPanel;
        private Label lblBaslik;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            // Koyu Tema Renkleri
            Color bgColor = Color.FromArgb(30, 30, 36);       // Koyu antrasit
            Color btnAdminColor = Color.FromArgb(46, 204, 113); // Yeşil
            Color btnUserColor = Color.FromArgb(52, 152, 219);  // Mavi

            this.Text = "Acar Gayrimenkul - Ana Menü";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = bgColor;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            lblBaslik = new Label();
            lblBaslik.Text = "Acar Gayrimenkul";
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(70, 30);
            this.Controls.Add(lblBaslik);

            btnAdminPanel = new Button();
            btnAdminPanel.Text = "Admin Panel";
            btnAdminPanel.Location = new Point(100, 100);
            btnAdminPanel.Size = new Size(200, 50);
            btnAdminPanel.BackColor = btnAdminColor;
            btnAdminPanel.ForeColor = Color.White;
            btnAdminPanel.FlatStyle = FlatStyle.Flat;
            btnAdminPanel.FlatAppearance.BorderSize = 0;
            btnAdminPanel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAdminPanel.Click += BtnAdminPanel_Click;
            this.Controls.Add(btnAdminPanel);

            btnKullaniciPanel = new Button();
            btnKullaniciPanel.Text = "Kullanıcı Panel";
            btnKullaniciPanel.Location = new Point(100, 170);
            btnKullaniciPanel.Size = new Size(200, 50);
            btnKullaniciPanel.BackColor = btnUserColor;
            btnKullaniciPanel.ForeColor = Color.White;
            btnKullaniciPanel.FlatStyle = FlatStyle.Flat;
            btnKullaniciPanel.FlatAppearance.BorderSize = 0;
            btnKullaniciPanel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnKullaniciPanel.Click += BtnKullaniciPanel_Click;
            this.Controls.Add(btnKullaniciPanel);
        }

        private void BtnAdminPanel_Click(object sender, EventArgs e)
        {
            string girilenSifre = Microsoft.VisualBasic.Interaction.InputBox("Lütfen Admin Şifresini Girin:", "Admin Girişi", "");

            if (girilenSifre == "1234")
            {
                this.Hide();
                AdminForm adminForm = new AdminForm();
                adminForm.ShowDialog();
                this.Show();
            }
            else if (!string.IsNullOrEmpty(girilenSifre))
            {
                MessageBox.Show("Hatalı Şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKullaniciPanel_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserForm userForm = new UserForm();
            userForm.ShowDialog();
            this.Show();
        }
    }
}