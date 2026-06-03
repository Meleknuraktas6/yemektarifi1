using BusinessLayer;
using System;
using System.Windows.Forms;

namespace yemektarifi
{
    public partial class Form2 : Form
    {
        
        private TarifManager _tarifManager = new TarifManager();

        public Form2()
        {
            InitializeComponent();
        }

        
        private void Form2_Load(object sender, EventArgs e)
        {
            TarifleriYenile();
        }

        
        private void TarifleriYenile()
        {
            try
            {
               
                dgvTarifler.DataSource = _tarifManager.GetTarifler();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tarif Listeleme Hatası: " + ex.Message);
            }
        }

        
        private void btnTarifYukle_Click(object sender, EventArgs e)
        {
            try
            {
                
                string sonucMesaji = _tarifManager.AddTarif(
                    txtTarifKullaniciID.Text,
                    txtTarifAdi.Text,
                    txtAciklama.Text,
                    txtSure.Text,
                    txtPorsiyon.Text
                );

               
                MessageBox.Show(sonucMesaji);

                
                if (sonucMesaji.Contains("başarıyla"))
                {
                    TarifleriYenile(); 

                    txtTarifKullaniciID.Clear();
                    txtTarifAdi.Clear();
                    txtAciklama.Clear();
                    txtSure.Clear();
                    txtPorsiyon.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tarif Kaydetme Hatası: " + ex.Message);
            }
        }
    }
}