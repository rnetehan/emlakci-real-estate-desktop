using System;
using System.Drawing;
using System.Windows.Forms;
using emlakci.Models;

namespace emlakci.Forms
{
    public partial class ApartmentDetailForm : Form
    {
        private Apartment _apartment;
        private PictureBox picBuyuk;
        private FlowLayoutPanel flowKucukResimler;
        private Button btnGeri, btnIleri;
        private Label lblResimIndex;
        private int _guncelIndex = 0;

        private Color bgColor = Color.FromArgb(30, 30, 36);
        private Color textColor = Color.White;
        private Color textMuted = Color.Silver;

        public ApartmentDetailForm(Apartment a)
        {
            InitializeComponent();
            _apartment = a;
            ArayuzuOlustur();
            VerileriDoldur();
            FormClosed += (s, e) =>
            {
                foreach (var image in _apartment.Images)
                    image.Dispose();
                _apartment.Images.Clear();
            };
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Daire Detayı";
            this.Size = new Size(1000, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = bgColor;

            var btnKapat = new Button
            {
                Text = "← Geri Dön",
                Location = new Point(20, 20),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(45, 45, 55),
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 1;
            btnKapat.FlatAppearance.BorderColor = Color.Gray;
            btnKapat.Click += (s, e) => this.Close();
            this.Controls.Add(btnKapat);

            int solX = 20;
            int solY = 70;

            picBuyuk = new PictureBox
            {
                Location = new Point(solX, solY),
                Size = new Size(550, 350),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black,
                Cursor = Cursors.Hand
            };
            picBuyuk.Click += (s, e) => ResmiBuyut();
            this.Controls.Add(picBuyuk);

            btnGeri = new Button
            {
                Text = "◀",
                Location = new Point(solX + 10, solY + 150),
                Size = new Size(40, 50),
                BackColor = Color.FromArgb(200, 45, 45, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Visible = false,
                Cursor = Cursors.Hand
            };
            btnGeri.FlatAppearance.BorderSize = 0;
            btnGeri.Click += (s, e) => { _guncelIndex = (_guncelIndex - 1 + _apartment.Images.Count) % _apartment.Images.Count; ResmiGoster(); };
            this.Controls.Add(btnGeri);
            btnGeri.BringToFront();

            btnIleri = new Button
            {
                Text = "▶",
                Location = new Point(solX + 500, solY + 150),
                Size = new Size(40, 50),
                BackColor = Color.FromArgb(200, 45, 45, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Visible = false,
                Cursor = Cursors.Hand
            };
            btnIleri.FlatAppearance.BorderSize = 0;
            btnIleri.Click += (s, e) => { _guncelIndex = (_guncelIndex + 1) % _apartment.Images.Count; ResmiGoster(); };
            this.Controls.Add(btnIleri);
            btnIleri.BringToFront();

            flowKucukResimler = new FlowLayoutPanel
            {
                Location = new Point(solX, solY + 360),
                Size = new Size(550, 80),
                AutoScroll = true,
                BackColor = bgColor
            };
            this.Controls.Add(flowKucukResimler);

            lblResimIndex = new Label
            {
                Location = new Point(solX, solY + 445),
                Size = new Size(550, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = textMuted,
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.Add(lblResimIndex);

            var lblAciklamaBaslik = new Label
            {
                Text = "İlan Açıklaması",
                Location = new Point(solX, 550),
                Size = new Size(550, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = textColor
            };
            this.Controls.Add(lblAciklamaBaslik);

            var pnlCizgi = new Panel
            {
                Location = new Point(solX, 580),
                Size = new Size(550, 1),
                BackColor = Color.Gray
            };
            this.Controls.Add(pnlCizgi);

            var txtAciklama = new TextBox
            {
                Text = string.IsNullOrWhiteSpace(_apartment.Description) ? "Açıklama girilmemiş." : _apartment.Description,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(solX, 595),
                Size = new Size(550, 100),
                BorderStyle = BorderStyle.None,
                BackColor = bgColor,
                ForeColor = textMuted,
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(txtAciklama);

            int sagX = 600;
            int sagY = 70;

            var lblBaslik = new Label
            {
                Text = _apartment.Title,
                Location = new Point(sagX, sagY),
                Size = new Size(360, 60),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = textColor
            };
            this.Controls.Add(lblBaslik);

            var lblKonum = new Label
            {
                Text = $"📍 {_apartment.DistrictName} / {_apartment.NeighborhoodName}",
                Location = new Point(sagX, sagY + 65),
                Size = new Size(360, 25),
                Font = new Font("Segoe UI", 10F),
                ForeColor = textMuted
            };
            this.Controls.Add(lblKonum);

            var lblFiyat = new Label
            {
                Text = $"{_apartment.FiyatGosterim} TL",
                Location = new Point(sagX, sagY + 110),
                Size = new Size(360, 40),
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.CornflowerBlue
            };
            this.Controls.Add(lblFiyat);

            var pnlCizgi2 = new Panel
            {
                Location = new Point(sagX, sagY + 160),
                Size = new Size(360, 1),
                BackColor = Color.Gray
            };
            this.Controls.Add(pnlCizgi2);

            var lblOzellikBaslik = new Label
            {
                Text = "Öne Çıkan Özellikler",
                Location = new Point(sagX, sagY + 175),
                Size = new Size(360, 25),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = textColor
            };
            this.Controls.Add(lblOzellikBaslik);

            AddOzellikKutusu(sagX, sagY + 210, "Oda", _apartment.RoomCount);
            AddOzellikKutusu(sagX + 185, sagY + 210, "Alan", $"{_apartment.NetM2} m²");
            AddOzellikKutusu(sagX, sagY + 265, "İlan Tipi", _apartment.AramaTipi);
            AddOzellikKutusu(sagX + 185, sagY + 265, "Kat", _apartment.Floor == 0 ? "-" : $"{_apartment.Floor}. Kat");

            int listeY = sagY + 330;

            AddListeSatiri(sagX, listeY, "Eşya Durumu", _apartment.EsyaDurumu);
            AddListeSatiri(sagX, listeY + 30, "Krediye Uygunluk", _apartment.KrediyeUygun ? "Uygun" : "Uygun Değil");
            AddListeSatiri(sagX, listeY + 60, "Taksit İmkanı", _apartment.TaksitliMi ? "Var" : "Yok");

            var lblEkOzellik = new Label
            {
                Text = "Ek Özellikler",
                Location = new Point(sagX, listeY + 100),
                Size = new Size(360, 25),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = textColor
            };
            this.Controls.Add(lblEkOzellik);

            int etiketY = listeY + 135;
            int etiketX = sagX;

            if (!_apartment.Asansorlu && !_apartment.Otoparkli && !_apartment.Balkonlu && !_apartment.Depolu && !_apartment.Bahceli)
            {
                var lblYok = new Label { Text = "Ek özellik belirtilmemiş.", ForeColor = textMuted, Location = new Point(sagX, etiketY), AutoSize = true };
                this.Controls.Add(lblYok);
            }
            else
            {
                AddEtiket("Asansör", _apartment.Asansorlu, ref etiketX, etiketY);
                AddEtiket("Otopark", _apartment.Otoparkli, ref etiketX, etiketY);

                etiketX = sagX;
                etiketY += 35;
                AddEtiket("Balkon", _apartment.Balkonlu, ref etiketX, etiketY);
                AddEtiket("Depo", _apartment.Depolu, ref etiketX, etiketY);

                etiketX = sagX;
                etiketY += 35;
                AddEtiket("Bahçe", _apartment.Bahceli, ref etiketX, etiketY);
            }
        }

        private void AddOzellikKutusu(int x, int y, string baslik, string deger)
        {
            var pnl = new Panel { Location = new Point(x, y), Size = new Size(175, 45), BackColor = Color.FromArgb(45, 45, 55), BorderStyle = BorderStyle.FixedSingle };

            var lblBaslik = new Label { Text = baslik, Location = new Point(10, 5), AutoSize = true, Font = new Font("Segoe UI", 8F), ForeColor = Color.Gray };
            var lblDeger = new Label { Text = string.IsNullOrEmpty(deger) ? "-" : deger, Location = new Point(10, 22), AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.White };

            pnl.Controls.Add(lblBaslik);
            pnl.Controls.Add(lblDeger);
            this.Controls.Add(pnl);
        }

        private void AddListeSatiri(int x, int y, string baslik, string deger)
        {
            var lblB = new Label { Text = baslik, Location = new Point(x, y), Size = new Size(180, 20), Font = new Font("Segoe UI", 9F), ForeColor = Color.Gray };
            var lblD = new Label { Text = deger, Location = new Point(x + 180, y), Size = new Size(180, 20), Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.TopRight };

            this.Controls.Add(lblB);
            this.Controls.Add(lblD);

            var pnlCizgi = new Panel { Location = new Point(x, y + 22), Size = new Size(360, 1), BackColor = Color.FromArgb(60, 60, 65) };
            this.Controls.Add(pnlCizgi);
        }

        private void AddEtiket(string metin, bool aktif, ref int x, int y)
        {
            if (!aktif) return;

            var lbl = new Label
            {
                Text = metin,
                Location = new Point(x, y),
                Size = new Size(85, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(55, 55, 65),
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(lbl);
            x += 95;
        }

        private void VerileriDoldur()
        {
            if (_apartment.Images.Count == 0) return;

            if (_apartment.Images.Count > 1)
            {
                btnGeri.Visible = true;
                btnIleri.Visible = true;
            }

            for (int i = 0; i < _apartment.Images.Count; i++)
            {
                int index = i;
                var pic = new PictureBox
                {
                    Image = _apartment.Images[i],
                    Width = 80,
                    Height = 70,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Margin = new Padding(5),
                    Cursor = Cursors.Hand,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.Black
                };
                pic.Click += (s, e) => { _guncelIndex = index; ResmiGoster(); };
                flowKucukResimler.Controls.Add(pic);
            }

            _guncelIndex = 0;
            ResmiGoster();
        }

        private void ResmiGoster()
        {
            if (_apartment.Images.Count == 0) return;
            picBuyuk.Image = _apartment.Images[_guncelIndex];
            lblResimIndex.Text = $"{_guncelIndex + 1} / {_apartment.Images.Count}";
        }

        private void ResmiBuyut()
        {
            if (_apartment.Images.Count == 0) return;

            var zoomForm = new Form
            {
                Text = "Resim Görüntüleyici",
                Size = new Size(1000, 700),
                StartPosition = FormStartPosition.CenterParent,
                WindowState = FormWindowState.Maximized,
                BackColor = Color.Black
            };

            var zoomPic = new PictureBox
            {
                Image = _apartment.Images[_guncelIndex],
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Hand
            };

            zoomPic.Click += (s, e) => zoomForm.Close();

            zoomForm.Controls.Add(zoomPic);
            zoomForm.ShowDialog();
        }
    }
}