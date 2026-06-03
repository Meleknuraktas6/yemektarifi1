using System;
using System.Data;
using DataAccessLayer;

namespace BusinessLayer
{
    public class TarifManager
    {
        private TarifDAL _tarifDAL = new TarifDAL();

       
        public DataTable GetTarifler()
        {
            return _tarifDAL.TarifleriniListele();
        }

        
        public string AddTarif(string kullaniciIdStr, string tarifAdi, string aciklama, string sureStr, string porsiyonStr)
        {
            
            if (string.IsNullOrEmpty(kullaniciIdStr) || string.IsNullOrEmpty(tarifAdi) || string.IsNullOrEmpty(aciklama))
            {
                return "Lütfen Kullanıcı ID, Tarif Adı ve Açıklama alanlarını doldurun!";
            }

            
            if (!int.TryParse(kullaniciIdStr, out int kullaniciId))
                return "Kullanıcı ID geçerli bir sayı olmalıdır!";

            if (!int.TryParse(sureStr, out int sure))
                sure = 0; 

            if (!int.TryParse(porsiyonStr, out int porsiyon))
                porsiyon = 1; 

            try
            {
                
                _tarifDAL.TarifEkle(kullaniciId, tarifAdi, aciklama, sure, porsiyon);
                return "Tarif başarıyla eklendi.";
            }
            catch (Exception ex)
            {
                return "Tarif eklenirken hata oluştu: " + ex.Message;
            }
        }
    }
}