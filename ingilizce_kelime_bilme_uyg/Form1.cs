using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace ingilizce_kelime_bilme_uyg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int kelime = 0;
        int sure = 30; 
        int skor = 0;

        OleDbConnection bgl = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\\sozluk.accdb");
        Random rnd = new Random();
        void getir()
        {

            int sayi;
            sayi = rnd.Next(1, 101);

            lblCevap.Text = sayi.ToString();

            bgl.Open();
            OleDbCommand komut = new OleDbCommand("select * from sozluk where id=@p1", bgl);
            komut.Parameters.AddWithValue("@p1", sayi);
            OleDbDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                textBox1.Text = dr[1].ToString();   // ingilizce kelimeyi textBox1e yazdırır...
                lblCevap.Text = dr[2].ToString();   // türkçe kelimeyi textBox2ye yazdırır...

            }
            {
                bgl.Close();

            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            getir();
            timer1.Interval = 1000; 
            timer1.Start();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (lblCevap.Text==textBox2.Text)
            {
                kelime++;
                skor++;
                
                lblKelime.Text = kelime.ToString();
                lblSkor.Text = skor.ToString();
                textBox2.Clear();
                getir();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sure--;
            lblSure.Text = sure.ToString();
            if (sure ==0)
            {
                textBox1.Enabled = false; 
                textBox2.Enabled = false   ;
                MessageBox.Show("Süreniz BİTTİ! Skorunuz: " + skor.ToString());
            }
        }
    }
}
