using System.Net.Mail;
using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Interfaces;

namespace HaliSaha.BLL;

public class MusteriServisi
{
    private readonly IMusteriRepository _musteriRepository;

    public MusteriServisi(IMusteriRepository musteriRepository)
    {
        _musteriRepository = musteriRepository;
    }

    public List<Musteri> MusterileriGetir(string? aramaMetni = null)
    {
        return _musteriRepository.TumunuGetir(aramaMetni);
    }

    public Musteri? MusteriGetir(int musteriId)
    {
        return _musteriRepository.IdIleGetir(musteriId);
    }

    public Musteri MusteriEkle(string adSoyad, string telefon, string? eposta)
    {
        Dogrula(adSoyad, telefon, eposta, null);

        string temizTelefon = telefon.Trim();
        Musteri musteri = new()
        {
            AdSoyad = adSoyad.Trim(),
            Telefon = temizTelefon,
            Eposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim(),
            AktifMi = true,
            KayitTarihi = DateTime.Now
        };

        int id = _musteriRepository.Ekle(musteri);
        musteri.Id = id;
        return musteri;
    }

    public void MusteriGuncelle(int musteriId, string adSoyad, string telefon, string? eposta)
    {
        Musteri? mevcut = _musteriRepository.IdIleGetir(musteriId);
        if (mevcut == null)
        {
            throw new InvalidOperationException("Güncellenecek müşteri bulunamadı.");
        }

        Dogrula(adSoyad, telefon, eposta, musteriId);

        mevcut.AdSoyad = adSoyad.Trim();
        mevcut.Telefon = telefon.Trim();
        mevcut.Eposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim();
        mevcut.AktifMi = true;

        _musteriRepository.Guncelle(mevcut);
    }

    public void MusteriSil(int musteriId)
    {
        if (musteriId <= 0)
        {
            throw new InvalidOperationException("Silinecek müşteri seçilmedi.");
        }

        Musteri? mevcut = _musteriRepository.IdIleGetir(musteriId);
        if (mevcut == null)
        {
            throw new InvalidOperationException("Silinecek müşteri bulunamadı.");
        }

        if (_musteriRepository.RezervasyonuVarMi(musteriId))
        {
            throw new InvalidOperationException("Bu müşteriye ait rezervasyon kayıtları bulunduğu için müşteri silinemez.");
        }

        _musteriRepository.Sil(musteriId);
    }

    public void MusteriBilgileriniDogrula(string adSoyad, string telefon, string? eposta)
    {
        if (string.IsNullOrWhiteSpace(adSoyad) || adSoyad.Trim().Length < 3)
        {
            throw new InvalidOperationException("Ad Soyad en az 3 karakter olmalıdır.");
        }

        if (string.IsNullOrWhiteSpace(telefon) || telefon.Trim().Length < 7)
        {
            throw new InvalidOperationException("Lütfen geçerli bir telefon numarası giriniz.");
        }

        if (!string.IsNullOrWhiteSpace(eposta))
        {
            try
            {
                MailAddress kontrol = new(eposta.Trim());
                if (string.IsNullOrWhiteSpace(kontrol.Address))
                {
                    throw new InvalidOperationException("Lütfen geçerli bir e-posta adresi giriniz.");
                }
            }
            catch
            {
                throw new InvalidOperationException("Lütfen geçerli bir e-posta adresi giriniz.");
            }
        }
    }

    public Musteri MusteriGetirVeyaOlustur(string adSoyad, string telefon, string? eposta)
    {
        MusteriBilgileriniDogrula(adSoyad, telefon, eposta);

        string temizAdSoyad = adSoyad.Trim();
        string temizTelefon = telefon.Trim();
        string? temizEposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim();

        Musteri? mevcut = _musteriRepository.TelefonIleGetir(temizTelefon);
        if (mevcut != null)
        {
            mevcut.AdSoyad = temizAdSoyad;
            mevcut.Eposta = temizEposta;
            mevcut.AktifMi = true;
            _musteriRepository.Guncelle(mevcut);
            return mevcut;
        }

        Musteri yeniMusteri = new()
        {
            AdSoyad = temizAdSoyad,
            Telefon = temizTelefon,
            Eposta = temizEposta,
            AktifMi = true,
            KayitTarihi = DateTime.Now
        };

        int id = _musteriRepository.Ekle(yeniMusteri);
        yeniMusteri.Id = id;
        return yeniMusteri;
    }

    private void Dogrula(string adSoyad, string telefon, string? eposta, int? haricMusteriId)
    {
        MusteriBilgileriniDogrula(adSoyad, telefon, eposta);

        Musteri? ayniTelefonlu = _musteriRepository.TelefonIleGetir(telefon.Trim());
        if (ayniTelefonlu != null && (!haricMusteriId.HasValue || ayniTelefonlu.Id != haricMusteriId.Value))
        {
            throw new InvalidOperationException("Bu telefon numarası ile kayıtlı başka bir müşteri bulunmaktadır.");
        }
    }
}
