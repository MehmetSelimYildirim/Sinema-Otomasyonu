using sınema_otomosyonu.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sınema_otomosyonu
{
    public partial class AnaMenuFormu : Form
    {
        public AnaMenuFormu()
        {
            InitializeComponent();
        }
        
        
        private void AnaMenuFormu_Load(object sender, EventArgs e)
        {

        }

        private void cikisYapButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void filmIslemleriButton_Click(object sender, EventArgs e)
        {
            FilmFormu frm = new FilmFormu();
            frm.Show();
        }

        private void salonIslemleriButton_Click(object sender, EventArgs e)
        {
            SalonFormu frm = new SalonFormu();
            frm.Show();
        }

        private void seansIslemleriButton_Click(object sender, EventArgs e)
        {
            SeansFormu frm = new SeansFormu();
            frm.Show();
        }   
        }
    }

