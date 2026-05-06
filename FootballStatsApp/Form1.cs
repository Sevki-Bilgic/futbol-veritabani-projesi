using System.Data;
using System.Data.SqlClient;

namespace FootballStatsApp
{
    public partial class Form1 : Form
    {
        List<PictureBox> oyuncuFormalari = new List<PictureBox>();
        List<Label> oyuncuIsimleri = new List<Label>();
        List<Label> oyuncuNumaralari = new List<Label>();
        private bool layoutEventsRegistered;
        
        private void ListeleriDoldur()
        {
            string connectionString = Database.ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();


                    SqlCommand cmdTakim = new SqlCommand("SELECT takimAdi FROM takimlar", connection);
                    SqlDataReader drTakim = cmdTakim.ExecuteReader();

                    cmbTakim.Items.Clear();
                    cmbTransferTakim.Items.Clear();
                    cmbTakim.Items.Add("Hepsi");

                    while (drTakim.Read())
                    {
                        cmbTakim.Items.Add(drTakim[0].ToString());
                        cmbTransferTakim.Items.Add(drTakim[0].ToString());
                    }
                    drTakim.Close();

                    SqlCommand cmdOyuncu = new SqlCommand("SELECT (Ad + ' ' + Soyad) FROM v_OyuncuDetay", connection);
                    SqlDataReader drOyuncu = cmdOyuncu.ExecuteReader();

                    cmbTransferOyuncu.Items.Clear();

                    while (drOyuncu.Read())
                    {
                        cmbTransferOyuncu.Items.Add(drOyuncu[0].ToString());
                    }
                    drOyuncu.Close();


                    SqlCommand cmdMevki = new SqlCommand("SELECT DISTINCT Mevki FROM v_OyuncuDetay WHERE Mevki IS NOT NULL", connection);
                    SqlDataReader drMevki = cmdMevki.ExecuteReader();

                    cmbMevki.Items.Clear();
                    cmbMevki.Items.Add("Hepsi");
                    while (drMevki.Read())
                    {
                        cmbMevki.Items.Add(drMevki[0].ToString());
                    }
                    drMevki.Close();


                    SqlCommand cmdUyruk = new SqlCommand("SELECT DISTINCT Uyruk FROM v_OyuncuDetay WHERE Uyruk IS NOT NULL", connection);
                    SqlDataReader drUyruk = cmdUyruk.ExecuteReader();

                    cmbUyruk.Items.Clear();
                    cmbUyruk.Items.Add("Hepsi");

                    while (drUyruk.Read())
                    {
                        cmbUyruk.Items.Add(drUyruk[0].ToString());
                    }
                    drUyruk.Close();
                }



