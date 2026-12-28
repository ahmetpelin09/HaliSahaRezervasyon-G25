using HaliSaha.BLL;
using HaliSaha.UI.Forms;

namespace HaliSaha.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        string? connectionString = UygulamaServisleri.BaglantiDizesiniOku(AppContext.BaseDirectory, out string okumaHatasi);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            MessageBox.Show(
                $"MySQL bağlantı dizesi okunamadı.\n\n{okumaHatasi}\n\n" +
                "Lütfen HaliSaha.UI/appsettings.json dosyasını appsettings.example.json şablonuna göre düzenleyiniz.",
                "Yapılandırma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        if (!UygulamaServisleri.BaglantiTestEt(connectionString, out string baglantiHatasi))
        {
            MessageBox.Show(
                "MySQL veritabanına bağlanılamadı.\n\n" +
                $"Hata: {baglantiHatasi}\n\n" +
                "Kontrol Adımları:\n" +
                "1. Fakülte dışındaysanız Check Point VPN (vpn.uludag.edu.tr) bağlantınızın açık olduğundan emin olun.\n" +
                "2. appsettings.json içindeki sunucu (172.21.54.250), port (30306), öğrenci numarası ve şifre bilgilerini kontrol edin.\n" +
                "3. database/01_schema.sql ve database/02_seed.sql betiklerini veritabanınızda çalıştırın.",
                "MySQL Bağlantı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        UygulamaServisleri servisler = UygulamaServisleri.Olustur(connectionString);
        Application.Run(new FrmTesisSecim(
            servisler.TesisServisi,
            servisler.MusteriServisi,
            servisler.EkipmanServisi,
            servisler.RezervasyonServisi));
    }
}
