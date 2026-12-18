using sınema_otomosyonu.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sınema_otomosyonu
{
    public partial class FilmFormu : Form
    {
        public FilmFormu()
        {
            InitializeComponent();
            
        }
        private int seciliFilmID = 0;
        private string seciliFilmAdi = "";
        Context baglan = new Context();
        Film yenifilm = new Film();
        
        private void FilmFormu_Load(object sender, EventArgs e)
        {
                
        }

        private void filmEkleButton_Click(object sender, EventArgs e)
        {
            try
            {
                Film yenifilm = new Film();
                yenifilm.FilmAdi = filmAdiTextBox.Text;
                yenifilm.FilmTur = filmTuruTextBox.Text;
                yenifilm.SureDakika = Convert.ToInt32(sureTextBox.Text);
                yenifilm.Yonetmen = yonetmenTextBox.Text;
                baglan.filmsinema.Add(yenifilm);
                baglan.SaveChanges();
                MessageBox.Show("Film eklendi!");
                filmlerDataGridView.DataSource = baglan.filmsinema.ToList();

            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message);
            }

        }

        private void filmlerilistele_Click(object sender, EventArgs e)
        {
            filmlerDataGridView.DataSource = baglan.filmsinema.ToList();
           
        }

        private void filmSilButton_Click(object sender, EventArgs e)
        {
            if (filmlerDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek filmi seçin!");
                return;
            }

            int filmID = Convert.ToInt32(filmlerDataGridView.CurrentRow.Cells["FilmID"].Value);

            DialogResult sonuc = MessageBox.Show("Filmi silmek istediğinize emin misiniz?", "Film Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (sonuc == DialogResult.Yes)
            {
                Film bulunan = baglan.filmsinema.Where(x => x.FilmID == filmID).FirstOrDefault();
                baglan.filmsinema.Remove(bulunan);
                baglan.SaveChanges();

                MessageBox.Show("Film silindi!");
                filmlerDataGridView.DataSource = baglan.filmsinema.ToList();
            }
        }
        }
    }
    

