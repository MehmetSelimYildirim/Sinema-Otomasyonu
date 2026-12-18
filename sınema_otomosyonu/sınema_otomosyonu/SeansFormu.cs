using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace sınema_otomosyonu
{
    public partial class SeansFormu : Form
    {
        private int gelenFilmID = 0;
        private int gelenSalonID = 0;
        private string gelenFilmAdi = "";
        private string gelenSalonAdi = "";
        private string baglantiCumlesi = (@"data source=.\SQLEXPRESS;initial catalog=data3;integrated security=True;");
        private Button[] koltukButonlari = new Button[24];
        private int secilenKoltukNo = 0;

        public SeansFormu()
        {
            InitializeComponent();
        }

        private void SeansFormu_Load(object sender, EventArgs e)
        {
            KoltuklariOlustur();
            BiletListesiniYukle();
            FilmleriYukle();
            SalonlariYukle();
        }

        private void FilmleriYukle()
        {
            try
            {
                SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = "SELECT FilmId, FilmAdi FROM Films";
                SqlDataAdapter adaptor = new SqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                comboBox1.DataSource = tablo;
                comboBox1.DisplayMember = "FilmAdi";
                comboBox1.ValueMember = "FilmId";
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Film yükleme hatası: " + hata.Message);
            }
        }

        private void SalonlariYukle()
        {
            try
            {
                SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = "SELECT SalonId, SalonAdi FROM Salons";
                SqlDataAdapter adaptor = new SqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                comboBox2.DataSource = tablo;
                comboBox2.DisplayMember = "SalonAdi";
                comboBox2.ValueMember = "SalonId";
                comboBox2.SelectedIndex = -1;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Salon yükleme hatası: " + hata.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1) return;

            try
            {
                DataRowView row = (DataRowView)comboBox1.SelectedItem;
                gelenFilmID = Convert.ToInt32(row["FilmId"]);
                gelenFilmAdi = row["FilmAdi"].ToString();
               

                // BU SATIRI EKLE: Film değişince de koltukları güncelle
                DoluKoltuklariGoster();
            }
            catch { }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == -1) return;

            try
            {
                DataRowView row = (DataRowView)comboBox2.SelectedItem;
                gelenSalonID = Convert.ToInt32(row["SalonId"]);
                gelenSalonAdi = row["SalonAdi"].ToString();
               

                // BU SATIRI EKLE: Salon değişince koltukları güncelle
                DoluKoltuklariGoster();
            }
            catch { }
        }

        private void KoltuklariOlustur()
        {
            koltukPanel.Controls.Clear();
            int butonGenislik = 55;
            int butonYukseklik = 45;
            int yatayBosluk = 10;
            int dikeyBosluk = 10;
            int sutunSayisi = 6;

            for (int i = 0; i < 24; i++)
            {
                int koltukNo = i + 1;
                int sutun = i % sutunSayisi;
                int satir = i / sutunSayisi;
                int xKonum = sutun * (butonGenislik + yatayBosluk) + 5;
                int yKonum = satir * (butonYukseklik + dikeyBosluk) + 5;

                Button koltukButon = new Button();
                koltukButon.Text = koltukNo.ToString();
                koltukButon.Size = new Size(butonGenislik, butonYukseklik);
                koltukButon.Location = new Point(xKonum, yKonum);
                koltukButon.Tag = koltukNo;
                koltukButon.BackColor = Color.SeaGreen;
                koltukButon.ForeColor = Color.White;
                koltukButon.FlatStyle = FlatStyle.Flat;
                koltukButon.Click += KoltukButon_Click;

                koltukButonlari[i] = koltukButon;
                koltukPanel.Controls.Add(koltukButon);
            }
        }

        private void KoltukButon_Click(object sender, EventArgs e)
        {
            Button tiklananButon = (Button)sender;

            foreach (Button buton in koltukButonlari)
            {
                if (buton != null && buton.BackColor == Color.Goldenrod)
                {
                    buton.BackColor = Color.SeaGreen;
                }
            }

            tiklananButon.BackColor = Color.Goldenrod;
            secilenKoltukNo = Convert.ToInt32(tiklananButon.Tag);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(musteriadı.Text))
            {
                MessageBox.Show("Müşteri adı boş olamaz!");
                return;
            }
            if (gelenFilmID == 0)
            {
                MessageBox.Show("Lütfen film seçiniz!");
                return;
            }
            if (gelenSalonID == 0)
            {
                MessageBox.Show("Lütfen salon seçiniz!");
                return;
            }
            if (secilenKoltukNo == 0)
            {
                MessageBox.Show("Lütfen koltuk seçiniz!");
                return;
            }

            string ad = musteriadı.Text;

            try
            {
                SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = @"INSERT INTO Biletler 
            (MusteriAdi, FilmID, SalonID, KoltukNo, SatisTarihi)
            VALUES 
            (@MusteriAdi, @FilmID, @SalonID, @KoltukNo, @SatisTarihi)";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@MusteriAdi", ad);
                komut.Parameters.AddWithValue("@FilmID", gelenFilmID);
                komut.Parameters.AddWithValue("@SalonID", gelenSalonID);
                komut.Parameters.AddWithValue("@KoltukNo", secilenKoltukNo);
                komut.Parameters.AddWithValue("@SatisTarihi", DateTime.Now);

                baglanti.Open();
                komut.ExecuteNonQuery();
                baglanti.Close();

                // Fiyat bilgisini textbox'tan al
                string fiyat = "";
                if (!string.IsNullOrWhiteSpace(fiyatTextBox.Text))
                {
                    fiyat = fiyatTextBox.Text;
                }
                else
                {
                    fiyat = "100"; // Varsayılan fiyat
                }

                MessageBox.Show($"Bilet kaydedildi!\n\nFilm: {gelenFilmAdi}\nSalon: {gelenSalonAdi}\nKoltuk: {secilenKoltukNo}\nMüşteri: {ad}\nFiyat: {fiyat} TL",
                    "Satış Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                BiletListesiniYukle();
                DoluKoltuklariGoster();

                // TEMİZLEME İŞLEMLERİ
                musteriadı.Clear();
                secilenKoltukNo = 0;
                gelenFilmID = 0;
                gelenSalonID = 0;
                fiyatTextBox.Clear();
                gelenFilmAdi = "";
                gelenSalonAdi = "";

                // ComboBox'ları sıfırla
                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;

                // Seçili koltuğu yeşile çevir
                foreach (Button buton in koltukButonlari)
                {
                    if (buton != null && buton.BackColor == Color.Goldenrod)
                    {
                        buton.BackColor = Color.SeaGreen;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message);
            }
        }

        private void BiletListesiniYukle()
        {
            try
            {
                SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = @"SELECT 
                    b.MusteriAdi AS 'Müşteri Adı',
                    f.FilmAdi AS 'Film Adı',
                    s.SalonAdi AS 'Salon Adı',
                    b.KoltukNo AS 'Koltuk No'
                 FROM Biletler b
                 INNER JOIN Films f ON b.FilmID = f.FilmId
                 INNER JOIN Salons s ON b.SalonID = s.SalonId";

                SqlDataAdapter adaptor = new SqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                biletlerDataGridView.DataSource = tablo;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Liste yükleme hatası: " + hata.Message);
            }
        }

        private void DoluKoltuklariGoster()
        {
            // Önce tüm koltukları yeşil yap
            foreach (Button buton in koltukButonlari)
            {
                if (buton != null)
                {
                    buton.BackColor = Color.SeaGreen;
                    buton.Enabled = true;
                }
            }

            if (gelenSalonID == 0 || gelenFilmID == 0) return;

            try
            {
                SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                string sorgu = @"SELECT KoltukNo FROM Biletler 
                        WHERE SalonID = @SalonID AND FilmID = @FilmID";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@SalonID", gelenSalonID);
                komut.Parameters.AddWithValue("@FilmID", gelenFilmID);

                baglanti.Open();
                SqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    int doluKoltukNo = Convert.ToInt32(okuyucu["KoltukNo"]);

                    // O koltuğu kırmızı yap ve tıklanamaz yap
                    foreach (Button buton in koltukButonlari)
                    {
                        if (buton != null && Convert.ToInt32(buton.Tag) == doluKoltukNo)
                        {
                            buton.BackColor = Color.Red;
                            buton.Enabled = false;
                            break;
                        }
                    }
                }

                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Koltuk kontrol hatası: " + hata.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (biletlerDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen iptal edilecek bileti seçin!");
                return;
            }

            string musteriAdi = biletlerDataGridView.SelectedRows[0].Cells["Müşteri Adı"].Value.ToString();
            string filmAdi = biletlerDataGridView.SelectedRows[0].Cells["Film Adı"].Value.ToString();
            int koltukNo = Convert.ToInt32(biletlerDataGridView.SelectedRows[0].Cells["Koltuk No"].Value);

            DialogResult sonuc = MessageBox.Show(
                $"{musteriAdi} - {filmAdi} - Koltuk: {koltukNo}\n\nBu bileti iptal etmek istediğinize emin misiniz?",
                "Bilet İptal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                try
                {
                    SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
                    string sorgu = @"DELETE FROM Biletler 
                           WHERE MusteriAdi = @MusteriAdi 
                           AND KoltukNo = @KoltukNo 
                           AND FilmID = (SELECT FilmId FROM Films WHERE FilmAdi = @FilmAdi)";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@MusteriAdi", musteriAdi);
                    komut.Parameters.AddWithValue("@KoltukNo", koltukNo);
                    komut.Parameters.AddWithValue("@FilmAdi", filmAdi);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                    baglanti.Close();

                    MessageBox.Show("Bilet iptal edildi!");
                    BiletListesiniYukle();
                    DoluKoltuklariGoster();
                }
                catch (Exception hata)
                {
                    MessageBox.Show("İptal hatası: " + hata.Message);
                }
            }
        
    }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}