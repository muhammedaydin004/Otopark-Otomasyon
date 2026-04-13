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

namespace otopark_otomasyonu
{
    public partial class Satis_Listeleme : Form
    {
        public Satis_Listeleme()
        {
            InitializeComponent();
        }

        private SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-5CC9CTE\\SQLEXPRESS;Initial Catalog=araç_otopark;Integrated Security=True;");
        private DataSet daset = new DataSet();
        private void Satis_Listeleme_Load(object sender, EventArgs e)
        {
            SatislariListele();
            Hesapla();
        }

        private void Hesapla()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select sum(tutar)from satis", baglanti);
            label1.Text = "Toplam Tutar =" + komut.ExecuteScalar() + "TL";
            baglanti.Close();
        }

        private void SatislariListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from satis", baglanti);
            adtr.Fill(daset, "satis");
            dataGridView1.DataSource = daset.Tables["satis"];
            baglanti.Close();
        }
    }
}
