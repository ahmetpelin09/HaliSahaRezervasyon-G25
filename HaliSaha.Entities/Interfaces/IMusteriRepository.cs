using HaliSaha.Entities.Entities;

namespace HaliSaha.Entities.Interfaces;

public interface IMusteriRepository
{
    List<Musteri> TumunuGetir(string? aramaMetni = null);
    Musteri? IdIleGetir(int musteriId);
    Musteri? TelefonIleGetir(string telefon);
    int Ekle(Musteri musteri);
    void Guncelle(Musteri musteri);
    bool RezervasyonuVarMi(int musteriId);
    void Sil(int musteriId);
}
