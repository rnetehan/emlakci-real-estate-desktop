using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using emlakci.Models;
using emlakci.Services;

namespace emlakci.Forms
{
    public partial class ApartmentEditForm : Form
    {
        private ComboBox cmbAramaTipi;
        private CheckBox chkEsyali, chkAsansor, chkOtopark, chkBalkon, chkDepo, chkBahce, chkTaksitli, chkKredi;
        private readonly Apartment _apartment;
        private readonly ApartmentService _service = new ApartmentService();
        private readonly DistrictService _districtService = new DistrictService();
        private readonly List<string> _newImagePaths = new List<string>();
        private readonly List<int> _imagesToDeleteIds = new List<int>();

        private TextBox txtTitle, txtPrice, txtDescription;
        private ComboBox cmbDistrict, cmbNeighborhood, cmbRoomCount;
        private NumericUpDown numNetM2, numGrossM2, numFloor;
        private Button btnAddImages, btnSave, btnCancel;
        private FlowLayoutPanel flowLayoutImages;

        private Color bgColor = Color.FromArgb(30, 30, 36);
        private Color textColor = Color.White;
        private Color inputBg = Color.FromArgb(45, 45, 55);
        private Color inputText = Color.White;

        public ApartmentEditForm(Apartment apartment)
        {
            InitializeComponent();
            _apartment = apartment;
            ArayuzuOlustur();
            VerileriDoldur();
            FormClosed += (s, e) =>
            {
                foreach (Control container in flowLayoutImages.Controls)
                {
                    foreach (Control child in container.Controls)
                    {
                        var picture = child as PictureBox;
                        if (picture != null && picture.Image != null)
                        {
                            picture.Image.Dispose();
                            picture.Image = null;
                        }
                    }
                }
            };
        }

