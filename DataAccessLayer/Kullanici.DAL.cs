using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace DataAccessLayer
{
    public class KullaniciDAL
    {
        
        private string baglantiString = "Server=localhost;Database=yemektarifi;Uid=root;Pwd=252Ahm1552;";

        
        public DataTable KullanicilariListele()
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiString))
                {
                    using (MySqlCommand cmd = new MySqlCommand("sp_KullaniciListele", baglanti))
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
                throw new Exception("DAL Listeleme Hatası: " + ex.Message);
            }
            return dt;
        }

        
        public void KullaniciEkle(string adSoyad, string email, string sifre, string rol)
        {
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiString))
                {
                    using (MySqlCommand cmd = new MySqlCommand("sp_KullaniciEkle", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                       
                        cmd.Parameters.AddWithValue("p_AdSoyad", adSoyad);
                        cmd.Parameters.AddWithValue("p_Email", email);
                        cmd.Parameters.AddWithValue("p_Sifre", sifre);
                        cmd.Parameters.AddWithValue("p_Rol", rol);

                        baglanti.Open();
                        cmd.ExecuteNonQuery(); 
                    }
                }
            }
            catch (Exception ex)
            {
                
                throw new Exception("DAL Ekleme Hatası: " + ex.Message);
            }
        }
    }
}