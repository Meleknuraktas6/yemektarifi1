using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace DataAccessLayer
{
    public class TarifDAL
    {
        
        private string baglantiString = "Server=localhost;Database=yemektarifi;Uid=root;Pwd=252Ahm1552;";

       
        public DataTable TarifleriniListele()
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiString))
                {
                    using (MySqlCommand cmd = new MySqlCommand("sp_TarifListele", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            baglanti.Open();
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Tarif DAL Listeleme Hatası: " + ex.Message);
            }
            return dt;
        }

        
        public void TarifEkle(int kullaniciId, string tarifAdi, string aciklama, int hazirlanmaSuresi, int porsiyon)
        {
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiString))
                {
                    using (MySqlCommand cmd = new MySqlCommand("sp_TarifEkle", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                       
                        cmd.Parameters.AddWithValue("p_KullaniciID", kullaniciId);
                        cmd.Parameters.AddWithValue("p_TarifAdi", tarifAdi);
                        cmd.Parameters.AddWithValue("p_Aciklama", aciklama);
                        cmd.Parameters.AddWithValue("p_HazirlanmaSuresi", hazirlanmaSuresi);
                        cmd.Parameters.AddWithValue("p_Porsiyon", porsiyon);

                        baglanti.Open();
                        cmd.ExecuteNonQuery(); 
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Tarif DAL Ekleme Hatası: " + ex.Message);
            }
        }
    }
}
