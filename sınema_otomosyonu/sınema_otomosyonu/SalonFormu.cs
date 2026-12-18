using sınema_otomosyonu.Entity;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace sınema_otomosyonu
{
    public partial class SalonFormu : Form
    {
        // Film formundan gelen bilgiler
        private int gelenFilmID = 0;
        private string gelenFilmAdi = "";

        // Normal constructor
        public SalonFormu()
        {
            InitializeComponent();
        }

        // Film formundan açılınca kullanılan constructor
        public SalonFormu(int filmID, string filmAdi)
        {
            InitializeComponent();
            gelenFilmID = filmID;
            gelenFilmAdi = filmAdi;
        }

        Context baglan = new Context();
        Salon salonyeni = new Salon();

        private void salonlistele_Click(object sender, EventArgs e)
        {
            salonlarDataGridView.DataSource = baglan.salonsinema.ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            salonyeni.SalonAdi = salonAdiTextBox.Text;
            salonyeni.KoltukSayisi = Convert.ToInt32(koltukSayisiTextBox.Text);
            baglan.salonsinema.Add(salonyeni);
            baglan.SaveChanges();
        }

        // Bilet Sat butonuna tıklanınca
        private void biletSatButton_Click(object sender, EventArgs e)
        {
            if (salonlarDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir salon seçiniz!");
                return;
            }

            int salonID = Convert.ToInt32(salonlarDataGridView.SelectedRows[0].Cells["SalonID"].Value);
            string salonAdi = salonlarDataGridView.SelectedRows[0].Cells["SalonAdi"].Value.ToString();

            SeansFormu seansFormu = new SeansFormu();
            seansFormu.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        {
            if (salonlarDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir salon seçiniz!");
                return;
            }

            int salonID = Convert.ToInt32(salonlarDataGridView.CurrentRow.Cells["SalonID"].Value);
            string salonAdi = salonlarDataGridView.CurrentRow.Cells["SalonAdi"].Value.ToString();

            SeansFormu seansFormu = new SeansFormu();
            seansFormu.Show();
        }
        }

        private void salonlarDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (salonlarDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek salonu seçin!");
                return;
            }

            int salonID = Convert.ToInt32(salonlarDataGridView.CurrentRow.Cells[0].Value);

            DialogResult sonuc = MessageBox.Show("Salonu silmek istediğinize emin misiniz?", "Salon Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (sonuc == DialogResult.Yes)
            {
                Salon bulunan = baglan.salonsinema.Where(x => x.SalonId == salonID).FirstOrDefault();
                baglan.salonsinema.Remove(bulunan);
                baglan.SaveChanges();

                MessageBox.Show("Salon silindi!");
                salonlarDataGridView.DataSource = baglan.salonsinema.ToList();
            }
        }
    }
}