        private void ArayuzuOlustur()
        {
            this.Text = _apartment == null ? "Yeni Daire Ekle" : "Daire Düzenle";
            this.Size = new Size(620, 790);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = bgColor;
            this.Font = new Font("Segoe UI", 9F);
            this.ForeColor = textColor;

            int y = 20;
            int labelX = 20;
            int controlX = 150;
            int controlWidth = 400;

            this.Controls.Add(new Label { Text = "Başlık:", ForeColor = textColor, Location = new Point(labelX, y + 3), AutoSize = true });
            txtTitle = new TextBox { Location = new Point(controlX, y), Width = controlWidth, BackColor = inputBg, ForeColor = inputText, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtTitle);
            y += 35;

            this.Controls.Add(new Label { Text = "Fiyat (₺):", ForeColor = textColor, Location = new Point(labelX, y + 3), AutoSize = true });
            txtPrice = new TextBox { Location = new Point(controlX, y), Width = controlWidth, BackColor = inputBg, ForeColor = inputText, BorderStyle = BorderStyle.FixedSingle };
            txtPrice.TextChanged += TxtPrice_TextChanged;
            this.Controls.Add(txtPrice);
            y += 35;

            this.Controls.Add(new Label { Text = "İlçe:", ForeColor = textColor, Location = new Point(labelX, y + 3), AutoSize = true });
            cmbDistrict = new ComboBox { Location = new Point(controlX, y), Width = controlWidth, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputBg, ForeColor = inputText, FlatStyle = FlatStyle.Flat };
            cmbDistrict.SelectedIndexChanged += CmbDistrict_SelectedIndexChanged;
            this.Controls.Add(cmbDistrict);
            y += 35;

            this.Controls.Add(new Label { Text = "Mahalle:", ForeColor = textColor, Location = new Point(labelX, y + 3), AutoSize = true });
            cmbNeighborhood = new ComboBox { Location = new Point(controlX, y), Width = controlWidth, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputBg, ForeColor = inputText, FlatStyle = FlatStyle.Flat };
            this.Controls.Add(cmbNeighborhood);
            y += 35;

            this.Controls.Add(new Label { Text = "Net m²:", ForeColor = textColor, Location = new Point(labelX, y + 3), AutoSize = true });
            numNetM2 = new NumericUpDown { Location = new Point(controlX, y), Width = 150, Maximum = 10000, BackColor = inputBg, ForeColor = inputText, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(numNetM2);

            this.Controls.Add(new Label { Text = "Brüt m²:", ForeColor = textColor, Location = new Point(controlX + 180, y + 3), AutoSize = true });
            numGrossM2 = new NumericUpDown { Location = new Point(controlX + 250, y), Width = 150, Maximum = 10000, BackColor = inputBg, ForeColor = inputText, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(numGrossM2);
            y += 35;

            this.Controls.Add(new Label { Text = "Oda Sayısı:", ForeColor = textColor, Location = new Point(labelX, y + 3), AutoSize = true });
            cmbRoomCount = new ComboBox { Location = new Point(controlX, y), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputBg, ForeColor = inputText, FlatStyle = FlatStyle.Flat };
            cmbRoomCount.Items.AddRange(new object[] { "1+0", "1+1", "2+1", "3+1", "4+1", "5+1" });
            this.Controls.Add(cmbRoomCount);

            this.Controls.Add(new Label { Text = "Kat:", ForeColor = textColor, Location = new Point(controlX + 180, y + 3), AutoSize = true });
            numFloor = new NumericUpDown { Location = new Point(controlX + 250, y), Width = 150, Minimum = -5, Maximum = 100, BackColor = inputBg, ForeColor = inputText, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(numFloor);
            y += 40;

            this.Controls.Add(new Label { Text = "İlan Tipi:", ForeColor = textColor, Location = new Point(labelX, y + 8), AutoSize = true });

            cmbAramaTipi = new ComboBox
            {
                Location = new Point(controlX, y),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = inputBg,
                ForeColor = inputText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F),
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 30
            };

            cmbAramaTipi.DrawItem += (s, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                {
                    e.Graphics.DrawString(cmbAramaTipi.Items[e.Index].ToString(), e.Font, new SolidBrush(inputText), e.Bounds);
                }
                e.DrawFocusRectangle();
            };

            cmbAramaTipi.Items.AddRange(new object[] { "Satılık", "Kiralık" });
            cmbAramaTipi.SelectedIndex = 0;
            this.Controls.Add(cmbAramaTipi);

            y += 50;

            var pnlOzellikler = new Panel { Location = new Point(controlX, y), Size = new Size(controlWidth, 90), BorderStyle = BorderStyle.FixedSingle, BackColor = inputBg };
            pnlOzellikler.Controls.Add(new Label { Text = "Ek Özellikler:", ForeColor = textColor, Location = new Point(5, 5), Font = new Font("Segoe UI", 9F, FontStyle.Bold) });

            chkEsyali = new CheckBox { Text = "Eşyalı", ForeColor = textColor, Location = new Point(10, 25), AutoSize = true };
            chkAsansor = new CheckBox { Text = "Asansörlü", ForeColor = textColor, Location = new Point(100, 25), AutoSize = true };
            chkOtopark = new CheckBox { Text = "Otoparklı", ForeColor = textColor, Location = new Point(200, 25), AutoSize = true };
            chkBalkon = new CheckBox { Text = "Balkonlu", ForeColor = textColor, Location = new Point(10, 50), AutoSize = true };
            chkDepo = new CheckBox { Text = "Depolu", ForeColor = textColor, Location = new Point(100, 50), AutoSize = true };
            chkBahce = new CheckBox { Text = "Bahçeli", ForeColor = textColor, Location = new Point(200, 50), AutoSize = true };
            chkTaksitli = new CheckBox { Text = "Taksitli", ForeColor = textColor, Location = new Point(10, 75), AutoSize = true };
            chkKredi = new CheckBox { Text = "Krediye Uygun", ForeColor = textColor, Location = new Point(100, 75), AutoSize = true };

            pnlOzellikler.Controls.AddRange(new Control[] { chkEsyali, chkAsansor, chkOtopark, chkBalkon, chkDepo, chkBahce, chkTaksitli, chkKredi });
            this.Controls.Add(pnlOzellikler);
            y += 100;

            this.Controls.Add(new Label { Text = "Açıklama:", ForeColor = textColor, Location = new Point(labelX, y + 3), AutoSize = true });
            txtDescription = new TextBox { Location = new Point(controlX, y), Width = controlWidth, Height = 60, Multiline = true, BackColor = inputBg, ForeColor = inputText, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtDescription);
            y += 70;

            btnAddImages = new Button { Text = "Resim Ekle", Location = new Point(controlX, y), Size = new Size(120, 30), BackColor = Color.CornflowerBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAddImages.FlatAppearance.BorderSize = 0;
            btnAddImages.Click += BtnAddImages_Click;
            this.Controls.Add(btnAddImages);
            y += 40;

            flowLayoutImages = new FlowLayoutPanel { Location = new Point(controlX, y), Size = new Size(controlWidth, 100), BorderStyle = BorderStyle.FixedSingle, AutoScroll = true, BackColor = inputBg };
            this.Controls.Add(flowLayoutImages);
            y += 115;

            btnSave = new Button { Text = "Kaydet", Location = new Point(controlX, y), Size = new Size(100, 35), BackColor = Color.MediumSeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "İptal", Location = new Point(controlX + 120, y), Size = new Size(100, 35), BackColor = Color.IndianRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
        }

        private bool _isFormatting = false;
        private void TxtPrice_TextChanged(object sender, EventArgs e)
        {
            if (_isFormatting) return;
            _isFormatting = true;
            string raw = "";
            foreach (char c in txtPrice.Text) if (char.IsDigit(c)) raw += c;
            if (string.IsNullOrEmpty(raw)) { txtPrice.Text = ""; _isFormatting = false; return; }
            if (decimal.TryParse(raw, out decimal val)) { txtPrice.Text = val.ToString("N0"); txtPrice.SelectionStart = txtPrice.Text.Length; }
            _isFormatting = false;
        }

        private void VerileriDoldur()
        {
            var districts = _districtService.GetAll();
            cmbDistrict.DataSource = districts;
            cmbDistrict.DisplayMember = "Name";
            cmbDistrict.ValueMember = "Id";

            if (_apartment != null)
            {
                txtTitle.Text = _apartment.Title;
                txtPrice.Text = _apartment.Price.ToString("N0");
                cmbDistrict.SelectedValue = _apartment.DistrictId;
                numNetM2.Value = _apartment.NetM2;
                numGrossM2.Value = _apartment.GrossM2;
                cmbRoomCount.SelectedItem = _apartment.RoomCount;
                numFloor.Value = _apartment.Floor;
                txtDescription.Text = _apartment.Description;

                if (cmbAramaTipi != null && !string.IsNullOrEmpty(_apartment.AramaTipi))
                    cmbAramaTipi.SelectedItem = _apartment.AramaTipi;

                chkEsyali.Checked = _apartment.EsyaliMi;
                chkTaksitli.Checked = _apartment.TaksitliMi;
                chkAsansor.Checked = _apartment.Asansorlu;
                chkOtopark.Checked = _apartment.Otoparkli;
                chkBalkon.Checked = _apartment.Balkonlu;
                chkDepo.Checked = _apartment.Depolu;
                chkBahce.Checked = _apartment.Bahceli;
                chkKredi.Checked = _apartment.KrediyeUygun;

                for (int i = 0; i < _apartment.Images.Count; i++)
                {
                    int imgId = _apartment.ImageIds[i];
                    AddThumbnailImage(_apartment.Images[i], imgId, null);
                }
            }
        }

        private void CmbDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDistrict.SelectedValue is int distId)
            {
                var neighborhoods = _districtService.GetNeighborhoods(distId);
                cmbNeighborhood.DataSource = neighborhoods;
                cmbNeighborhood.DisplayMember = "Name";
                cmbNeighborhood.ValueMember = "Id";
                if (_apartment != null) cmbNeighborhood.SelectedValue = _apartment.NeighborhoodId;
            }
        }

        // --- GÜNCELLENMİŞ RESİM EKLEME METODU ---
        private void BtnAddImages_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Multiselect = true, Filter = "Resim|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    foreach (var p in dlg.FileNames)
                    {
                        Image resizedImage = null;
                        try
                        {
                            FileInfo fi = new FileInfo(p);
                            // 20 MB'dan büyükse uyar
                            if (fi.Length > 20 * 1024 * 1024)
                            {
                                MessageBox.Show($"{Path.GetFileName(p)} dosyası çok büyük (20MB üzeri).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                continue;
                            }

                            // 1. Bellek dostu yükleme (Stream açık bırakılarak GDI+ hatası önlenir)
                            using (FileStream stream = new FileStream(p, FileMode.Open, FileAccess.Read))
                            using (Image tempImage = Image.FromStream(stream))
                            {
                                resizedImage = ResizeImage(tempImage, 1920, 1080);
                            }

                            AddThumbnailImage(resizedImage, null, p);
                            resizedImage = null;
                            _newImagePaths.Add(p);
                        }
                        catch (Exception ex)
                        {
                            if (resizedImage != null)
                                resizedImage.Dispose();
                            MessageBox.Show($"{Path.GetFileName(p)} yüklenirken hata oluştu:\n{ex.Message}\nLütfen farklı bir resim seçin.", "Resim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        // --- YARDIMCI METOT: RESMİ YENİDEN BOYUTLANDIR ---
        private Image ResizeImage(Image imgToResize, int maxWidth, int maxHeight)
        {
            // Resim zaten küçükse dokunma
            if (imgToResize.Width <= maxWidth && imgToResize.Height <= maxHeight)
                return new Bitmap(imgToResize);

            int destWidth, destHeight;

            // En-Boy oranını koru
            double ratio = (double)imgToResize.Width / imgToResize.Height;
            if (imgToResize.Width > imgToResize.Height)
            {
                destWidth = maxWidth;
                destHeight = (int)(maxWidth / ratio);
            }
            else
            {
                destHeight = maxHeight;
                destWidth = (int)(maxHeight * ratio);
            }

            Bitmap b = new Bitmap(destWidth, destHeight);
            using (Graphics g = Graphics.FromImage((Image)b))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
            }
            return b;
        }

        private void AddThumbnailImage(Image img, int? existingId, string newPath)
        {
            var container = new Panel { Width = 90, Height = 100, Margin = new Padding(5), BackColor = inputBg };
            var pic = new PictureBox { Image = img, SizeMode = PictureBoxSizeMode.Zoom, Width = 85, Height = 80, Location = new Point(0, 0) };
            container.Controls.Add(pic);

            var btnX = new Button { Text = "X", Size = new Size(20, 20), Location = new Point(65, 0), BackColor = Color.IndianRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
            btnX.FlatAppearance.BorderSize = 0;
            btnX.Click += (s, e) =>
            {
                if (existingId.HasValue) _imagesToDeleteIds.Add(existingId.Value);
                else if (newPath != null) _newImagePaths.Remove(newPath);
                if (pic.Image != null)
                {
                    pic.Image.Dispose();
                    pic.Image = null;
                }
                flowLayoutImages.Controls.Remove(container);
                container.Dispose();
            };
            container.Controls.Add(btnX);
            btnX.BringToFront();
            flowLayoutImages.Controls.Add(container);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Başlık gerekli."); return; }
            if (string.IsNullOrEmpty(txtPrice.Text)) { MessageBox.Show("Fiyat gerekli."); return; }
            if (cmbDistrict.SelectedValue == null || cmbNeighborhood.SelectedValue == null) { MessageBox.Show("İlçe ve mahalle seçin."); return; }

            string rawPrice = "";
            foreach (char c in txtPrice.Text) if (char.IsDigit(c)) rawPrice += c;
            if (!decimal.TryParse(rawPrice, out decimal price))
            {
                MessageBox.Show("Geçerli bir fiyat girin.", "Geçersiz fiyat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var a = new Apartment { Id = _apartment == null ? 0 : _apartment.Id };
            a.DistrictId = (int)cmbDistrict.SelectedValue;
            a.NeighborhoodId = (int)cmbNeighborhood.SelectedValue;
            a.Price = price;
            a.Title = txtTitle.Text.Trim();
            a.NetM2 = (int)numNetM2.Value;
            a.GrossM2 = (int)numGrossM2.Value;
            a.RoomCount = cmbRoomCount.SelectedItem?.ToString();
            a.Floor = (int)numFloor.Value;
            a.Description = txtDescription.Text;

            a.AramaTipi = cmbAramaTipi.SelectedItem?.ToString() ?? "Satılık";

            a.EsyaliMi = chkEsyali.Checked;
            a.TaksitliMi = chkTaksitli.Checked;
            a.Asansorlu = chkAsansor.Checked;
            a.Otoparkli = chkOtopark.Checked;
            a.Balkonlu = chkBalkon.Checked;
            a.Depolu = chkDepo.Checked;
            a.Bahceli = chkBahce.Checked;
            a.KrediyeUygun = chkKredi.Checked;

            if (_apartment == null)
            {
                try
                {
                    _service.AddApartment(a, _newImagePaths);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Daire kaydedilemedi:\n{ex.Message}", "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                try
                {
                    _service.UpdateApartment(a, _newImagePaths, _imagesToDeleteIds);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Daire kaydedilemedi:\n{ex.Message}", "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}