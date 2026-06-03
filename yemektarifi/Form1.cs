using BusinessLayer;
using System;
using System.Windows.Forms;

namespace yemektarifi
{
    public partial class Form1 : Form
    {

        private KullaniciManager _kullaniciManager = new KullaniciManager();

        public Form1()
        {
            InitializeComponent();
            button2.Visible = true; 
            button2.BringToFront();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriYenile();
        }


        private void VerileriYenile()
        {
            try
            {

                dataGridView1.DataSource = _kullaniciManager.GetKullanicilar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme Hatasý: " + ex.Message);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                string mesaj = _kullaniciManager.AddKullanici(txtAdSoyad.Text, txtEmail.Text, txtSifre.Text, "Kullanýcý");


                MessageBox.Show(mesaj);


                if (mesaj.Contains("baþarýyla"))
                {
                    VerileriYenile();


                    txtAdSoyad.Clear();
                    txtEmail.Clear();
                    txtSifre.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme Hatasý: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 tarifEkrani = new Form2();
            tarifEkrani.Show();
        }
    }
}