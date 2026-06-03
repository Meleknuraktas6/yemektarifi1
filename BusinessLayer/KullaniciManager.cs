using System;
using System.Data;
using DataAccessLayer;

namespace BusinessLayer
{
    public class KullaniciManager
    {
        private KullaniciDAL _kullaniciDAL = new KullaniciDAL();

        
        public DataTable GetKullanicilar()
        {
            return _kullaniciDAL.KullanicilariListele();
        }

        
        public string AddKullanici(string adSoyad, string email, string sifre, string rol)
        {
            if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sifre))
            {
                return "Ad Soyad, Email ve Şifre alanları boş bırakılamaz!";
            }

            try
            {
                _kullaniciDAL.KullaniciEkle(adSoyad, email, sifre, rol);
                return "Kullanıcı başarıyla eklendi.";
            }
            catch (Exception ex)
            {
                return "Hata oluştu: " + ex.Message;
            }
        }
    }
}