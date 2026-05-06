using System;
using System.Data;
using System.Windows.Forms;
using System.ComponentModel;
// Not: Eğer System.Data.SqlClient altını kırmızı çizerse, o sarı uyarılardaki gibi "using Microsoft.Data.SqlClient;" yapabilirsin.
using System.Data.SqlClient;

namespace FootballStatsApp
{

    public partial class FormOyuncuSec : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SecilenIsim { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SecilenNumara { get; set; }

        private string tiklananMevki;

        private readonly string baglantiCumlesi = Database.ConnectionString;

        public FormOyuncuSec(string mevki)
        {
            InitializeComponent();
            tiklananMevki = mevki;
            this.Load += FormOyuncuSec_Load;
        }

        private void FormOyuncuSec_Load(object sender, EventArgs e)
        {
            // Form açılır açılmaz listeyi doldurma motorunu çalıştır
            TasarimiGuzellestir();
            ListeyiDoldur();
        }

        private void ListeyiDoldur()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = "";

                    // Veritabanında Uğurcan ve Günay'ın mevki_id'si 1'di. Kaleciler 1 numaradır!
                    if (tiklananMevki == "Kaleci")
                    {
                        sorgu = "SELECT ad, soyad, forma_no FROM oyuncular WHERE mevki_id = 1";
                    }
                    else
                    {
                        // Kaleci olmayan herkes serbest seçim!
                        sorgu = "SELECT ad, soyad, forma_no FROM oyuncular WHERE mevki_id != 1";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Formdaki gri tablonun (DataGridView) isminin dataGridView1 olduğunu varsayıyorum.
                    dataGridView1.DataSource = dt;

                    // Tabloyu Jilet Gibi Yapma Ayarları
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Sütunlar ekranı kaplasın
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;    // Tıklayınca tüm satırı seçsin
                    dataGridView1.ReadOnly = true;                                            // Tablo üzerinde yazı değiştirilemesin
                    dataGridView1.AllowUserToAddRows = false;                                 // Altta boş satır çıkmasın

                    // Futbolcuyu sahaya indiren Çift Tıklama (Double Click) Sensörü!
                    dataGridView1.DoubleClick += DataGridView1_DoubleClick;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanırken şantiyede sorun çıktı: " + ex.Message);
            }
        }

        // TABLODAKİ FUTBOLCUYA ÇİFT TIKLAYINCA ÇALIŞACAK MOTOR
        private void DataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string ad = dataGridView1.CurrentRow.Cells["ad"].Value.ToString();
                string soyad = dataGridView1.CurrentRow.Cells["soyad"].Value.ToString();

                SecilenIsim = ad + " " + soyad; 
                SecilenNumara = dataGridView1.CurrentRow.Cells["forma_no"].Value.ToString(); 

                this.DialogResult = DialogResult.OK;
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = dataGridView1.DataSource as DataTable;

            if (dt != null)
            {
                dt.DefaultView.RowFilter = string.Format("ad LIKE '%{0}%' OR soyad LIKE '%{0}%'", txtArama.Text);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TasarimiGuzellestir()
        {
            this.Text = "Oyuncu Seçimi";
            this.BackColor = Color.FromArgb(30, 30, 30); 
            this.ForeColor = Color.White;
            this.StartPosition = FormStartPosition.CenterParent; 
            this.FormBorderStyle = FormBorderStyle.FixedDialog; 
            this.MinimumSize = new Size(420, 520);
            this.Size = new Size(520, 640);

            panel1.Dock = DockStyle.Top;
            panel1.Height = 52;
            panel1.Padding = new Padding(16, 10, 16, 8);
            panel1.BackColor = Color.FromArgb(30, 30, 30);

            txtArama.Dock = DockStyle.Fill;
            txtArama.Margin = Padding.Empty;

            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.BringToFront();
            panel1.BringToFront();

            txtArama.Font = new Font("Segoe UI", 12);

            dataGridView1.BackgroundColor = Color.FromArgb(45, 45, 45); 
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dataGridView1.DefaultCellStyle.ForeColor = Color.White;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView1.RowTemplate.Height = 35;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 55, 55);

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 20);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersHeight = 45;

            dataGridView1.RowHeadersVisible = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
