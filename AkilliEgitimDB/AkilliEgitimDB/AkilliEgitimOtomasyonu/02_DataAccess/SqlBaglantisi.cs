using System.Data.SqlClient;
using System.Configuration;

namespace AkilliEgitimOtomasyonu._02_DataAccess
{
    class SqlBaglantisi
    {
        // Tek bir noktadan bağlantı nesnesi üretiyoruz.
        public static SqlConnection Baglanti()
        {
            // App.config dosyasından bağlantı cümlesini okuyoruz
            string baglantiAdresi = ConfigurationManager.ConnectionStrings["EgitimContext"].ConnectionString;

            SqlConnection baglan = new SqlConnection(baglantiAdresi);

            // Eğer bağlantı kapalıysa açıyoruz
            if (baglan.State != System.Data.ConnectionState.Open)
            {
                baglan.Open();
            }
            return baglan;
        }
    }
}