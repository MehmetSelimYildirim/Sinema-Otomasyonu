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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace sınema_otomosyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
       
        
        private void Form1_Load(object sender, EventArgs e)
        {
            //veritabnı oluşturma
            using (var dene = new Context())
            {
                //veritabanı yoksa oluşturr ve "true" döner
                dene.Database.CreateIfNotExists();
            }
        }

        private void iptalButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        SqlConnection con;
        SqlDataReader dr;
        SqlCommand com;
        private void girisYapButton_Click(object sender, EventArgs e)
        {
            string user = kullaniciAdiTextBox.Text;
            string pass = sifreTextBox.Text;

            
            con = new SqlConnection(@"data source=.\SQLEXPRESS;initial catalog=data2;integrated security=True;");
            com = new SqlCommand();
            con.Open();
            com.Connection = con;
            com.CommandText = "Select*From Kullanici_Bilgi where kullanici_adi = '" + kullaniciAdiTextBox.Text +
             "'And sifre='" + sifreTextBox.Text + "'";
            dr = com.ExecuteReader();
            if (dr.Read())
            {
                MessageBox.Show("Tebrikler Giriş Başarılı");
                AnaMenuFormu frm = new AnaMenuFormu();
                frm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre");
            }
            con.Close();    
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
