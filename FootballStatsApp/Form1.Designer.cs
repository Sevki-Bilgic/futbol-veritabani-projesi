namespace FootballStatsApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgvOyuncular = new DataGridView();
            lblBaslik = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            panel2 = new Panel();
            btnFiltrele = new Button();
            txtArama = new TextBox();
            cmbMevki = new ComboBox();
            cmbTakim = new ComboBox();
            cmbUyruk = new ComboBox();
            tabPage2 = new TabPage();
            panel3 = new Panel();
            label9 = new Label();
            cmbTransferTakim = new ComboBox();
            btnTransferYap = new Button();
            txtBonservis = new TextBox();
            cmbTransferOyuncu = new ComboBox();
            dgvTransferGecmisi = new DataGridView();
            tabPage3 = new TabPage();
            label8 = new Label();
            dgvKirmiziKart = new DataGridView();
            label7 = new Label();
            dgvSariKart = new DataGridView();
            label5 = new Label();
            label4 = new Label();
            dgvAsistKralligi = new DataGridView();
            dgvGolKralligi = new DataGridView();
            dgvPuanDurumu = new DataGridView();
            cmbLigSecimi = new ComboBox();
            tabPage4 = new TabPage();
            label3 = new Label();
            flpKayitlar = new FlowLayoutPanel();
            panel1 = new Panel();
            btnSifirla = new Button();
            btnKaydet = new Button();
            label2 = new Label();
            picSecenek1 = new PictureBox();
            picSecenek4 = new PictureBox();
            picSecenek3 = new PictureBox();
            picSecenek2 = new PictureBox();
            label1 = new Label();
            label6 = new Label();
            cmbDizilis = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvOyuncular).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panel2.SuspendLayout();
            tabPage2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransferGecmisi).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKirmiziKart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSariKart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsistKralligi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGolKralligi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPuanDurumu).BeginInit();
            tabPage4.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSecenek1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSecenek4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSecenek3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSecenek2).BeginInit();
            SuspendLayout();
            // 
            // dgvOyuncular
            // 
            dgvOyuncular.BackgroundColor = SystemColors.ActiveBorder;
            dgvOyuncular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOyuncular.Location = new Point(0, 262);
            dgvOyuncular.Margin = new Padding(3, 2, 3, 2);
            dgvOyuncular.Name = "dgvOyuncular";
            dgvOyuncular.RowHeadersWidth = 51;
            dgvOyuncular.Size = new Size(1924, 764);
            dgvOyuncular.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 20F);
            lblBaslik.Location = new Point(8, 3);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(204, 37);
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Futbolcu Arama";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1920, 1080);
            tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(dgvOyuncular);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1912, 1052);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblBaslik);
            panel2.Controls.Add(btnFiltrele);
            panel2.Controls.Add(txtArama);
            panel2.Controls.Add(cmbMevki);
            panel2.Controls.Add(cmbTakim);
            panel2.Controls.Add(cmbUyruk);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1906, 264);
            panel2.TabIndex = 8;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Font = new Font("Segoe UI", 15F);
            btnFiltrele.Location = new Point(1404, 85);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(219, 54);
            btnFiltrele.TabIndex = 7;
            btnFiltrele.Text = "Filtrele ve Ara";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // txtArama
            // 
            txtArama.Font = new Font("Segoe UI", 15F);
            txtArama.Location = new Point(35, 95);
            txtArama.Name = "txtArama";
            txtArama.PlaceholderText = "Oyuncu Ara...";
            txtArama.Size = new Size(198, 34);
            txtArama.TabIndex = 3;
            // 
            // cmbMevki
            // 
            cmbMevki.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbMevki.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbMevki.Font = new Font("Segoe UI", 12F);
            cmbMevki.FormattingEnabled = true;
            cmbMevki.Location = new Point(1023, 101);
            cmbMevki.Name = "cmbMevki";
            cmbMevki.Size = new Size(168, 29);
            cmbMevki.TabIndex = 6;
            cmbMevki.Text = "Mevki Seçin...";
            cmbMevki.Enter += cmbTakim_Enter;
            cmbMevki.Leave += cmbTakim_Leave;
            // 
            // cmbTakim
            // 
            cmbTakim.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbTakim.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbTakim.Font = new Font("Segoe UI", 12F);
            cmbTakim.FormattingEnabled = true;
            cmbTakim.Location = new Point(399, 101);
            cmbTakim.Name = "cmbTakim";
            cmbTakim.Size = new Size(168, 29);
            cmbTakim.TabIndex = 4;
            cmbTakim.Text = "Takım Seçin...";
            cmbTakim.Enter += cmbTakim_Enter;
            cmbTakim.Leave += cmbTakim_Leave;
            // 
            // cmbUyruk
            // 
            cmbUyruk.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbUyruk.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbUyruk.Font = new Font("Segoe UI", 12F);
            cmbUyruk.FormattingEnabled = true;
            cmbUyruk.Location = new Point(689, 101);
            cmbUyruk.Name = "cmbUyruk";
            cmbUyruk.Size = new Size(166, 29);
            cmbUyruk.TabIndex = 5;
            cmbUyruk.Text = "Uyruk Seçin...";
            cmbUyruk.Enter += cmbUyruk_Enter;
            cmbUyruk.Leave += cmbUyruk_Leave;
            // 
            // tabPage2
            // 
            tabPage2.BackgroundImageLayout = ImageLayout.None;
            tabPage2.Controls.Add(panel3);
            tabPage2.Controls.Add(dgvTransferGecmisi);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1912, 1052);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.Controls.Add(label9);
            panel3.Controls.Add(cmbTransferTakim);
            panel3.Controls.Add(btnTransferYap);
            panel3.Controls.Add(txtBonservis);
            panel3.Controls.Add(cmbTransferOyuncu);
            panel3.Location = new Point(456, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1015, 486);
            panel3.TabIndex = 5;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 40F, FontStyle.Bold | FontStyle.Underline);
            label9.Location = new Point(210, 23);
            label9.Name = "label9";
            label9.Size = new Size(545, 72);
            label9.TabIndex = 4;
            label9.Text = "TRANSFER MERKEZİ";
            // 
            // cmbTransferTakim
            // 
            cmbTransferTakim.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbTransferTakim.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbTransferTakim.FormattingEnabled = true;
            cmbTransferTakim.Location = new Point(602, 170);
            cmbTransferTakim.Name = "cmbTransferTakim";
            cmbTransferTakim.Size = new Size(169, 23);
            cmbTransferTakim.TabIndex = 1;
            cmbTransferTakim.Text = "Takım Seçin...";
            cmbTransferTakim.Enter += cmbTransferTakim_Enter;
            cmbTransferTakim.Leave += cmbTransferTakim_Leave;
            // 
            // btnTransferYap
            // 
            btnTransferYap.Location = new Point(322, 353);
            btnTransferYap.Name = "btnTransferYap";
            btnTransferYap.Size = new Size(314, 102);
            btnTransferYap.TabIndex = 3;
            btnTransferYap.Text = "Transferi Tamamla";
            btnTransferYap.UseVisualStyleBackColor = true;
            btnTransferYap.Click += btnTransferYap_Click;
            // 
            // txtBonservis
            // 
            txtBonservis.Location = new Point(398, 274);
            txtBonservis.Name = "txtBonservis";
            txtBonservis.PlaceholderText = "Bonservis Bedeli Girin...";
            txtBonservis.Size = new Size(160, 23);
            txtBonservis.TabIndex = 2;
            // 
            // cmbTransferOyuncu
            // 
            cmbTransferOyuncu.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbTransferOyuncu.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbTransferOyuncu.FormattingEnabled = true;
            cmbTransferOyuncu.Location = new Point(166, 170);
            cmbTransferOyuncu.Name = "cmbTransferOyuncu";
            cmbTransferOyuncu.Size = new Size(178, 23);
            cmbTransferOyuncu.TabIndex = 0;
            cmbTransferOyuncu.Text = "Oyuncu Seçin...";
            cmbTransferOyuncu.Enter += cmbTransferOyuncu_Enter;
            cmbTransferOyuncu.Leave += cmbTransferOyuncu_Leave;
            // 
            // dgvTransferGecmisi
            // 
            dgvTransferGecmisi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransferGecmisi.Location = new Point(345, 501);
            dgvTransferGecmisi.Name = "dgvTransferGecmisi";
            dgvTransferGecmisi.Size = new Size(1206, 433);
            dgvTransferGecmisi.TabIndex = 4;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(label8);
            tabPage3.Controls.Add(dgvKirmiziKart);
            tabPage3.Controls.Add(label7);
            tabPage3.Controls.Add(dgvSariKart);
            tabPage3.Controls.Add(label5);
            tabPage3.Controls.Add(label4);
            tabPage3.Controls.Add(dgvAsistKralligi);
            tabPage3.Controls.Add(dgvGolKralligi);
            tabPage3.Controls.Add(dgvPuanDurumu);
            tabPage3.Controls.Add(cmbLigSecimi);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1912, 1052);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            tabPage3.Click += tabPage3_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 30F);
            label8.Location = new Point(1445, 500);
            label8.Name = "label8";
            label8.Size = new Size(224, 54);
            label8.TabIndex = 9;
            label8.Text = "Kırmızı Kart";
            // 
            // dgvKirmiziKart
            // 
            dgvKirmiziKart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKirmiziKart.Location = new Point(1322, 612);
            dgvKirmiziKart.Name = "dgvKirmiziKart";
            dgvKirmiziKart.Size = new Size(459, 302);
            dgvKirmiziKart.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 30F);
            label7.Location = new Point(876, 500);
            label7.Name = "label7";
            label7.Size = new Size(170, 54);
            label7.TabIndex = 7;
            label7.Text = "Sarı Kart";
            // 
            // dgvSariKart
            // 
            dgvSariKart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSariKart.Location = new Point(753, 612);
            dgvSariKart.Name = "dgvSariKart";
            dgvSariKart.Size = new Size(459, 302);
            dgvSariKart.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 30F);
            label5.Location = new Point(1435, 65);
            label5.Name = "label5";
            label5.Size = new Size(239, 54);
            label5.TabIndex = 5;
            label5.Text = "Asist Krallığı";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 30F);
            label4.Location = new Point(876, 48);
            label4.Name = "label4";
            label4.Size = new Size(215, 54);
            label4.TabIndex = 4;
            label4.Text = "Gol Krallığı";
            // 
            // dgvAsistKralligi
            // 
            dgvAsistKralligi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistKralligi.Location = new Point(1322, 160);
            dgvAsistKralligi.Name = "dgvAsistKralligi";
            dgvAsistKralligi.Size = new Size(452, 302);
            dgvAsistKralligi.TabIndex = 3;
            // 
            // dgvGolKralligi
            // 
            dgvGolKralligi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGolKralligi.Location = new Point(753, 160);
            dgvGolKralligi.Name = "dgvGolKralligi";
            dgvGolKralligi.Size = new Size(459, 302);
            dgvGolKralligi.TabIndex = 2;
            // 
            // dgvPuanDurumu
            // 
            dgvPuanDurumu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPuanDurumu.Location = new Point(122, 141);
            dgvPuanDurumu.Name = "dgvPuanDurumu";
            dgvPuanDurumu.Size = new Size(542, 794);
            dgvPuanDurumu.TabIndex = 1;
            // 
            // cmbLigSecimi
            // 
            cmbLigSecimi.FormattingEnabled = true;
            cmbLigSecimi.Items.AddRange(new object[] { "Trendyol Süper Lig", "Premier League", "La Liga" });
            cmbLigSecimi.Location = new Point(146, 65);
            cmbLigSecimi.Name = "cmbLigSecimi";
            cmbLigSecimi.Size = new Size(261, 23);
            cmbLigSecimi.TabIndex = 0;
            cmbLigSecimi.SelectedIndexChanged += cmbLigSecimi_SelectedIndexChanged;
            // 
            // tabPage4
            // 
            tabPage4.BackColor = Color.DimGray;
            tabPage4.BackgroundImage = (Image)resources.GetObject("tabPage4.BackgroundImage");
            tabPage4.BackgroundImageLayout = ImageLayout.Zoom;
            tabPage4.Controls.Add(label3);
            tabPage4.Controls.Add(flpKayitlar);
            tabPage4.Controls.Add(panel1);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1912, 1052);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "tabPage4";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 35F, FontStyle.Bold);
            label3.Location = new Point(1467, 25);
            label3.Name = "label3";
            label3.Size = new Size(327, 62);
            label3.TabIndex = 16;
            label3.Text = "Kaydedilenler";
            // 
            // flpKayitlar
            // 
            flpKayitlar.BackColor = Color.DimGray;
            flpKayitlar.Location = new Point(1334, 119);
            flpKayitlar.Name = "flpKayitlar";
            flpKayitlar.Size = new Size(554, 900);
            flpKayitlar.TabIndex = 15;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(btnSifirla);
            panel1.Controls.Add(btnKaydet);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(picSecenek1);
            panel1.Controls.Add(picSecenek4);
            panel1.Controls.Add(picSecenek3);
            panel1.Controls.Add(picSecenek2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(cmbDizilis);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(592, 1019);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // btnSifirla
            // 
            btnSifirla.Font = new Font("Segoe UI", 18F);
            btnSifirla.Location = new Point(72, 845);
            btnSifirla.Name = "btnSifirla";
            btnSifirla.Size = new Size(148, 64);
            btnSifirla.TabIndex = 14;
            btnSifirla.Text = "Sıfırla";
            btnSifirla.UseVisualStyleBackColor = true;
            btnSifirla.Click += btnSifirla_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Segoe UI", 18F);
            btnKaydet.Location = new Point(300, 845);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(148, 64);
            btnKaydet.TabIndex = 13;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 25F);
            label2.Location = new Point(43, 327);
            label2.Name = "label2";
            label2.Size = new Size(203, 46);
            label2.TabIndex = 12;
            label2.Text = "Formanı Seç";
            // 
            // picSecenek1
            // 
            picSecenek1.Location = new Point(56, 433);
            picSecenek1.Name = "picSecenek1";
            picSecenek1.Size = new Size(104, 116);
            picSecenek1.SizeMode = PictureBoxSizeMode.Zoom;
            picSecenek1.TabIndex = 11;
            picSecenek1.TabStop = false;
            picSecenek1.Click += FormaSecenegi_Click;
            // 
            // picSecenek4
            // 
            picSecenek4.Location = new Point(253, 602);
            picSecenek4.Name = "picSecenek4";
            picSecenek4.Size = new Size(104, 116);
            picSecenek4.SizeMode = PictureBoxSizeMode.Zoom;
            picSecenek4.TabIndex = 10;
            picSecenek4.TabStop = false;
            picSecenek4.Click += FormaSecenegi_Click;
            // 
            // picSecenek3
            // 
            picSecenek3.Location = new Point(56, 602);
            picSecenek3.Name = "picSecenek3";
            picSecenek3.Size = new Size(104, 116);
            picSecenek3.SizeMode = PictureBoxSizeMode.Zoom;
            picSecenek3.TabIndex = 9;
            picSecenek3.TabStop = false;
            picSecenek3.Click += FormaSecenegi_Click;
            // 
            // picSecenek2
            // 
            picSecenek2.Location = new Point(253, 433);
            picSecenek2.Name = "picSecenek2";
            picSecenek2.Size = new Size(104, 116);
            picSecenek2.SizeMode = PictureBoxSizeMode.Zoom;
            picSecenek2.TabIndex = 8;
            picSecenek2.TabStop = false;
            picSecenek2.Click += FormaSecenegi_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F);
            label1.Location = new Point(43, 141);
            label1.Name = "label1";
            label1.Size = new Size(201, 46);
            label1.TabIndex = 7;
            label1.Text = "Dizilişini Seç";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 35F, FontStyle.Bold);
            label6.Location = new Point(174, 25);
            label6.Name = "label6";
            label6.Size = new Size(216, 62);
            label6.TabIndex = 0;
            label6.Text = "Tercihler";
            // 
            // cmbDizilis
            // 
            cmbDizilis.Font = new Font("Segoe UI", 15F);
            cmbDizilis.FormattingEnabled = true;
            cmbDizilis.Items.AddRange(new object[] { "4-2-3-1", "4-3-3", "4-2-4", "3-5-2", "3-4-3" });
            cmbDizilis.Location = new Point(56, 211);
            cmbDizilis.Name = "cmbDizilis";
            cmbDizilis.Size = new Size(277, 36);
            cmbDizilis.TabIndex = 2;
            cmbDizilis.Text = "Diziliş Seçin...";
            cmbDizilis.SelectedIndexChanged += cmbDizilis_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOyuncular).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabPage2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransferGecmisi).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKirmiziKart).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSariKart).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsistKralligi).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGolKralligi).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPuanDurumu).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSecenek1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSecenek4).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSecenek3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSecenek2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvOyuncular;
        private Label lblBaslik;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TextBox txtArama;
        private ComboBox comboBox3;
        private ComboBox cmbTransferTakim;
        private ComboBox cmbTakim;
        private ComboBox cmbUyruk;
        private ComboBox cmbMevki;
        private Button btnFiltrele;

        public Label lblOyuncu1 { get; private set; }
        private Label label1;
        private ComboBox cmbTransferOyuncu;
        private DataGridView dgvTransferGecmisi;
        private Button btnTransferYap;
        private TextBox txtBonservis;
        private ComboBox cmbLigSecimi;
        private DataGridView dgvPuanDurumu;
        private DataGridView dgvAsistKralligi;
        private DataGridView dgvGolKralligi;
        private Label label6;
        private Panel panel1;
        private PictureBox picForma3;
        private PictureBox picForma1;
        private PictureBox picForma2;
        private ComboBox cmbDizilis;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox picSecenek1;
        private PictureBox picSecenek4;
        private PictureBox picSecenek3;
        private PictureBox picSecenek2;
        private Label label2;
        private Button btnKaydet;
        private FlowLayoutPanel flpKayitlar;
        private Button btnSifirla;
        private Label label3;
        private Label label5;
        private Label label4;
        private Label label8;
        private DataGridView dgvKirmiziKart;
        private Label label7;
        private DataGridView dgvSariKart;
        private Panel panel2;
        private Panel panel3;
        private Label label9;
    }
}
