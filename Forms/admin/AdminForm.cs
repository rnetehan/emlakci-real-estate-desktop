using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using emlakci.Models;
using emlakci.Services;

namespace emlakci.Forms
{
    public partial class AdminForm : Form
    {
        private FlowLayoutPanel flowLayoutKartlar;
        private Button btnYeniEkle;
        private Button btnYedekle;
        private Button btnGeriYukle;
        private Label lblBaslik;
        private TextBox txtArama;
        private readonly ApartmentService _apartmentService = new ApartmentService();
        private readonly DistrictService _districtService = new DistrictService();
        private readonly DatabaseBackupService _databaseBackupService = new DatabaseBackupService();

        private TextBox txtMinFiyat, txtMaxFiyat;
        private TextBox txtMinM2, txtMaxM2;
        private ComboBox cmbOdaSayisi, cmbIlce, cmbMahalle, cmbAramaTipi;
        private CheckBox chkEsyali, chkAsansor, chkOtopark, chkBalkon, chkDepo, chkBahce, chkKredi, chkTaksitli;
        private ComboBox cmbSiralama;

        private Color bgColor = Color.FromArgb(30, 30, 36);
        private Color textColor = Color.White;
        private Color inputBg = Color.FromArgb(45, 45, 55);

        public AdminForm()
        {
            InitializeComponent();
            ArayuzuOlustur();
            IlceleriYukle();
            VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Admin Paneli - Daire Yönetimi";
            this.Size = new Size(1050, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = bgColor;
            this.ForeColor = textColor;

            lblBaslik = new Label();
            lblBaslik.Text = "Kayıtlı Daireler";
            lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.CornflowerBlue;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.AutoSize = true;
            this.Controls.Add(lblBaslik);

            btnYeniEkle = new Button();
            btnYeniEkle.Text = "+ Yeni Daire Ekle";
            btnYeniEkle.Location = new Point(650, 15);
            btnYeniEkle.Size = new Size(160, 35);
            btnYeniEkle.BackColor = Color.MediumSeaGreen;
            btnYeniEkle.ForeColor = Color.White;
            btnYeniEkle.FlatStyle = FlatStyle.Flat;
            btnYeniEkle.FlatAppearance.BorderSize = 0;
            btnYeniEkle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnYeniEkle.Click += BtnYeniEkle_Click;
            this.Controls.Add(btnYeniEkle);

            btnYedekle = new Button
            {
                Text = "Yedekle",
                Location = new Point(820, 15),
                Size = new Size(95, 35),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnYedekle.FlatAppearance.BorderSize = 0;
            btnYedekle.Click += BtnYedekle_Click;
            this.Controls.Add(btnYedekle);

            btnGeriYukle = new Button
            {
                Text = "Geri Yükle",
                Location = new Point(920, 15),
                Size = new Size(105, 35),
                BackColor = Color.DarkOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnGeriYukle.FlatAppearance.BorderSize = 0;
            btnGeriYukle.Click += BtnGeriYukle_Click;
            this.Controls.Add(btnGeriYukle);

            var lblArama = new Label { Text = "Ara:", Location = new Point(20, 65), Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoSize = true, ForeColor = textColor };
            this.Controls.Add(lblArama);
            txtArama = new TextBox { Location = new Point(70, 63), Width = 350, Font = new Font("Segoe UI", 11F), BackColor = inputBg, ForeColor = textColor, BorderStyle = BorderStyle.FixedSingle };
            txtArama.TextChanged += (s, e) => VerileriYukle();
            this.Controls.Add(txtArama);

            flowLayoutKartlar = new FlowLayoutPanel { Location = new Point(20, 105), Size = new Size(720, 640), AutoScroll = true, BackColor = Color.Transparent };
            this.Controls.Add(flowLayoutKartlar);

            var pnlFiltre = new Panel { Location = new Point(760, 60), Size = new Size(260, 685), BackColor = Color.FromArgb(40, 40, 45), BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(pnlFiltre);

            var flowFiltre = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(10) };
            pnlFiltre.Controls.Add(flowFiltre);

            var pnlBaslik = new Panel { Width = 230, Height = 30 };
            pnlBaslik.Controls.Add(new Label { Text = "Filtrele", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.CornflowerBlue, AutoSize = true, Location = new Point(0, 0) });
            var btnTemizle = new Label { Text = "Temizle", ForeColor = Color.IndianRed, Font = new Font("Segoe UI", 9F, FontStyle.Regular), AutoSize = true, Location = new Point(180, 5), Cursor = Cursors.Hand };
            btnTemizle.Click += (s, e) => BtnTemizle_Click(s, e);
            pnlBaslik.Controls.Add(btnTemizle);
            flowFiltre.Controls.Add(pnlBaslik);

            Panel pnlFiyat = AddAccordion(flowFiltre, "💰 Fiyat Aralığı");
            pnlFiyat.Controls.Add(new Label { Text = "Min ₺:", Location = new Point(0, 5), AutoSize = true, ForeColor = Color.Gray });
            txtMinFiyat = new TextBox { Location = new Point(0, 25), Width = 100, BackColor = inputBg, ForeColor = textColor, BorderStyle = BorderStyle.FixedSingle };
            txtMinFiyat.TextChanged += TxtFiyat_TextChanged; txtMinFiyat.TextChanged += (s, e) => VerileriYukle();
            pnlFiyat.Controls.Add(txtMinFiyat);

            pnlFiyat.Controls.Add(new Label { Text = "Max ₺:", Location = new Point(110, 5), AutoSize = true, ForeColor = Color.Gray });
            txtMaxFiyat = new TextBox { Location = new Point(110, 25), Width = 100, BackColor = inputBg, ForeColor = textColor, BorderStyle = BorderStyle.FixedSingle };
            txtMaxFiyat.TextChanged += TxtFiyat_TextChanged; txtMaxFiyat.TextChanged += (s, e) => VerileriYukle();
            pnlFiyat.Controls.Add(txtMaxFiyat);
            pnlFiyat.Height = 55;

            Panel pnlM2 = AddAccordion(flowFiltre, "📐 Metrekare (m²)");
            pnlM2.Controls.Add(new Label { Text = "Min m²:", Location = new Point(0, 5), AutoSize = true, ForeColor = Color.Gray });
            txtMinM2 = new TextBox { Location = new Point(0, 25), Width = 100, BackColor = inputBg, ForeColor = textColor, BorderStyle = BorderStyle.FixedSingle };
            txtMinM2.TextChanged += (s, e) => VerileriYukle();
            pnlM2.Controls.Add(txtMinM2);

            pnlM2.Controls.Add(new Label { Text = "Max m²:", Location = new Point(110, 5), AutoSize = true, ForeColor = Color.Gray });
            txtMaxM2 = new TextBox { Location = new Point(110, 25), Width = 100, BackColor = inputBg, ForeColor = textColor, BorderStyle = BorderStyle.FixedSingle };
            txtMaxM2.TextChanged += (s, e) => VerileriYukle();
            pnlM2.Controls.Add(txtMaxM2);
            pnlM2.Height = 55;

            Panel pnlOda = AddAccordion(flowFiltre, "🚪 Oda Sayısı");
            cmbOdaSayisi = new ComboBox { Location = new Point(0, 5), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputBg, ForeColor = textColor, FlatStyle = FlatStyle.Flat };
            cmbOdaSayisi.Items.AddRange(new object[] { "Tümü", "1+0", "1+1", "2+1", "3+1", "4+1", "5+1" });
            cmbOdaSayisi.SelectedIndex = 0;
            cmbOdaSayisi.SelectedIndexChanged += (s, e) => VerileriYukle();
            pnlOda.Controls.Add(cmbOdaSayisi);
            pnlOda.Height = 35;

            Panel pnlKonum = AddAccordion(flowFiltre, "📍 Konum (Ankara)");
            pnlKonum.Controls.Add(new Label { Text = "İlçe:", Location = new Point(0, 0), AutoSize = true, ForeColor = textColor });
            cmbIlce = new ComboBox { Location = new Point(0, 20), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputBg, ForeColor = textColor, FlatStyle = FlatStyle.Flat };
            cmbIlce.SelectedIndexChanged += CmbIlce_SelectedIndexChanged;
            pnlKonum.Controls.Add(cmbIlce);

            pnlKonum.Controls.Add(new Label { Text = "Mahalle:", Location = new Point(0, 50), AutoSize = true, ForeColor = textColor });
            cmbMahalle = new ComboBox { Location = new Point(0, 70), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputBg, ForeColor = textColor, FlatStyle = FlatStyle.Flat };
            cmbMahalle.SelectedIndexChanged += (s, e) => VerileriYukle();
            pnlKonum.Controls.Add(cmbMahalle);
            pnlKonum.Height = 100;

            Panel pnlEkOzellik = AddAccordion(flowFiltre, "⭐ Ek Özellikler");

            pnlEkOzellik.Controls.Add(new Label { Text = "İlan Türü:", Location = new Point(0, 0), AutoSize = true, ForeColor = textColor });
            cmbAramaTipi = new ComboBox { Location = new Point(0, 20), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputBg, ForeColor = textColor, FlatStyle = FlatStyle.Flat };
            cmbAramaTipi.Items.AddRange(new object[] { "Tümü", "Satılık", "Kiralık" });
            cmbAramaTipi.SelectedIndex = 0;
            cmbAramaTipi.SelectedIndexChanged += (s, e) => VerileriYukle();
            pnlEkOzellik.Controls.Add(cmbAramaTipi);

            chkEsyali = new CheckBox { Text = "Eşyalı", Location = new Point(0, 55), AutoSize = true, ForeColor = textColor };
            chkAsansor = new CheckBox { Text = "Asansörlü", Location = new Point(0, 80), AutoSize = true, ForeColor = textColor };
            chkOtopark = new CheckBox { Text = "Otoparklı", Location = new Point(0, 105), AutoSize = true, ForeColor = textColor };
            chkBalkon = new CheckBox { Text = "Balkonlu", Location = new Point(0, 130), AutoSize = true, ForeColor = textColor };

            chkDepo = new CheckBox { Text = "Depolu", Location = new Point(110, 55), AutoSize = true, ForeColor = textColor };
            chkBahce = new CheckBox { Text = "Bahçeli", Location = new Point(110, 80), AutoSize = true, ForeColor = textColor };
            chkKredi = new CheckBox { Text = "Krediye Uygun", Location = new Point(110, 105), AutoSize = true, ForeColor = textColor };
            chkTaksitli = new CheckBox { Text = "Taksitli", Location = new Point(110, 130), AutoSize = true, ForeColor = textColor };

            pnlEkOzellik.Controls.AddRange(new Control[] { chkEsyali, chkAsansor, chkOtopark, chkBalkon, chkDepo, chkBahce, chkKredi, chkTaksitli });
            pnlEkOzellik.Height = 160;

            chkEsyali.CheckedChanged += (s, e) => VerileriYukle();
            chkAsansor.CheckedChanged += (s, e) => VerileriYukle();
            chkOtopark.CheckedChanged += (s, e) => VerileriYukle();
            chkBalkon.CheckedChanged += (s, e) => VerileriYukle();
            chkDepo.CheckedChanged += (s, e) => VerileriYukle();
            chkBahce.CheckedChanged += (s, e) => VerileriYukle();
            chkKredi.CheckedChanged += (s, e) => VerileriYukle();
            chkTaksitli.CheckedChanged += (s, e) => VerileriYukle();

            Panel pnlSiralama = AddAccordion(flowFiltre, "🔀 Sıralama");
            cmbSiralama = new ComboBox { Location = new Point(0, 5), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputBg, ForeColor = textColor, FlatStyle = FlatStyle.Flat };
            cmbSiralama.Items.AddRange(new object[] { "Önerilen", "Fiyat Artan", "Fiyat Azalan" });
            cmbSiralama.SelectedIndex = 0;
            cmbSiralama.SelectedIndexChanged += (s, e) => VerileriYukle();
            pnlSiralama.Controls.Add(cmbSiralama);
            pnlSiralama.Height = 35;
        }

        private Panel AddAccordion(FlowLayoutPanel parent, string title)
        {
            var btn = new Button
            {
                Text = "▼ " + title,
                Size = new Size(230, 35),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(45, 45, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = new Padding(0, 5, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.BorderColor = Color.Gray;

            var contentPanel = new Panel { Size = new Size(230, 30), Visible = false, Margin = new Padding(0), BackColor = Color.FromArgb(40, 40, 45) };

            btn.Click += (s, e) =>
            {
                contentPanel.Visible = !contentPanel.Visible;
                btn.Text = (contentPanel.Visible ? "▲ " : "▼ ") + title;
            };

            parent.Controls.Add(btn);
            parent.Controls.Add(contentPanel);
            return contentPanel;
        }

        private bool _fmtMin = false; private bool _fmtMax = false;
        private void TxtFiyat_TextChanged(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            bool flag = tb == txtMinFiyat ? _fmtMin : _fmtMax;
            if (flag) return;
            if (tb == txtMinFiyat) _fmtMin = true; else _fmtMax = true;
            string raw = ""; foreach (char c in tb.Text) if (char.IsDigit(c)) raw += c;
            if (string.IsNullOrEmpty(raw)) tb.Text = "";
            else if (decimal.TryParse(raw, out decimal val)) { tb.Text = val.ToString("N0"); tb.SelectionStart = tb.Text.Length; }
            if (tb == txtMinFiyat) _fmtMin = false; else _fmtMax = false;
        }

        private void IlceleriYukle()
        {
            var ilceler = _districtService.GetAll();
            ilceler.Insert(0, new ComboItem { Id = 0, Name = "Tümü" });
            cmbIlce.DataSource = ilceler;
            cmbIlce.DisplayMember = "Name";
            cmbIlce.ValueMember = "Id";
        }

        private void CmbIlce_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIlce.SelectedValue is int ilceId && ilceId > 0)
            {
                var mahalleler = _districtService.GetNeighborhoods(ilceId);
                mahalleler.Insert(0, new ComboItem { Id = 0, Name = "Tümü" });
                cmbMahalle.DataSource = mahalleler;
                cmbMahalle.DisplayMember = "Name";
                cmbMahalle.ValueMember = "Id";
            }
            else cmbMahalle.DataSource = null;
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            KartlariTemizle();

            int? ilceId = (cmbIlce.SelectedValue is int i && i > 0) ? i : (int?)null;
            int? mahalleId = (cmbMahalle.SelectedValue is int m && m > 0) ? m : (int?)null;

            decimal? minF = null, maxF = null;
            if (!string.IsNullOrEmpty(txtMinFiyat.Text)) { string raw = ""; foreach (char c in txtMinFiyat.Text) if (char.IsDigit(c)) raw += c; if (decimal.TryParse(raw, out decimal v)) minF = v; }
            if (!string.IsNullOrEmpty(txtMaxFiyat.Text)) { string raw = ""; foreach (char c in txtMaxFiyat.Text) if (char.IsDigit(c)) raw += c; if (decimal.TryParse(raw, out decimal v)) maxF = v; }

            int? minM2 = null, maxM2 = null;
            if (!string.IsNullOrEmpty(txtMinM2.Text)) { if (int.TryParse(txtMinM2.Text, out int v)) minM2 = v; }
            if (!string.IsNullOrEmpty(txtMaxM2.Text)) { if (int.TryParse(txtMaxM2.Text, out int v)) maxM2 = v; }

            string roomCount = (cmbOdaSayisi.SelectedItem?.ToString() == "Tümü") ? null : cmbOdaSayisi.SelectedItem?.ToString();
            string arama = txtArama.Text.Trim();
            string aramaTipi = (cmbAramaTipi.SelectedItem?.ToString() == "Tümü") ? null : cmbAramaTipi.SelectedItem?.ToString();
            string siralama = cmbSiralama.SelectedItem?.ToString();

            bool? esyaliMi = chkEsyali.Checked ? (bool?)true : null;
            bool? taksitliMi = chkTaksitli.Checked ? (bool?)true : null;
            bool? asansorlu = chkAsansor.Checked ? (bool?)true : null;
            bool? otoparkli = chkOtopark.Checked ? (bool?)true : null;
            bool? balkonlu = chkBalkon.Checked ? (bool?)true : null;
            bool? depolu = chkDepo.Checked ? (bool?)true : null;
            bool? bahceli = chkBahce.Checked ? (bool?)true : null;
            bool? krediyeUygun = chkKredi.Checked ? (bool?)true : null;

            var list = _apartmentService.GetAll(
                ilceId, mahalleId,
                minF, maxF,
                minM2, maxM2,
                roomCount,
                arama, aramaTipi,
                esyaliMi, taksitliMi,
                asansorlu, otoparkli, balkonlu, depolu, bahceli, krediyeUygun,
                siralama);

            if (list.Count == 0)
            {
                flowLayoutKartlar.Controls.Add(new Label { Text = "Aradığınız kriterlere uygun daire bulunamadı.", Font = new Font("Segoe UI", 11F), ForeColor = Color.Gray, AutoSize = true, Location = new Point(10, 20) });
                return;
            }

            foreach (var a in list) flowLayoutKartlar.Controls.Add(KartOlustur(a));
        }

        private void KartlariTemizle()
        {
            while (flowLayoutKartlar.Controls.Count > 0)
            {
                var card = flowLayoutKartlar.Controls[0];
                flowLayoutKartlar.Controls.RemoveAt(0);
                foreach (Control child in card.Controls)
                {
                    var picture = child as PictureBox;
                    if (picture != null && picture.Image != null)
                    {
                        picture.Image.Dispose();
                        picture.Image = null;
                    }
                }
                card.Dispose();
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            txtArama.Text = "";
            txtMinFiyat.Text = ""; txtMaxFiyat.Text = "";
            txtMinM2.Text = ""; txtMaxM2.Text = "";
            cmbOdaSayisi.SelectedIndex = 0;
            cmbIlce.SelectedIndex = 0;
            cmbMahalle.DataSource = null;
            cmbAramaTipi.SelectedIndex = 0;
            cmbSiralama.SelectedIndex = 0;
            chkEsyali.Checked = false; chkAsansor.Checked = false; chkOtopark.Checked = false; chkBalkon.Checked = false;
            chkDepo.Checked = false; chkBahce.Checked = false; chkKredi.Checked = false; chkTaksitli.Checked = false;
            VerileriYukle();
        }

        private Control KartOlustur(Apartment a)
        {
            var pnl = new Panel { Width = 220, Height = 340, BackColor = Color.FromArgb(45, 45, 50), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(10) };

            var pic = new PictureBox { Width = 218, Height = 140, Location = new Point(0, 0), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Black };
            if (a.Images.Count > 0) pic.Image = a.Images[0];
            pnl.Controls.Add(pic);

            pnl.Controls.Add(new Label { Text = a.Title, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(8, 148), Width = 205, Height = 40 });
            pnl.Controls.Add(new Label { Text = $"{a.DistrictName} / {a.NeighborhoodName}", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.Silver, Location = new Point(8, 188), Width = 205 });
            pnl.Controls.Add(new Label { Text = $"Oda: {a.RoomCount} | Net: {a.NetM2} m²", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.LightGray, Location = new Point(8, 208), Width = 205 });
            pnl.Controls.Add(new Label { Text = $"{a.FiyatGosterim} ₺", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(80, 200, 120), Location = new Point(8, 228), Width = 205 });

            var btnDuzenle = new Button { Text = "Düzenle", Location = new Point(8, 260), Size = new Size(100, 32), BackColor = Color.Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnDuzenle.FlatAppearance.BorderSize = 0;
            btnDuzenle.Click += (s, e) =>
            {
                var apartment = _apartmentService.GetById(a.Id);
                if (apartment == null)
                {
                    MessageBox.Show("Daire kaydı artık bulunamıyor.", "Kayıt bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var f = new ApartmentEditForm(apartment))
                    if (f.ShowDialog() == DialogResult.OK) VerileriYukle();
            };
            pnl.Controls.Add(btnDuzenle);

            var btnSil = new Button { Text = "Sil", Location = new Point(113, 260), Size = new Size(100, 32), BackColor = Color.IndianRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += (s, e) =>
            {
                if (MessageBox.Show($"'{a.Title}' silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _apartmentService.DeleteApartment(a.Id);
                    VerileriYukle();
                }
            };
            pnl.Controls.Add(btnSil);

            return pnl;
        }

        private void BtnYeniEkle_Click(object sender, EventArgs e)
        {
            using (var f = new ApartmentEditForm(null)) if (f.ShowDialog() == DialogResult.OK) VerileriYukle();
        }

        private async void BtnYedekle_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog
            {
                Title = "Veritabanı yedeğini kaydet",
                Filter = "SQLite yedek dosyası (*.db)|*.db",
                DefaultExt = "db",
                AddExtension = true,
                FileName = "emlak-yedek-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".db"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                string destinationPath = dialog.FileName;
                await VeritabaniIsleminiCalistirAsync(
                    () => _databaseBackupService.CreateBackup(destinationPath),
                    "Veritabanı yedeği başarıyla oluşturuldu.");
            }
        }

        private async void BtnGeriYukle_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = "Geri yüklenecek yedeği seç",
                Filter = "SQLite yedek dosyası (*.db)|*.db",
                CheckFileExists = true,
                Multiselect = false
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                if (MessageBox.Show(
                    "Geri yükleme mevcut ilan ve görsellerin yerine yedekteki verileri koyar. Devam etmek istiyor musunuz?",
                    "Veritabanını geri yükle",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;

                string sourcePath = dialog.FileName;
                await VeritabaniIsleminiCalistirAsync(
                    () => _databaseBackupService.RestoreBackup(sourcePath),
                    "Yedek başarıyla geri yüklendi.",
                    () =>
                    {
                        IlceleriYukle();
                        VerileriYukle();
                    });
            }
        }

        private async Task VeritabaniIsleminiCalistirAsync(Action operation, string successMessage, Action onSuccess = null)
        {
            Enabled = false;
            UseWaitCursor = true;
            Exception error = null;
            try
            {
                await Task.Run(operation);
                if (onSuccess != null)
                    onSuccess();
            }
            catch (Exception ex)
            {
                error = ex;
            }
            finally
            {
                UseWaitCursor = false;
                Enabled = true;
            }

            if (error == null)
                MessageBox.Show(this, successMessage, "Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(
                    this,
                    "Veritabanı işlemi tamamlanamadı:\n" + error.Message,
                    "Veritabanı hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
        }
    }
}