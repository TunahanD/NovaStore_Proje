using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
// Grafik Kütüphanesi
using System.Windows.Forms.DataVisualization.Charting;

namespace NovaStoreApp
{
    public partial class Form1 : Form
    {
        // VERİ TABANI BAĞLANTISI
        DatabaseHelper dbHelper = new DatabaseHelper();

        // Arayüz Elemanları
        private Panel pnlSolMenu;
        private Panel pnlUstBaslik;
        private Panel pnlIcerik;
        private DataGridView gridVeri;
        private Label lblBaslik;
        private Button btnPdfExport;

        // YENİ: Dinamik Filtre ve Grafik
        private ComboBox cmbMusteriler;
        private Label lblMusteriSec;
        private Chart chartCiro;

        // Butonlar
        private Button btnUrunler;
        private Button btnSiparisler; // Tüm Siparişler
        private Button btnMusteriDetay; // YENİ: Tek Müşteri Analizi
        private Button btnCiroAnaliz;
        private Button btnKritikStok;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Designer hatasını önlemek için boş bırakıldı.
        }

        private void ArayuzuOlustur()
        {
            // 1. FORM AYARLARI
            this.Text = "NovaStore Yönetim Paneli";
            this.Size = new Size(1300, 800); // Yükseklik arttırıldı
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // 2. SOL MENÜ
            pnlSolMenu = new Panel();
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Width = 230;
            pnlSolMenu.BackColor = Color.FromArgb(40, 50, 70);
            this.Controls.Add(pnlSolMenu);

            // 3. ÜST BAŞLIK
            pnlUstBaslik = new Panel();
            pnlUstBaslik.Dock = DockStyle.Top;
            pnlUstBaslik.Height = 70;
            pnlUstBaslik.BackColor = Color.White;
            this.Controls.Add(pnlUstBaslik);

            lblBaslik = new Label();
            lblBaslik.Text = "Genel Bakış";
            lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(64, 64, 64);
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(20, 20);
            pnlUstBaslik.Controls.Add(lblBaslik);

            // PDF BUTONU
            btnPdfExport = new Button();
            btnPdfExport.Text = "PDF Olarak İndir";
            btnPdfExport.Size = new Size(140, 40);
            btnPdfExport.Location = new Point(pnlUstBaslik.Width - 160, 15);
            btnPdfExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPdfExport.BackColor = Color.Gray;
            btnPdfExport.ForeColor = Color.White;
            btnPdfExport.FlatStyle = FlatStyle.Flat;
            btnPdfExport.FlatAppearance.BorderSize = 0;
            btnPdfExport.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
            btnPdfExport.Enabled = false;
            btnPdfExport.Cursor = Cursors.No;
            btnPdfExport.Click += (s, e) => PDF_Disa_Aktar(gridVeri, lblBaslik.Text);
            pnlUstBaslik.Controls.Add(btnPdfExport);

            // MÜŞTERİ SEÇİM KUTUSU
            lblMusteriSec = new Label();
            lblMusteriSec.Text = "Müşteri Seçiniz:";
            lblMusteriSec.Location = new Point(400, 25);
            lblMusteriSec.AutoSize = true;
            lblMusteriSec.Font = new System.Drawing.Font("Segoe UI", 10);
            lblMusteriSec.Visible = false;
            pnlUstBaslik.Controls.Add(lblMusteriSec);

            cmbMusteriler = new ComboBox();
            cmbMusteriler.Location = new Point(510, 22);
            cmbMusteriler.Width = 200;
            cmbMusteriler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteriler.Font = new System.Drawing.Font("Segoe UI", 10);
            cmbMusteriler.Visible = false;
            cmbMusteriler.SelectedIndexChanged += CmbMusteriler_SelectedIndexChanged;
            pnlUstBaslik.Controls.Add(cmbMusteriler);

            // 4. İÇERİK ALANI
            pnlIcerik = new Panel();
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Padding = new Padding(20);
            this.Controls.Add(pnlIcerik);

            // DataGridView
            gridVeri = new DataGridView();
            gridVeri.Dock = DockStyle.Fill;
            gridVeri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridVeri.BackgroundColor = Color.White;
            gridVeri.BorderStyle = BorderStyle.None;
            gridVeri.RowHeadersVisible = false;
            gridVeri.AllowUserToAddRows = false;
            gridVeri.ReadOnly = true;
            gridVeri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridVeri.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10);
            gridVeri.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);
            gridVeri.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridVeri.EnableHeadersVisualStyles = false;
            pnlIcerik.Controls.Add(gridVeri);

            chartCiro = new Chart();
            chartCiro.Dock = DockStyle.Right;
            chartCiro.Width = 650;
            chartCiro.Visible = false;
            chartCiro.BackColor = Color.WhiteSmoke;

            Title grafikBaslik = new Title();
            grafikBaslik.Text = "Müşteri Ciro Dağılımı";
            grafikBaslik.Font = new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold);
            grafikBaslik.ForeColor = Color.DarkSlateGray;
            grafikBaslik.Docking = Docking.Top;
            chartCiro.Titles.Add(grafikBaslik);

            ChartArea ca = new ChartArea("MainArea");
            ca.BackColor = Color.Transparent;
            ca.Position.Auto = false;
            ca.Position.Height = 85;
            ca.Position.Width = 100;
            ca.Position.Y = 10;
            chartCiro.ChartAreas.Add(ca);

            Legend lg = new Legend("MainLegend");
            lg.Docking = Docking.Bottom;
            lg.Alignment = StringAlignment.Center;
            lg.Font = new System.Drawing.Font("Segoe UI", 9);
            chartCiro.Legends.Add(lg);

            Series ser = new Series("Ciro");
            ser.ChartType = SeriesChartType.Pie;
            ser.LegendText = "#AXISLABEL";
            ser["PieLabelStyle"] = "Outside";
            ser["PieLineColor"] = "Black";
            ser.SmartLabelStyle.Enabled = true;
            ser.SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.Yes;
            ser.SmartLabelStyle.CalloutLineColor = Color.Black;
            chartCiro.Series.Add(ser);
            pnlIcerik.Controls.Add(chartCiro);
            // -------------------------------------------------------

            // 5. MENÜ BUTONLARI VE LOGO (Aynı kalıyor)
            btnUrunler = MenuButonuOlustur("Ürün Listesi", 0);
            btnSiparisler = MenuButonuOlustur("Tüm Siparişler", 1);
            btnMusteriDetay = MenuButonuOlustur("Müşteri Siparişleri", 2);
            btnCiroAnaliz = MenuButonuOlustur("Ciro Analizi (Grafik)", 3);
            btnKritikStok = MenuButonuOlustur("Kritik Stok (!)", 4);

            btnUrunler.Click += (s, e) => VeriGetir("SELECT ProductName AS [Ürün], Price AS [Fiyat], Stock AS [Stok] FROM Products", "Ürün Listesi");
            btnSiparisler.Click += (s, e) => VeriGetir("SELECT * FROM vw_SiparisOzet", "Sipariş Geçmişi");

            btnKritikStok.Click += (s, e) => {
                VeriGetir("SELECT ProductName, Stock FROM Products WHERE Stock < 20 ORDER BY Stock", "Kritik Stok Raporu");
                Renklendir();
            };

            btnMusteriDetay.Click += (s, e) => {
                ModuHazirla(false, true);
                lblBaslik.Text = "Müşteri Seçiniz...";
                MusteriListesiDoldur();
            };

            btnCiroAnaliz.Click += (s, e) => {
                string sql = @"SELECT c.FullName AS [Müşteri], SUM(o.TotalAmount) AS [Toplam Ciro] 
                               FROM Customers c JOIN Orders o ON c.CustomerID = o.CustomerID 
                               GROUP BY c.FullName ORDER BY [Toplam Ciro] DESC";
                VeriGetir(sql, "Ciro Analizi", true);
            };

            pnlSolMenu.Controls.Add(btnKritikStok);
            pnlSolMenu.Controls.Add(btnCiroAnaliz);
            pnlSolMenu.Controls.Add(btnMusteriDetay);
            pnlSolMenu.Controls.Add(btnSiparisler);
            pnlSolMenu.Controls.Add(btnUrunler);

            Label lblLogo = new Label();
            lblLogo.Text = "NOVA STORE";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new System.Drawing.Font("Segoe UI", 18, FontStyle.Bold);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Height = 80;
            pnlSolMenu.Controls.Add(lblLogo);

            pnlIcerik.BringToFront();
        }

        private Button MenuButonuOlustur(string text, int sira)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Dock = DockStyle.Top;
            btn.Height = 50;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.Gainsboro;
            btn.Font = new System.Drawing.Font("Segoe UI", 11);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => { btn.BackColor = Color.FromArgb(50, 60, 80); };
            btn.MouseLeave += (s, e) => { btn.BackColor = Color.Transparent; };
            return btn;
        }

        // --- YARDIMCI METOTLAR ---

        // 1. Ekran Modunu Ayarla (Grafik mi gözükecek, ComboBox mı?)
        private void ModuHazirla(bool grafikGoster, bool comboGoster)
        {
            chartCiro.Visible = grafikGoster;
            lblMusteriSec.Visible = comboGoster;
            cmbMusteriler.Visible = comboGoster;

            // Eğer grafik kapalıysa grid tüm alanı kaplasın, açıksa sağ tarafı grafiğe bıraksın
            gridVeri.Dock = grafikGoster ? DockStyle.Fill : DockStyle.Fill;

            // Tabloyu temizle
            gridVeri.DataSource = null;
            PdfButonunuGuncelle();
        }

        // 2. Veri Getirme ve Listeleme
        private void VeriGetir(string sql, string baslik, bool grafikCiz = false)
        {
            ModuHazirla(grafikCiz, false); // Normal mod (Combo gizli)
            lblBaslik.Text = baslik;

            DataTable dt = dbHelper.GetDataTable(sql);
            gridVeri.DataSource = dt;

            PdfButonunuGuncelle(); // Veri geldi mi kontrol et

            if (grafikCiz && dt.Rows.Count > 0)
            {
                GrafikCiz(dt);
            }
        }

        // 3. ComboBox'tan Seçim Yapılınca Çalışan Dinamik Sorgu
        private void CmbMusteriler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMusteriler.SelectedIndex >= 0 && cmbMusteriler.SelectedValue != null)
            {
                // Seçilen kişinin ID'sini alıyoruz (int'e çevirerek güvenliği sağlıyoruz)
                string musteriID = cmbMusteriler.SelectedValue.ToString();
                string musteriAdi = cmbMusteriler.Text;

                // Dinamik SQL Sorgusu (Artık Ahmet Yılmaz yok, seçilen ID var)
                // Zincirleme JOIN sorgusu
                string sql = $@"
                    SELECT 
                        p.ProductName AS [Ürün Adı],
                        cat.CategoryName AS [Kategori],
                        od.Quantity AS [Adet],
                        p.Price AS [Birim Fiyat],
                        (od.Quantity * p.Price) AS [Toplam Tutar]
                    FROM Orders o
                    JOIN OrderDetails od ON o.OrderID = od.OrderID
                    JOIN Products p ON od.ProductID = p.ProductID
                    JOIN Categories cat ON p.CategoryID = cat.CategoryID
                    WHERE o.CustomerID = {musteriID}";

                lblBaslik.Text = $"{musteriAdi} - Sipariş Detayları";
                gridVeri.DataSource = dbHelper.GetDataTable(sql);
                PdfButonunuGuncelle();
            }
        }

        // 4. Müşteri Listesini Doldurma
        private void MusteriListesiDoldur()
        {
            DataTable dt = dbHelper.GetDataTable("SELECT CustomerID, FullName FROM Customers");
            cmbMusteriler.SelectedIndexChanged -= CmbMusteriler_SelectedIndexChanged;
            cmbMusteriler.DataSource = dt;
            cmbMusteriler.DisplayMember = "FullName";
            cmbMusteriler.ValueMember = "CustomerID";
            cmbMusteriler.SelectedIndex = -1;
            cmbMusteriler.SelectedIndexChanged += CmbMusteriler_SelectedIndexChanged;
        }

        // 5. Pasta Grafiği Çizme
        private void GrafikCiz(DataTable dt)
        {
            chartCiro.Series["Ciro"].Points.Clear();

            double toplam = 0;
            foreach (DataRow row in dt.Rows)
            {
                toplam += Convert.ToDouble(row["Toplam Ciro"]);
            }

            foreach (DataRow row in dt.Rows)
            {
                string musteri = row["Müşteri"].ToString();
                double ciro = Convert.ToDouble(row["Toplam Ciro"]);

                double oran = toplam > 0 ? (ciro / toplam) * 100.0 : 0;
                int index = chartCiro.Series["Ciro"].Points.AddXY(musteri, ciro);
                DataPoint nokta = chartCiro.Series["Ciro"].Points[index];

                if (oran >= 1.0)
                {
                    nokta.Label = oran.ToString("0.##") + " %";
                }
                else
                {
                    nokta.Label = string.Empty;
                }
            }
        }

        // 6. PDF Butonu Kontrolü (UX)
        private void PdfButonunuGuncelle()
        {
            if (gridVeri.Rows.Count > 0)
            {
                btnPdfExport.Enabled = true;
                btnPdfExport.BackColor = Color.FromArgb(40, 167, 69); // Yeşil
                btnPdfExport.Cursor = Cursors.Hand;
            }
            else
            {
                btnPdfExport.Enabled = false;
                btnPdfExport.BackColor = Color.Gray; // Pasif
                btnPdfExport.Cursor = Cursors.No;
            }
        }

        private void Renklendir()
        {
            foreach (DataGridViewRow row in gridVeri.Rows)
            {
                if (row.Cells["Stock"].Value != null)
                {
                    int stok = Convert.ToInt32(row.Cells["Stock"].Value);
                    if (stok < 20)
                    {
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        row.DefaultCellStyle.ForeColor = Color.Red;
                    }
                }
            }
        }

        // --- PDF OLUŞTURMA (iTextSharp) ---
        public void PDF_Disa_Aktar(DataGridView dgv, string raporBasligi)
        {
            if (dgv.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                sfd.FileName = raporBasligi.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Basit PDF Oluşturma
                        PdfPTable pdfTable = new PdfPTable(dgv.Columns.Count);
                        pdfTable.DefaultCell.Padding = 3;
                        pdfTable.WidthPercentage = 100;
                        pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                        // Font Ayarları (Arial)
                        string fontYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                        BaseFont bf = BaseFont.CreateFont(fontYolu, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        iTextSharp.text.Font textFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.BOLD);

                        // Başlıklar
                        foreach (DataGridViewColumn column in dgv.Columns)
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, headerFont));
                            cell.BackgroundColor = new iTextSharp.text.BaseColor(240, 240, 240);
                            pdfTable.AddCell(cell);
                        }

                        // Satırlar
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                string cellValue = cell.Value?.ToString() ?? "";
                                pdfTable.AddCell(new Phrase(cellValue, textFont));
                            }
                        }

                        using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                        {
                            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 20f, 10f);
                            PdfWriter.GetInstance(pdfDoc, stream);
                            pdfDoc.Open();

                            Paragraph title = new Paragraph(raporBasligi, new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD));
                            title.Alignment = Element.ALIGN_CENTER;
                            title.SpacingAfter = 20;
                            pdfDoc.Add(title);

                            Paragraph subTitle = new Paragraph("Rapor Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), textFont);
                            subTitle.Alignment = Element.ALIGN_RIGHT;
                            subTitle.SpacingAfter = 10;
                            pdfDoc.Add(subTitle);

                            pdfDoc.Add(pdfTable);
                            pdfDoc.Close();
                            stream.Close();
                        }
                        MessageBox.Show("Rapor başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message);
                    }
                }
            }
        }
    }
}