                catch (Exception ex)
                {
                    MessageBox.Show("Listeler doldurulurken hata oluştu: " + ex.Message);
                }
            }
        }
        private void TaktikTahtasiniKur()
        {
            // Ekranda eski kalıntı varsa temizleyelim
            oyuncuFormalari.Clear();
            oyuncuIsimleri.Clear();
            oyuncuNumaralari.Clear();

            for (int i = 1; i <= 11; i++)
            {
                // Formayı (PictureBox) yaratıyoruz
                PictureBox picForma = new PictureBox();
                picForma.Name = "picOyuncu" + i;
                picForma.Size = new Size(125, 125); // Formanın boyutu
                picForma.BackColor = Color.Transparent;
                picForma.SizeMode = PictureBoxSizeMode.Zoom;

                // Oyuncu ismini (Label) yaratıyoruz
                Label lblIsim = new Label();
                lblIsim.Name = "lblOyuncu" + i;
                lblIsim.Text = "Oyuncu " + i; // Şimdilik böyle yazsın
                lblIsim.AutoSize = true;
                lblIsim.BackColor = Color.Transparent;
                lblIsim.ForeColor = Color.Yellow; // Yazı rengi
                lblIsim.Font = new Font("Segoe UI", 11, FontStyle.Bold);


                // Yarattığımız bu formayı ve ismi tabPage4'ün (Sahanın) içine ekliyoruz
                tabPage4.Controls.Add(picForma);
                tabPage4.Controls.Add(lblIsim);

                // Kutu ve yazıyı en öne getiriyoruz (Sahanın arkasında kalmasınlar)
                picForma.BringToFront();
                lblIsim.BringToFront();

                // İleride yerlerini değiştirebilmek için listeye kaydediyoruz
                oyuncuFormalari.Add(picForma);
                oyuncuIsimleri.Add(lblIsim);

                // ... (picForma ve lblIsim ayarları senin yazdığın gibi kalacak) ...

                // 1. FORMAYA TIKLAMA SENSÖRÜ TAKIYORUZ:
                picForma.Click += SahadakiOyuncu_Click;

                // 2. FORMA SIRTI İÇİN NUMARA ETİKETİ:
                Label lblNumara = new Label();
                lblNumara.Name = "lblNumara" + i;
                lblNumara.Text = ""; // Başlangıçta boş
                lblNumara.AutoSize = false;
                lblNumara.Size = picForma.Size; // Formayla aynı boyutta yapıyoruz ki yazıyı tam ortalayalım
                lblNumara.TextAlign = ContentAlignment.MiddleCenter;

                // Forma numarası fontu! "Impact" fontu gerçek jilet forması numarası gibi durur:
                lblNumara.Font = new Font("Impact", 22, FontStyle.Regular);
                lblNumara.ForeColor = Color.White;
                lblNumara.BackColor = Color.Transparent;

                // KRAL NOKTA: ŞEFFAFLIK HİLESİ!
                // Etiketin 'Parent'ı olarak formayı ayarlıyoruz. Böylece formanın tam üstüne şeffaf yapışıyor.
                lblNumara.Parent = picForma;
                lblNumara.Location = new Point(0, -5); // Tam ortaya oturtma ayarı (sayıyla milimetrik oynayabilirsin)

                // Kullanıcı formaya değil de tam numaranın üstüne tıklarsa diye numaraya da sensör takıyoruz:
                lblNumara.Click += SahadakiOyuncu_Click;

                oyuncuNumaralari.Add(lblNumara);
            }
            try
            {
                string klasor = Application.StartupPath + "\\Formalar\\";
                oyuncuFormalari[0].Image = Image.FromFile(klasor + "kaleci.png");
                oyuncuFormalari[0].BackColor = Color.Transparent;
            }
            catch
            {
                // Eğer kaleci resmi bulunamazsa çökmesin, turuncu kutu olarak kalsın
                oyuncuFormalari[0].BackColor = Color.Orange;
            }
        }

        private void SahadakiOyuncu_Click(object sender, EventArgs e)
        {
            Control tiklanan = sender as Control;
            PictureBox secilenForma = null;

            if (tiklanan is PictureBox) secilenForma = (PictureBox)tiklanan;
            else if (tiklanan is Label) secilenForma = (PictureBox)tiklanan.Parent;

            if (secilenForma == null) return;

            // Tıklanan formanın sırasını bul
            int index = oyuncuFormalari.IndexOf(secilenForma);

            // 1. Tıklanan kutunun altındaki ilk ismi (Örn: "Kaleci" veya "Sağ Bek") yakala
            string tiklananKutuIsmi = oyuncuIsimleri[index].Text;

            // 2. Yeni formumuzu yarat ve içine tıklandığını yolla
            FormOyuncuSec secimEkrani = new FormOyuncuSec(tiklananKutuIsmi);

            // 3. Formu ekranda aç. Kullanıcı birini seçip "Tamam" (OK) diyerek dönerse:
            if (secimEkrani.ShowDialog() == DialogResult.OK)
            {
                // Seçim ekranından gelen İsim ve Numarayı formaya jilet gibi yazdır!
                oyuncuNumaralari[index].Text = secimEkrani.SecilenNumara;
                oyuncuIsimleri[index].Text = secimEkrani.SecilenIsim;
            }
        }

        private void FormaSecenegi_Click(object sender, EventArgs e)
        {
            PictureBox tiklananForma = sender as PictureBox;
            if (tiklananForma == null || tiklananForma.Image == null) return;

            // 1. ADIM: Hangi formaya tıklandığını isminden yakala ve rengi belirle!
            Color numaraRengi = Color.White; // Varsayılan renk

            // Senin sol paneldeki kutularının isimleri (picSecenek1, picSecenek2 vb. ise):
            if (tiklananForma.Name == "picSecenek1") numaraRengi = Color.Black;
            else if (tiklananForma.Name == "picSecenek2") numaraRengi = Color.White;
            else if (tiklananForma.Name == "picSecenek3") numaraRengi = Color.Navy;
            else if (tiklananForma.Name == "picSecenek4") numaraRengi = Color.White;
            // Hangi forma hangi renk olsun istiyorsan yukarıdaki renkleri (Black, Yellow vs.) kendine göre değiştir!

            // 2. ADIM: Sahadaki oyunculara hem formayı giydir, hem numarayı boya!
            for (int i = 1; i <= 10; i++) // Kaleci hariç
            {
                oyuncuFormalari[i].Image = tiklananForma.Image;

                // Forma değiştiği anda, oyuncunun sırtındaki numaranın rengi de o formaya özel renge dönüşsün:
                if (oyuncuNumaralari.Count > i)
                {
                    oyuncuNumaralari[i].ForeColor = numaraRengi;
                }
            }
        }
        private void FormalariYukle()
        {
            try
            {
                // Application.StartupPath demek, "Benim çalıştığım klasöre (.exe'nin yanına) bak" demektir. OneDrive falan dinlemez!
                string klasor = Application.StartupPath + "\\Formalar\\";

                picSecenek1.Image = Image.FromFile(klasor + "forma1.png");
                picSecenek2.Image = Image.FromFile(klasor + "forma2.png");
                picSecenek3.Image = Image.FromFile(klasor + "forma3.png");
                picSecenek4.Image = Image.FromFile(klasor + "forma4.png");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Formalar yüklenemedi! Şantiye hatası: " + ex.Message);
            }


        }
        public Form1()
        {

            InitializeComponent();
            FormalariYukle();
            ListeleriDoldur();
            TaktikTahtasiniKur();
            ConfigureResponsiveLayout();
        }

        private void ConfigureResponsiveLayout()
        {
            Text = "Football Stats App";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 700);
            ClientSize = new Size(1366, 820);
            DoubleBuffered = true;

            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = Point.Empty;
            tabControl1.Name = "tabControlMain";

            tabPage1.Text = "Futbolcu Ara";
            tabPage2.Text = "Transfer";
            tabPage3.Text = "Lig Verileri";
            tabPage4.Text = "Taktik Tahtasi";
            tabPage4.BackgroundImageLayout = ImageLayout.Stretch;

            foreach (TabPage page in tabControl1.TabPages)
            {
                page.Padding = new Padding(18);
            }

            if (!layoutEventsRegistered)
            {
                Resize += (_, _) => ApplyResponsiveLayout();
                tabPage1.Resize += (_, _) => LayoutScoutPage();
                tabPage2.Resize += (_, _) => LayoutTransferPage();
                tabPage3.Resize += (_, _) => LayoutLeaguePage();
                tabPage4.Resize += (_, _) => LayoutTacticPage();
                panel2.Resize += (_, _) => LayoutScoutFilters();
                panel3.Resize += (_, _) => LayoutTransferInputs();
                layoutEventsRegistered = true;
            }

            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            LayoutScoutPage();
            LayoutTransferPage();
            LayoutLeaguePage();
            LayoutTacticPage();
        }

        private void LayoutScoutPage()
        {
            int margin = 18;
            int headerHeight = Math.Clamp(tabPage1.Height / 5, 132, 168);

            panel2.Location = new Point(margin, margin);
            panel2.Size = new Size(Math.Max(100, tabPage1.ClientSize.Width - margin * 2), headerHeight);
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            dgvOyuncular.Location = new Point(margin, panel2.Bottom + 14);
            dgvOyuncular.Size = new Size(
                Math.Max(100, tabPage1.ClientSize.Width - margin * 2),
                Math.Max(160, tabPage1.ClientSize.Height - panel2.Bottom - margin - 14));
            dgvOyuncular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            LayoutScoutFilters();
        }

        private void LayoutScoutFilters()
        {
            int margin = 22;
            int gap = 14;
            int controlTop = 78;
            int controlHeight = 38;
            int buttonWidth = 190;
            int availableWidth = Math.Max(480, panel2.ClientSize.Width - margin * 2 - buttonWidth - gap * 4);
            int fieldWidth = Math.Clamp(availableWidth / 4, 150, 260);

            lblBaslik.Location = new Point(margin, 16);
            lblBaslik.AutoSize = true;

            Control[] fields = { txtArama, cmbTakim, cmbUyruk, cmbMevki };
            for (int i = 0; i < fields.Length; i++)
            {
                fields[i].Location = new Point(margin + i * (fieldWidth + gap), controlTop);
                fields[i].Size = new Size(fieldWidth, controlHeight);
                fields[i].Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            btnFiltrele.Location = new Point(panel2.ClientSize.Width - margin - buttonWidth, controlTop - 2);
            btnFiltrele.Size = new Size(buttonWidth, 44);
            btnFiltrele.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void LayoutTransferPage()
        {
            int margin = 22;
            int panelHeight = Math.Clamp(tabPage2.ClientSize.Height / 3, 220, 280);

            panel3.Location = new Point(margin, margin);
            panel3.Size = new Size(Math.Max(100, tabPage2.ClientSize.Width - margin * 2), panelHeight);
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            dgvTransferGecmisi.Location = new Point(margin, panel3.Bottom + 18);
            dgvTransferGecmisi.Size = new Size(
                Math.Max(100, tabPage2.ClientSize.Width - margin * 2),
                Math.Max(160, tabPage2.ClientSize.Height - panel3.Bottom - margin - 18));
            dgvTransferGecmisi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            LayoutTransferInputs();
        }

        private void LayoutTransferInputs()
        {
            int margin = 24;
            int gap = 22;
            int contentWidth = panel3.ClientSize.Width - margin * 2;
            int fieldWidth = Math.Clamp((contentWidth - gap * 2) / 3, 210, 340);
            int startX = Math.Max(margin, (panel3.ClientSize.Width - (fieldWidth * 3 + gap * 2)) / 2);
            int fieldTop = 112;

            label9.Font = new Font("Segoe UI", Math.Clamp(panel3.ClientSize.Width / 42, 22, 34), FontStyle.Bold);
            label9.AutoSize = true;
            label9.Location = new Point(Math.Max(margin, (panel3.ClientSize.Width - label9.Width) / 2), 24);

            cmbTransferOyuncu.Location = new Point(startX, fieldTop);
            cmbTransferTakim.Location = new Point(startX + fieldWidth + gap, fieldTop);
            txtBonservis.Location = new Point(startX + (fieldWidth + gap) * 2, fieldTop);

            cmbTransferOyuncu.Size = new Size(fieldWidth, 40);
            cmbTransferTakim.Size = new Size(fieldWidth, 40);
            txtBonservis.Size = new Size(fieldWidth, 40);

            btnTransferYap.Size = new Size(Math.Clamp(fieldWidth + 90, 260, 360), 58);
            btnTransferYap.Location = new Point((panel3.ClientSize.Width - btnTransferYap.Width) / 2, fieldTop + 76);
        }

        private void LayoutLeaguePage()
        {
            int margin = 22;
            int gap = 18;
            int topHeight = 54;
            int pageWidth = tabPage3.ClientSize.Width;
            int pageHeight = tabPage3.ClientSize.Height;

            cmbLigSecimi.Location = new Point(margin, margin);
            cmbLigSecimi.Size = new Size(Math.Clamp(pageWidth / 4, 240, 360), 36);
            cmbLigSecimi.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            int contentTop = margin + topHeight + gap;
            int contentHeight = Math.Max(240, pageHeight - contentTop - margin);
            int standingsWidth = Math.Clamp(pageWidth / 3, 360, 520);

            dgvPuanDurumu.Location = new Point(margin, contentTop);
            dgvPuanDurumu.Size = new Size(standingsWidth, contentHeight);
            dgvPuanDurumu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            int rightX = dgvPuanDurumu.Right + gap;
            int rightWidth = Math.Max(420, pageWidth - rightX - margin);
            int cardWidth = Math.Max(200, (rightWidth - gap) / 2);
            int cardHeight = Math.Max(170, (contentHeight - gap) / 2);

            LayoutLeagueCard(label4, dgvGolKralligi, "Gol Kralligi", rightX, contentTop, cardWidth, cardHeight);
            LayoutLeagueCard(label5, dgvAsistKralligi, "Asist Kralligi", rightX + cardWidth + gap, contentTop, cardWidth, cardHeight);
            LayoutLeagueCard(label7, dgvSariKart, "Sari Kart", rightX, contentTop + cardHeight + gap, cardWidth, cardHeight);
            LayoutLeagueCard(label8, dgvKirmiziKart, "Kirmizi Kart", rightX + cardWidth + gap, contentTop + cardHeight + gap, cardWidth, cardHeight);
        }

        private void LayoutLeagueCard(Label title, DataGridView grid, string text, int x, int y, int width, int height)
        {
            title.Text = text;
            title.AutoSize = false;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.Font = new Font("Segoe UI", Math.Clamp(width / 22, 16, 24), FontStyle.Bold);
            title.Location = new Point(x, y);
            title.Size = new Size(width, 38);
            title.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            grid.Location = new Point(x, y + title.Height + 10);
            grid.Size = new Size(width, Math.Max(80, height - title.Height - 10));
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void LayoutTacticPage()
        {
            int pageWidth = tabPage4.ClientSize.Width;
            int pageHeight = tabPage4.ClientSize.Height;
            int leftWidth = Math.Clamp(pageWidth / 5, 260, 360);
            int rightWidth = Math.Clamp(pageWidth / 5, 240, 360);

            panel1.Location = Point.Empty;
            panel1.Size = new Size(leftWidth, pageHeight);
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            label3.AutoSize = false;
            label3.TextAlign = ContentAlignment.MiddleLeft;
            label3.Font = new Font("Segoe UI", Math.Clamp(rightWidth / 13, 18, 28), FontStyle.Bold);
            label3.Location = new Point(pageWidth - rightWidth + 18, 18);
            label3.Size = new Size(rightWidth - 36, 46);
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            flpKayitlar.Location = new Point(pageWidth - rightWidth + 18, label3.Bottom + 12);
            flpKayitlar.Size = new Size(rightWidth - 36, Math.Max(120, pageHeight - label3.Bottom - 30));
            flpKayitlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;

            LayoutPreferencePanel();
            ApplyFormationLayout(cmbDizilis.Text);
        }

        private void LayoutPreferencePanel()
        {
            int margin = 22;
            int panelWidth = panel1.ClientSize.Width;
            int pictureSize = Math.Clamp(panelWidth / 4, 70, 100);
            int firstColumn = margin + 12;
            int secondColumn = firstColumn + pictureSize + 36;

            label6.AutoSize = false;
            label6.TextAlign = ContentAlignment.MiddleCenter;
            label6.Font = new Font("Segoe UI", Math.Clamp(panelWidth / 13, 20, 30), FontStyle.Bold);
            label6.Location = new Point(margin, 18);
            label6.Size = new Size(panelWidth - margin * 2, 44);

            label1.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            label1.Location = new Point(margin, 96);
            cmbDizilis.Location = new Point(margin, 145);
            cmbDizilis.Size = new Size(panelWidth - margin * 2, 36);

            label2.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            label2.Location = new Point(margin, 226);

            picSecenek1.Location = new Point(firstColumn, 286);
            picSecenek2.Location = new Point(secondColumn, 286);
            picSecenek3.Location = new Point(firstColumn, 286 + pictureSize + 34);
            picSecenek4.Location = new Point(secondColumn, 286 + pictureSize + 34);

            foreach (PictureBox pictureBox in new[] { picSecenek1, picSecenek2, picSecenek3, picSecenek4 })
            {
                pictureBox.Size = new Size(pictureSize, pictureSize + 12);
            }

            int buttonY = Math.Max(520, panel1.ClientSize.Height - 96);
            int buttonWidth = Math.Max(104, (panelWidth - margin * 2 - 18) / 2);
            btnSifirla.Location = new Point(margin, buttonY);
            btnKaydet.Location = new Point(margin + buttonWidth + 18, buttonY);
            btnSifirla.Size = new Size(buttonWidth, 54);
            btnKaydet.Size = new Size(buttonWidth, 54);
        }

        private Rectangle GetFieldBounds()
        {
            int left = panel1.Right + 18;
            int right = flpKayitlar.Left - 18;
            int top = 24;
            int bottom = tabPage4.ClientSize.Height - 28;

            if (right - left < 360)
            {
                left = Math.Min(tabPage4.ClientSize.Width / 4, panel1.Right + 8);
                right = Math.Max(left + 360, tabPage4.ClientSize.Width - 24);
            }

            return new Rectangle(left, top, Math.Max(360, right - left), Math.Max(420, bottom - top));
        }

        private void ApplyFormationLayout(string formation)
        {
            if (oyuncuFormalari.Count < 11) return;

            (int Index, float X, float Y, string Role)[] positions = formation switch
            {
                "4-3-3" => new[]
                {
                    (0, .50f, .06f, "Kaleci"),
                    (1, .16f, .26f, "Sag Bek"), (2, .36f, .23f, "Stoper"), (3, .64f, .23f, "Stoper"), (4, .84f, .26f, "Sol Bek"),
                    (5, .28f, .47f, "Merkez Orta Saha"), (6, .50f, .41f, "Defansif Orta Saha"), (7, .72f, .47f, "Merkez Orta Saha"),
                    (8, .22f, .72f, "Sag Kanat"), (9, .50f, .78f, "Santrafor"), (10, .78f, .72f, "Sol Kanat")
                },
                "4-2-4" => new[]
                {
                    (0, .50f, .06f, "Kaleci"),
                    (1, .16f, .26f, "Sag Bek"), (2, .36f, .23f, "Stoper"), (3, .64f, .23f, "Stoper"), (4, .84f, .26f, "Sol Bek"),
                    (5, .38f, .48f, "Merkez Orta Saha"), (6, .62f, .48f, "Merkez Orta Saha"),
                    (7, .18f, .74f, "Sag Kanat"), (8, .40f, .80f, "Santrafor"), (9, .60f, .80f, "Santrafor"), (10, .82f, .74f, "Sol Kanat")
                },
                "3-5-2" => new[]
                {
                    (0, .50f, .06f, "Kaleci"),
                    (1, .30f, .25f, "Stoper"), (2, .50f, .22f, "Stoper"), (3, .70f, .25f, "Stoper"),
                    (4, .15f, .47f, "Sag Kanat"), (5, .34f, .43f, "Merkez Orta Saha"), (6, .50f, .38f, "Defansif Orta Saha"),
                    (7, .66f, .43f, "Merkez Orta Saha"), (8, .85f, .47f, "Sol Kanat"),
                    (9, .40f, .76f, "Santrafor"), (10, .60f, .76f, "Santrafor")
                },
                "3-4-3" => new[]
                {
                    (0, .50f, .06f, "Kaleci"),
                    (1, .30f, .25f, "Stoper"), (2, .50f, .22f, "Stoper"), (3, .70f, .25f, "Stoper"),
                    (4, .18f, .47f, "Sag Kanat Bek"), (5, .38f, .47f, "Merkez Orta Saha"), (6, .62f, .47f, "Merkez Orta Saha"), (7, .82f, .47f, "Sol Kanat Bek"),
                    (8, .22f, .74f, "Sag Kanat"), (9, .50f, .80f, "Santrafor"), (10, .78f, .74f, "Sol Kanat")
                },
                _ => new[]
                {
                    (0, .50f, .06f, "Kaleci"),
                    (1, .16f, .27f, "Sag Bek"), (2, .36f, .24f, "Stoper"), (3, .64f, .24f, "Stoper"), (4, .84f, .27f, "Sol Bek"),
                    (5, .38f, .45f, "Defansif Orta Saha"), (6, .62f, .45f, "Defansif Orta Saha"),
                    (7, .18f, .66f, "Sag Kanat"), (8, .50f, .62f, "Ofansif Orta Saha"), (9, .82f, .66f, "Sol Kanat"),
                    (10, .50f, .82f, "Santrafor")
                }
            };

            foreach (var position in positions)
            {
                PlacePlayer(position.Index, position.X, position.Y, position.Role);
            }
        }

        private void PlacePlayer(int index, float xPercent, float yPercent, string role)
        {
            Rectangle field = GetFieldBounds();
            int size = Math.Clamp(Math.Min(field.Width / 8, field.Height / 7), 56, 108);
            PictureBox forma = oyuncuFormalari[index];

            forma.Size = new Size(size, size);
            forma.Left = field.Left + (int)(field.Width * xPercent) - size / 2;
            forma.Top = field.Top + (int)(field.Height * yPercent) - size / 2;

            if (oyuncuNumaralari.Count > index)
            {
                oyuncuNumaralari[index].Size = forma.Size;
                oyuncuNumaralari[index].Location = new Point(0, -4);
                oyuncuNumaralari[index].Font = new Font("Impact", Math.Clamp(size / 4, 16, 26), FontStyle.Regular);
            }

            oyuncuIsimleri[index].Text = role;
            oyuncuIsimleri[index].Font = new Font("Segoe UI", Math.Clamp(size / 8, 9, 12), FontStyle.Bold);
            LabelHizala(forma, oyuncuIsimleri[index]);
            forma.BringToFront();
            oyuncuIsimleri[index].BringToFront();
        }

        private void btnGetir_Click(object sender, EventArgs e)
        {


            string connectionString = Database.ConnectionString;


            string query = "SELECT * FROM v_OyuncuDetay";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();

                    connection.Open();
                    adapter.Fill(dt);
                    dgvOyuncular.DataSource = dt;


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı ile iletişim kurulurken bir hata oluştu:\n" + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cmbTakim_Enter(object sender, EventArgs e)
        {
            if (cmbTakim.Text == "Takım Seçin...")
            {
                cmbTakim.Text = "";
            }
        }

        private void cmbTakim_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbTakim.Text))
            {
                cmbTakim.Text = "Takım Seçin...";
            }
        }
        private void cmbMevki_Enter(object sender, EventArgs e)
        {
            if (cmbMevki.Text == "Mevki Seçin...")
            {
                cmbMevki.Text = "";
            }
        }

        private void cmbMevki_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbMevki.Text))
            {
                cmbMevki.Text = "Mevki Seçin...";
            }
        }
        private void cmbUyruk_Enter(object sender, EventArgs e)
        {
            if (cmbUyruk.Text == "Uyruk Seçin...")
            {
                cmbUyruk.Text = "";
            }
        }

        private void cmbUyruk_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbUyruk.Text))
            {
                cmbUyruk.Text = "Uyruk Seçin...";
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            string connectionString = Database.ConnectionString;


            string query = "SELECT * FROM v_OyuncuDetay WHERE 1=1";


            if (!string.IsNullOrWhiteSpace(txtArama.Text) && txtArama.Text != "Oyuncu Ara...")
            {
                query += " AND (Ad LIKE '%" + txtArama.Text + "%' OR Soyad LIKE '%" + txtArama.Text + "%')";
            }


            if (!string.IsNullOrWhiteSpace(cmbMevki.Text) && cmbMevki.Text != "Hepsi" && cmbMevki.Text != "Mevki Seçin...")
            {
                query += " AND Mevki = '" + cmbMevki.Text + "'";
            }


            if (!string.IsNullOrWhiteSpace(cmbUyruk.Text) && cmbUyruk.Text != "Hepsi" && cmbUyruk.Text != "Uyruk Seçin...")
            {
                query += " AND Uyruk = '" + cmbUyruk.Text + "'";
            }


            if (!string.IsNullOrWhiteSpace(cmbTakim.Text) && cmbTakim.Text != "Hepsi" && cmbTakim.Text != "Takım Seçin...")
            {
                query += " AND Takim = '" + cmbTakim.Text + "'";
            }


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();

                    connection.Open();
                    adapter.Fill(dt);


                    dgvOyuncular.DataSource = dt;
                    if (dgvOyuncular.Columns.Contains("OyuncuID"))
                    {
                        dgvOyuncular.Columns["OyuncuID"].Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Filtreleme sırasında hata oluştu:\n" + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void TransferGecmisiniYenile()
        {
            string connectionString = Database.ConnectionString;


            string query = @"
        SELECT 
            (o.Ad + ' ' + o.Soyad) AS [Futbolcu],
            e_takim.takimAdi AS [Eski Takım],
            y_takim.takimAdi AS [Yeni Takım],
            tg.bonservis_bedeli AS [Bonservis (€)],
            tg.transfer_tarihi AS [Tarih]
        FROM transfer_gecmisi tg
        INNER JOIN oyuncular o ON tg.oyuncu_id = o.id
        LEFT JOIN takimlar e_takim ON tg.eski_takim_id = e_takim.id
        INNER JOIN takimlar y_takim ON tg.yeni_takim_id = y_takim.id
        ORDER BY tg.transfer_tarihi DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvTransferGecmisi.DataSource = dt;
                }
                catch (Exception ex)
                {

                }
            }
        }

        private void btnTransferYap_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(cmbTransferOyuncu.Text) || string.IsNullOrWhiteSpace(cmbTransferTakim.Text))
            {
                MessageBox.Show("Lütfen transfer işlemi için bir oyuncu ve hedef takım seçtiğinizden emin olunuz.", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = Database.ConnectionString;


            string query = @"
        DECLARE @OyuncuID INT = (SELECT TOP 1 OyuncuID FROM v_OyuncuDetay WHERE (Ad + ' ' + Soyad) = @OyuncuTamAd OR Ad = @OyuncuTamAd);
        DECLARE @YeniTakimID INT = (SELECT TOP 1 id FROM takimlar WHERE takimAdi = @YeniTakim);
        DECLARE @EskiTakimID INT = (SELECT takim_id FROM oyuncular WHERE id = @OyuncuID);
        
        IF @OyuncuID IS NOT NULL AND @YeniTakimID IS NOT NULL
        BEGIN
            -- 1. ADIM: Transfer geçmişine kayıt
            INSERT INTO transfer_gecmisi (oyuncu_id, eski_takim_id, yeni_takim_id, transfer_tarihi, bonservis_bedeli)
            VALUES (@OyuncuID, @EskiTakimID, @YeniTakimID, GETDATE(), @Bonservis);

            -- 2. ADIM: Oyuncunun takımını güncelle
            UPDATE oyuncular SET takim_id = @YeniTakimID WHERE id = @OyuncuID;
        END
        ELSE
        BEGIN
            THROW 51000, 'Seçilen oyuncu veya takım veritabanında bulunamadı. Lütfen bilgileri kontrol ediniz.', 1;
        END
    ";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, connection);

                    cmd.Parameters.AddWithValue("@OyuncuTamAd", cmbTransferOyuncu.Text);
                    cmd.Parameters.AddWithValue("@YeniTakim", cmbTransferTakim.Text);

                    decimal bonservisBedeli = 0;
                    decimal.TryParse(txtBonservis.Text, out bonservisBedeli);
                    cmd.Parameters.AddWithValue("@Bonservis", bonservisBedeli);

                    connection.Open();
                    cmd.ExecuteNonQuery();


                    MessageBox.Show($"Transfer işlemi başarıyla tamamlanmıştır.\n\nOyuncu: {cmbTransferOyuncu.Text}\nYeni Takım: {cmbTransferTakim.Text}\nBonservis Bedeli: {bonservisBedeli:N0} €", "Transfer Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    TransferGecmisiniYenile();
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Transfer işlemi sırasında sistemsel bir hata meydana geldi.\n\nHata Detayı: " + ex.Message, "İşlem Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbTransferOyuncu_Enter(object sender, EventArgs e)
        {
            if (cmbTransferOyuncu.Text == "Oyuncu Seçin...")
            {
                cmbTransferOyuncu.Text = "";
            }
        }

        private void cmbTransferOyuncu_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbTransferOyuncu.Text))
            {
                cmbTransferOyuncu.Text = "Oyuncu Seçin...";
            }
        }

        private void cmbTransferTakim_Enter(object sender, EventArgs e)
        {
            if (cmbTransferTakim.Text == "Takım Seçin...")
            {
                cmbTransferTakim.Text = "";
            }
        }

        private void cmbTransferTakim_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbTransferTakim.Text))
            {
                cmbTransferTakim.Text = "Takım Seçin...";
            }
        }

        private void cmbLigSecimi_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secilenLig = cmbLigSecimi.Text;

            if (string.IsNullOrWhiteSpace(secilenLig)) return;

            string connectionString = Database.ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string queryPuan = @"
                SELECT Takim AS [Takım], O, G, B, M, AG, YG, AV, P 
                FROM vw_PuanDurumu 
                WHERE Lig = @Lig 
                ORDER BY P DESC, AV DESC";

                    SqlCommand cmdPuan = new SqlCommand(queryPuan, connection);
                    cmdPuan.Parameters.AddWithValue("@Lig", secilenLig);
                    SqlDataAdapter daPuan = new SqlDataAdapter(cmdPuan);
                    DataTable dtPuan = new DataTable();
                    daPuan.Fill(dtPuan);
                    dgvPuanDurumu.DataSource = dtPuan;
                    PuanDurumuTasariminiYap();

                    string queryGol = @"
                SELECT TOP 5 (Ad + ' ' + Soyad) AS [Futbolcu], Takim AS [Takım], Gol AS [Gol]
                FROM v_OyuncuDetay
                WHERE Lig = @Lig AND Gol > 0
                ORDER BY Gol DESC";

                    SqlCommand cmdGol = new SqlCommand(queryGol, connection);
                    cmdGol.Parameters.AddWithValue("@Lig", secilenLig);
                    SqlDataAdapter daGol = new SqlDataAdapter(cmdGol);
                    DataTable dtGol = new DataTable();
                    daGol.Fill(dtGol);
                    dgvGolKralligi.DataSource = dtGol;

                    string queryAsist = @"
                SELECT TOP 5 (Ad + ' ' + Soyad) AS [Futbolcu], Takim AS [Takım], Asist AS [Asist]
                FROM v_OyuncuDetay
                WHERE Lig = @Lig AND Asist > 0
                ORDER BY Asist DESC";

                    SqlCommand cmdAsist = new SqlCommand(queryAsist, connection);
                    cmdAsist.Parameters.AddWithValue("@Lig", secilenLig);
                    SqlDataAdapter daAsist = new SqlDataAdapter(cmdAsist);
                    DataTable dtAsist = new DataTable();
                    daAsist.Fill(dtAsist);
                    dgvAsistKralligi.DataSource = dtAsist;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lig verileri çekilirken bir hata oluştu.\nDetay: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                // --- SARI KART KRALLIĞI MOTORU ---
                string querySari = @"
    SELECT TOP 5 (Ad + ' ' + Soyad) AS [Futbolcu], Takim AS [Takım], sari_kart AS [Sarı Kart] 
    FROM v_OyuncuDetay 
    WHERE Lig = @Lig AND sari_kart > 0 
    ORDER BY sari_kart DESC";

                SqlCommand cmdSari = new SqlCommand(querySari, connection);
                cmdSari.Parameters.AddWithValue("@Lig", secilenLig);
                SqlDataAdapter daSari = new SqlDataAdapter(cmdSari);
                DataTable dtSari = new DataTable();
                daSari.Fill(dtSari);
                dgvSariKart.DataSource = dtSari;

                // --- KIRMIZI KART KRALLIĞI MOTORU ---
                string queryKirmizi = @"
    SELECT TOP 5 (Ad + ' ' + Soyad) AS [Futbolcu], Takim AS [Takım], kirmizi_kart AS [Kırmızı Kart] 
    FROM v_OyuncuDetay 
    WHERE Lig = @Lig AND kirmizi_kart > 0 
    ORDER BY kirmizi_kart DESC";

                SqlCommand cmdKirmizi = new SqlCommand(queryKirmizi, connection);
                cmdKirmizi.Parameters.AddWithValue("@Lig", secilenLig);
                SqlDataAdapter daKirmizi = new SqlDataAdapter(cmdKirmizi);
                DataTable dtKirmizi = new DataTable();
                daKirmizi.Fill(dtKirmizi);
                dgvKirmiziKart.DataSource = dtKirmizi;
                SayfaVeTablolarinMakyajiniYap();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void cmbDizilis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (oyuncuFormalari.Count < 11) return;

            string secilen = cmbDizilis.Text;

            // KALECİ (Tam Sahanın Milimetrik Merkezi: X=930)
            oyuncuFormalari[0].Location = new Point(925, 70);
            oyuncuIsimleri[0].Text = "Kaleci";

            switch (secilen)
            {
                case "4-2-3-1":
                    // DEFANS (Tam Simetrik: 710 - 840 - 1020 - 1150)
                    oyuncuFormalari[1].Location = new Point(705, 250); oyuncuIsimleri[1].Text = "Sağ Bek";
                    oyuncuFormalari[2].Location = new Point(835, 220); oyuncuIsimleri[2].Text = "Stoper";
                    oyuncuFormalari[3].Location = new Point(1015, 220); oyuncuIsimleri[3].Text = "Stoper";
                    oyuncuFormalari[4].Location = new Point(1145, 250); oyuncuIsimleri[4].Text = "Sol Bek";

                    // DEFANSİF ORTA SAHA
                    oyuncuFormalari[5].Location = new Point(835, 400); oyuncuIsimleri[5].Text = "Defansif Orta Saha";
                    oyuncuFormalari[6].Location = new Point(1015, 400); oyuncuIsimleri[6].Text = "Defansif Orta Saha";

                    // OFANSİF ORTA SAHA VE KANATLAR
                    oyuncuFormalari[7].Location = new Point(705, 580); oyuncuIsimleri[7].Text = "Sağ Kanat";
                    oyuncuFormalari[8].Location = new Point(925, 550); oyuncuIsimleri[8].Text = "Ofansif Orta Saha";
                    oyuncuFormalari[9].Location = new Point(1145, 580); oyuncuIsimleri[9].Text = "Sol Kanat";

                    // FORVET
                    oyuncuFormalari[10].Location = new Point(925, 750); oyuncuIsimleri[10].Text = "Santrafor";
                    break;

                case "4-3-3":
                    oyuncuFormalari[1].Location = new Point(705, 250); oyuncuIsimleri[1].Text = "Sağ Bek";
                    oyuncuFormalari[2].Location = new Point(835, 220); oyuncuIsimleri[2].Text = "Stoper";
                    oyuncuFormalari[3].Location = new Point(1015, 220); oyuncuIsimleri[3].Text = "Stoper";
                    oyuncuFormalari[4].Location = new Point(1145, 250); oyuncuIsimleri[4].Text = "Sol Bek";

                    oyuncuFormalari[5].Location = new Point(775, 450); oyuncuIsimleri[5].Text = "Merkez Orta Saha";
                    oyuncuFormalari[6].Location = new Point(925, 400); oyuncuIsimleri[6].Text = "Defansif Orta Saha";
                    oyuncuFormalari[7].Location = new Point(1075, 450); oyuncuIsimleri[7].Text = "Merkez Orta Saha";

                    oyuncuFormalari[8].Location = new Point(745, 700); oyuncuIsimleri[8].Text = "Sağ Kanat";
                    oyuncuFormalari[9].Location = new Point(925, 750); oyuncuIsimleri[9].Text = "Santrafor";
                    oyuncuFormalari[10].Location = new Point(1105, 700); oyuncuIsimleri[10].Text = "Sol Kanat";
                    break;

                case "4-2-4":
                    oyuncuFormalari[1].Location = new Point(705, 250); oyuncuIsimleri[1].Text = "Sağ Bek";
                    oyuncuFormalari[2].Location = new Point(835, 220); oyuncuIsimleri[2].Text = "Stoper";
                    oyuncuFormalari[3].Location = new Point(1015, 220); oyuncuIsimleri[3].Text = "Stoper";
                    oyuncuFormalari[4].Location = new Point(1145, 250); oyuncuIsimleri[4].Text = "Sol Bek";

                    oyuncuFormalari[5].Location = new Point(835, 450); oyuncuIsimleri[5].Text = "Merkez Orta Saha";
                    oyuncuFormalari[6].Location = new Point(1015, 450); oyuncuIsimleri[6].Text = "Merkez Orta Saha";

                    oyuncuFormalari[7].Location = new Point(705, 700); oyuncuIsimleri[7].Text = "Sağ Kanat";
                    oyuncuFormalari[8].Location = new Point(835, 750); oyuncuIsimleri[8].Text = "Santrafor";
                    oyuncuFormalari[9].Location = new Point(1015, 750); oyuncuIsimleri[9].Text = "Santrafor";
                    oyuncuFormalari[10].Location = new Point(1145, 700); oyuncuIsimleri[10].Text = "Sol Kanat";
                    break;

                case "3-5-2":
                    oyuncuFormalari[1].Location = new Point(775, 250); oyuncuIsimleri[1].Text = "Stoper";
                    oyuncuFormalari[2].Location = new Point(925, 227); oyuncuIsimleri[2].Text = "Stoper";
                    oyuncuFormalari[3].Location = new Point(1075, 250); oyuncuIsimleri[3].Text = "Stoper";

                    oyuncuFormalari[4].Location = new Point(675, 450); oyuncuIsimleri[4].Text = "Sağ Kanat";
                    oyuncuFormalari[5].Location = new Point(810, 420); oyuncuIsimleri[5].Text = "Merkez Orta Saha";
                    oyuncuFormalari[6].Location = new Point(925, 380); oyuncuIsimleri[6].Text = "Defansif Orta Saha";
                    oyuncuFormalari[7].Location = new Point(1035, 420); oyuncuIsimleri[7].Text = "Merkez Orta Saha";
                    oyuncuFormalari[8].Location = new Point(1175, 450); oyuncuIsimleri[8].Text = "Sol Kanat";

                    oyuncuFormalari[9].Location = new Point(835, 720); oyuncuIsimleri[9].Text = "Santrafor";
                    oyuncuFormalari[10].Location = new Point(1015, 720); oyuncuIsimleri[10].Text = "Santrafor";
                    break;

                case "3-4-3":
                    oyuncuFormalari[1].Location = new Point(775, 250); oyuncuIsimleri[1].Text = "Stoper";
                    oyuncuFormalari[2].Location = new Point(925, 227); oyuncuIsimleri[2].Text = "Stoper";
                    oyuncuFormalari[3].Location = new Point(1075, 250); oyuncuIsimleri[3].Text = "Stoper";

                    oyuncuFormalari[4].Location = new Point(690, 450); oyuncuIsimleri[4].Text = "Sağ Kanat Bek";
                    oyuncuFormalari[5].Location = new Point(835, 450); oyuncuIsimleri[5].Text = "Merkez Orta Saha";
                    oyuncuFormalari[6].Location = new Point(1015, 450); oyuncuIsimleri[6].Text = "Merkez Orta Saha";
                    oyuncuFormalari[7].Location = new Point(1160, 450); oyuncuIsimleri[7].Text = "Sol Kanat Bek";

                    oyuncuFormalari[8].Location = new Point(745, 700); oyuncuIsimleri[8].Text = "Sağ Kanat";
                    oyuncuFormalari[9].Location = new Point(925, 750); oyuncuIsimleri[9].Text = "Santrafor";
                    oyuncuFormalari[10].Location = new Point(1105, 700); oyuncuIsimleri[10].Text = "Sol Kanat";
                    break;
            }
            // --- TOPLU KAYDIRMA MOTORU ---
            // Bütün takımı aynı anda sağa sola veya aşağı yukarı kaydırmak için bu rakamlarla oyna!
            // Sağa gitmek için +, sola gitmek için - değer ver (Örn: -15)
            int xKaydirma = -33;
            int yKaydirma = 0;

            for (int i = 0; i < 11; i++)
            {
                // Önce formanın konumunu kaydırıyoruz
                oyuncuFormalari[i].Left += xKaydirma;
                oyuncuFormalari[i].Top += yKaydirma;

                // Sonra da ismi yeni konuma göre milimetrik hizalıyoruz
                LabelHizala(oyuncuFormalari[i], oyuncuIsimleri[i]);
            }
            ApplyFormationLayout(secilen);
        }
        private void LabelHizala(PictureBox forma, Label isim)
        {
            isim.AutoSize = false; // Serbest büyümeyi iptal et
            isim.Width = forma.Width + 80; // Formadan çok daha geniş, görünmez bir şerit yarat
            isim.Height = 25;

            // YAZIYI ŞERİDİN TAM MERKEZİNE KİLİTLE!
            isim.TextAlign = ContentAlignment.MiddleCenter;

            // Şeridi de formanın tam altına milimetrik olarak oturt
            isim.Left = forma.Left + (forma.Width / 2) - (isim.Width / 2);
            isim.Top = forma.Bottom + 2;
        }

        // Taktik verilerini hafızada tutacak özel kapsülümüz
        public class TaktikKaydi
        {
            public string TaktikAdi { get; set; }
            public string Dizilis { get; set; }
            public Image FormaResmi { get; set; } // O anki forma
            public List<string> Isimler { get; set; } = new List<string>();
            public List<string> Numaralar { get; set; } = new List<string>();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            // Diziliş kutusunu yeniden tetikleyerek oyuncu isimlerini ve yerlerini mevkilerine göre sıfırlarız
            if (cmbDizilis.SelectedItem != null)
            {
                // Senin dizilişi değiştirdiğinde çalışan metodu manuel olarak tetikliyoruz (Metot adın farklıysa ona göre düzelt)
                cmbDizilis_SelectedIndexChanged(null, null);
            }

            // Numaraları ve Formaları temizle
            for (int i = 0; i < oyuncuNumaralari.Count; i++)
            {
                oyuncuNumaralari[i].Text = ""; // Numaraları sil

                // Forma resimlerini silip sadece şeffaf kutu bırakıyoruz (Kaleci hariç)
                if (i > 0) oyuncuFormalari[i].Image = null;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // 1. Kullanıcıdan Taktiğin Adını İsteyelim (C# ile anında açılır pencere yaratıyoruz)
            string taktikAdi = Microsoft.VisualBasic.Interaction.InputBox("Bu efsane kadronun adı ne olsun?", "Taktik Kaydet", "Şampiyon Kadro");
            if (string.IsNullOrWhiteSpace(taktikAdi)) return; // İptal derse çık

            // 2. O anki durumu Hafıza Kapsülüne (TaktikKaydi) dolduralım
            TaktikKaydi yeniKayit = new TaktikKaydi();
            yeniKayit.TaktikAdi = taktikAdi;
            yeniKayit.Dizilis = cmbDizilis.Text;
            yeniKayit.FormaResmi = oyuncuFormalari[1].Image; // 1 numaralı oyuncunun forması neyse odur

            for (int i = 0; i < 11; i++)
            {
                yeniKayit.Isimler.Add(oyuncuIsimleri[i].Text);
                yeniKayit.Numaralar.Add(oyuncuNumaralari[i].Text);
            }

            /// 3. EFSANE MAKAS MOTORU (tabPage4'e Özel)

            // Önce koca tab sayfasının (tabPage4) tam boy fotoğrafını çekiyoruz
            Bitmap tamResim = new Bitmap(tabPage4.Width, tabPage4.Height);
            tabPage4.DrawToBitmap(tamResim, new Rectangle(0, 0, tamResim.Width, tamResim.Height));

            Rectangle makasAlani = GetFieldBounds();
            makasAlani.Intersect(new Rectangle(0, 0, tamResim.Width, tamResim.Height));
            Bitmap sadeceSaha = tamResim.Clone(makasAlani, tamResim.PixelFormat);

            // 4. Sağ Tarafa Küçük Tıklanabilir Tablo (Thumbnail) Oluştur
            PictureBox picThumbnail = new PictureBox();
            picThumbnail.Size = new Size(180, 240); // Küçük resim boyutu
            picThumbnail.SizeMode = PictureBoxSizeMode.Zoom;

            // KRAL HAMLE: O kestigimiz sadece çimleri barındıran resmi asıyoruz!
            picThumbnail.Image = sadeceSaha;
            picThumbnail.Cursor = Cursors.Hand;
            picThumbnail.Tag = yeniKayit;

            picThumbnail.Click += KayitliTaktigiYukle;

            Label lblTaktikAdi = new Label() { Text = taktikAdi, AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            Panel pnlKutu = new Panel() { Width = 190, Height = 280 };
            pnlKutu.Controls.Add(picThumbnail);
            pnlKutu.Controls.Add(lblTaktikAdi);
            lblTaktikAdi.Top = 245;
            lblTaktikAdi.Left = 5;

            flpKayitlar.Controls.Add(pnlKutu);
        }
        private void KayitliTaktigiYukle(object sender, EventArgs e)
        {
            PictureBox tiklananResim = sender as PictureBox;
            TaktikKaydi yuklenecekTaktik = tiklananResim.Tag as TaktikKaydi; // Gizlediğimiz kapsülü çıkarıyoruz

            if (yuklenecekTaktik != null)
            {
                // Önce dizilişi ayarla (ComboBox'ı değiştirince adamların yerleri otomatik ayarlanır)
                cmbDizilis.Text = yuklenecekTaktik.Dizilis;

                // Sonra isimleri, numaraları ve formaları yerleştir
                for (int i = 0; i < 11; i++)
                {
                    oyuncuIsimleri[i].Text = yuklenecekTaktik.Isimler[i];
                    oyuncuNumaralari[i].Text = yuklenecekTaktik.Numaralar[i];

                    if (i > 0) // Kaleci hariç formaları giydir
                    {
                        oyuncuFormalari[i].Image = yuklenecekTaktik.FormaResmi;
                    }
                }
                MessageBox.Show(yuklenecekTaktik.TaktikAdi + " başarıyla sahaya sürüldü!", "Taktik Yüklendi");
            }
        }
        private void PuanDurumuTasariminiYap()
        {
            if (dgvPuanDurumu.Columns.Count == 0) return;

            // --- GENEL DARK MODE MAKYAJI ---
            dgvPuanDurumu.BackgroundColor = Color.FromArgb(32, 33, 36); // O resimdeki efsane koyu gri arka plan
            dgvPuanDurumu.BorderStyle = BorderStyle.None;
            dgvPuanDurumu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPuanDurumu.GridColor = Color.FromArgb(60, 64, 67); // Çizgi renkleri
            dgvPuanDurumu.RowHeadersVisible = false; // Soldaki gereksiz ok işaretini gizle
            dgvPuanDurumu.AllowUserToAddRows = false; // Altta boş satır çıkmasın
            dgvPuanDurumu.ReadOnly = true;
            dgvPuanDurumu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // --- SATIR AYARLARI ---
            dgvPuanDurumu.DefaultCellStyle.BackColor = Color.FromArgb(32, 33, 36);
            dgvPuanDurumu.DefaultCellStyle.ForeColor = Color.White;
            dgvPuanDurumu.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvPuanDurumu.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 52, 56); // Tıklanınca hafif parlasın
            dgvPuanDurumu.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvPuanDurumu.RowTemplate.Height = 40; // Satırlar resimdeki gibi ferah olsun

            // --- BAŞLIK (HEADER) AYARLARI ---
            dgvPuanDurumu.EnableHeadersVisualStyles = false;
            dgvPuanDurumu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 21, 24); // Başlık biraz daha koyu
            dgvPuanDurumu.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkGray; // Resimdeki gibi soluk başlık yazıları
            dgvPuanDurumu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPuanDurumu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPuanDurumu.ColumnHeadersHeight = 40;

            string takimKolonu = dgvPuanDurumu.Columns.Contains("Takım") ? "Takım" :
                        (dgvPuanDurumu.Columns.Contains("Takim") ? "Takim" : "");

            if (takimKolonu != "")
            {
                dgvPuanDurumu.Columns[takimKolonu].HeaderText = "Takım";
                dgvPuanDurumu.Columns[takimKolonu].Width = 180;
                dgvPuanDurumu.Columns[takimKolonu].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
            string[] sayisalSutunlar = { "O", "G", "B", "M", "AG", "YG", "AV", "P" };
            foreach (string kolonAdi in sayisalSutunlar)
            {
                if (dgvPuanDurumu.Columns.Contains(kolonAdi))
                {
                    // O'yu OM yap, AV'yi A yap (Senin attığın resimdeki referansa göre)
                    if (kolonAdi == "O") dgvPuanDurumu.Columns[kolonAdi].HeaderText = "OM";
                    else if (kolonAdi == "AV") dgvPuanDurumu.Columns[kolonAdi].HeaderText = "A";

                    dgvPuanDurumu.Columns[kolonAdi].Width = 45; // Sayı sütunları dar olsun
                    dgvPuanDurumu.Columns[kolonAdi].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // Sayılar tam ortalansın
                    dgvPuanDurumu.Columns[kolonAdi].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            // "Puan" Sütununu Jilet Gibi Vurgula (Kalın ve Beyaz)
            if (dgvPuanDurumu.Columns.Contains("P"))
            {
                dgvPuanDurumu.Columns["P"].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvPuanDurumu.Columns["P"].DefaultCellStyle.ForeColor = Color.White;
                dgvPuanDurumu.Columns["P"].HeaderCell.Style.ForeColor = Color.White;
            }

        }

        private void SayfaVeTablolarinMakyajiniYap()
        {
            // 1. TAB SAYFASI VE YAZILAR (Arka Plan ve Başlıklar)
            tabPage3.BackColor = Color.FromArgb(25, 26, 30); // Premium mat koyu arka plan

            foreach (Control nesne in tabPage3.Controls)
            {
                if (nesne is Label) // Sayfadaki "Gol Krallığı", "Asist Krallığı" gibi yazılar
                {
                    Label lbl = (Label)nesne;
                    lbl.ForeColor = Color.WhiteSmoke;
                    lbl.Font = new Font("Segoe UI", 18, FontStyle.Bold); // Yazıları modernize ettik
                    lbl.BackColor = Color.Transparent;
                }
            }

            // 2. SAYFADAKİ TÜM TABLOLAR İÇİN ORTAK JİLET MAKYAJ
            foreach (Control nesne in tabPage3.Controls)
            {
                if (nesne is DataGridView)
                {
                    DataGridView dgv = (DataGridView)nesne;

                    // Genel Tablo Rengi ve Çizgiler
                    dgv.BackgroundColor = Color.FromArgb(25, 26, 30); // Arka planla kaynaşsın
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    dgv.GridColor = Color.FromArgb(45, 47, 52); // Çok hafif belli olan çizgiler

                    // O iğrenç gri boşlukları ve soldaki ok işaretlerini yok etme
                    dgv.RowHeadersVisible = false;
                    dgv.AllowUserToAddRows = false;
                    dgv.AllowUserToResizeRows = false;
                    dgv.ReadOnly = true;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    // Satır İçi Renkler
                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(32, 33, 38);
                    dgv.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 55, 65); // Şık bir parlama
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                    dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                    dgv.RowTemplate.Height = 38; // Satırlar ferahlasın

                    // Başlıklar (Header) - O mavi rengi yok eden kısım!
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 21, 24);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gray;
                    dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 21, 24); // Tıklansa bile rengi değişmesin
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                    dgv.ColumnHeadersHeight = 45;

                    // Boşlukları otomatik doldurma (Tablolar yamuk durmasın)
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // İlk açıldığında o çirkin otomatik seçimi kaldır
                    dgv.ClearSelection();
                }
                // --- COMBOBOX MAKYAJI ---
                cmbLigSecimi.FlatStyle = FlatStyle.Flat; // 3 Boyutlu eski görünümü iptal et
                cmbLigSecimi.BackColor = Color.FromArgb(32, 33, 38); // Tablolarla aynı arka plan
                cmbLigSecimi.ForeColor = Color.WhiteSmoke; // Beyaz şık yazı
                cmbLigSecimi.Font = new Font("Segoe UI", 12, FontStyle.Bold); // Yazıyı büyüt ve kalınlaştır
            }

            // 3. PUAN DURUMUNA ÖZEL SÜTUN İNCE AYARI
            // (OM, G, B gibi sütunlar çok yayılmasın, Takım ismi geniş kalsın)
            // DİKKAT: Aşağıdaki 'dgvPuanDurumu' ismini senin kendi tablonun ismiyle değiştir!
            if (dgvPuanDurumu.Columns.Count > 0)
            {
                if (dgvPuanDurumu.Columns.Contains("Takım"))
                    dgvPuanDurumu.Columns["Takım"].FillWeight = 200; // Takım ismi 2 kat geniş olsun

                string[] sayilar = { "OM", "G", "B", "M", "AG", "YG", "A", "P" };
                foreach (string kol in sayilar)
                {
                    if (dgvPuanDurumu.Columns.Contains(kol))
                    {
                        dgvPuanDurumu.Columns[kol].FillWeight = 50; // Sayılar dar olsun
                        dgvPuanDurumu.Columns[kol].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvPuanDurumu.Columns[kol].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int ligIndex = cmbLigSecimi.FindStringExact("Trendyol Süper Lig");
            if (ligIndex >= 0)
            {
                cmbLigSecimi.SelectedIndex = ligIndex;
            }
            ScoutEkraniniMakyajla();
            TransferEkraniniMakyajla();
            ApplyResponsiveLayout();
        }
        
        private void ScoutEkraniniMakyajla()
        {
            // 1. ANA ARKA PLAN (Eğer resim koymazsan diye koyu lacivert FM teması)
            tabPage1.BackColor = Color.FromArgb(20, 25, 35);

            // 2. KONTROL PANELİ (Menüleri içine koyduğun panelin arka planı)
            panel2.BackColor = Color.FromArgb(30, 35, 45); // Formdan bir tık daha açık renk, öne çıksın
            panel2.BorderStyle = BorderStyle.FixedSingle;

            // PANEL İÇİNDEKİ ARAMA ARAÇLARINI BÜYÜT VE RENKLENDİR
            foreach (Control nesne in panel2.Controls)
            {
                // BAŞLIKLAR (Canlı Altın Sarısı)
                if (nesne is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(255, 215, 0); // Altın Sarısı
                    if (lbl.Text.Contains("Arama") || lbl.Text.Contains("Scout"))
                        lbl.Font = new Font("Segoe UI", 24, FontStyle.Bold); // Devasa başlık
                    else
                        lbl.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                }

                // ARAMA KUTUSU (3D ve İri)
                else if (nesne is TextBox txt)
                {
                    txt.BackColor = Color.FromArgb(45, 50, 60); // Kutu daha açık renk olsun ki belli olsun
                    txt.ForeColor = Color.White;
                    txt.BorderStyle = BorderStyle.Fixed3D; // 3 Boyutlu çukur efekti
                    txt.Font = new Font("Segoe UI", 14, FontStyle.Bold); // Yazı ve kutu boyutu devleşti
                }

                // COMBOBOX'LAR (Popup stili ile 3D)
                else if (nesne is ComboBox cmb)
                {
                    cmb.FlatStyle = FlatStyle.Popup; // Tıklanınca dışarı fırlayan 3 Boyut efekti
                    cmb.BackColor = Color.FromArgb(45, 50, 60);
                    cmb.ForeColor = Color.White;
                    cmb.Font = new Font("Segoe UI", 14, FontStyle.Bold); // Kutu boyutu büyüdü
                }

                // ARAMA BUTONU (Ateşli Turuncu - Dikkat Çeken Dev Buton)
                else if (nesne is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Popup; // 3 Boyutlu basılabilir buton hissi
                    btn.BackColor = Color.FromArgb(255, 87, 34); // Enerjik Ateşli Turuncu!
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                    btn.Size = new Size(200, 50); // Butonu elle de devasa yaptık
                    btn.Cursor = Cursors.Hand;
                }
            }

            // 3. DEV VERİ TABLOSU MAKYAJI (tabPage1 içindeki tabloyu bulur)
            foreach (Control nesne in tabPage1.Controls)
            {
                if (nesne is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.FromArgb(20, 25, 35);
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    dgv.GridColor = Color.FromArgb(50, 55, 65);

                    dgv.RowHeadersVisible = false;
                    dgv.AllowUserToAddRows = false;
                    dgv.ReadOnly = true;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(28, 33, 43);
                    dgv.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204); // Satır seçince canlı mavi parlasın
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                    dgv.DefaultCellStyle.Font = new Font("Segoe UI", 11);
                    dgv.RowTemplate.Height = 45; // Satırlar iyice ferahlasın

                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 20, 30);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gold; // Tablo başlıkları da altın sarısı
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                    dgv.ColumnHeadersHeight = 50;

                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // ---> OYUNCU ID SÜTUNUNU GİZLEME PELERİNİ <---
                    if (dgv.Columns.Contains("OyuncuID"))
                    {
                        dgv.Columns["OyuncuID"].Visible = false;
                    }
                }
            }
        }
        private void TransferEkraniniMakyajla()
        {
            // 1. ANA ARKA PLAN (Görsel koymazsan diye Premium Lacivert)
            tabPage2.BackColor = Color.FromArgb(20, 25, 35);
            panel3.BackColor = Color.FromArgb(30, 35, 45);     

            foreach (Control nesne in panel3.Controls)
            {
                // AÇILIR MENÜLER (Oyuncu ve Takım Seçimi)
                if (nesne is ComboBox cmb)
                {
                    cmb.FlatStyle = FlatStyle.Popup; // Tıklayınca fırlayan 3D Efekt
                    cmb.BackColor = Color.FromArgb(45, 50, 60);
                    cmb.ForeColor = Color.White;
                    cmb.Font = new Font("Segoe UI", 14, FontStyle.Bold); // Dev yazılar
                    cmb.Size = new Size(300, 40); // Kutu ebatlarını şişirdik
                }

                // TEXTBOX (Bonservis Bedeli - Para Rengi!)
                else if (nesne is TextBox txt)
                {
                    txt.BackColor = Color.FromArgb(45, 50, 60);
                    txt.ForeColor = Color.Gold; // Yazılan para miktarı ALTIN SARISI çıkacak!
                    txt.BorderStyle = BorderStyle.Fixed3D; // Derinlik efekti
                    txt.Font = new Font("Segoe UI", 15, FontStyle.Bold);
                    txt.Size = new Size(300, 40);
                    txt.TextAlign = HorizontalAlignment.Center; // Rakamlar tam ortalansın
                }

                // BUTON (Transferi Tamamla - Canlı Para Yeşili)
                else if (nesne is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Popup;
                    btn.BackColor = Color.FromArgb(46, 204, 113); // Zengin, güven veren "İşlem Tamam" yeşili
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                    btn.Size = new Size(300, 60); // Kocaman bir İMZA AT butonu
                    btn.Cursor = Cursors.Hand;
                }

                // O BÜYÜK GRİ KUTU (Transfer Geçmişi Tablosu)
                else if (nesne is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.FromArgb(20, 25, 35);
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    dgv.GridColor = Color.FromArgb(50, 55, 65);

                    dgv.RowHeadersVisible = false;
                    dgv.AllowUserToAddRows = false;
                    dgv.ReadOnly = true;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(35, 40, 50);
                    dgv.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
                    // Tabloda bir transfere tıklayınca da o güven veren yeşil renk yansısın
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                    dgv.DefaultCellStyle.Font = new Font("Segoe UI", 11);
                    dgv.RowTemplate.Height = 45;

                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 20, 30);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(218, 165, 32); // Altın sarısı başlıklar
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                    dgv.ColumnHeadersHeight = 50;

                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }
        
    }
}
