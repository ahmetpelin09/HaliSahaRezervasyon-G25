using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Enums;
using HaliSaha.Entities.Models;

namespace HaliSaha.Entities.Interfaces;

public interface IRezervasyonRepository
{
    Rezervasyon? IdIleGetir(int rezervasyonId);
    List<Rezervasyon> Filtrele(RezervasyonFiltre filtre);
    List<Rezervasyon> SahayaVeAraligaGoreAktifleriGetir(int sahaId, DateTime aralikBaslangic, DateTime aralikBitis, int? haricRezervasyonId = null);
    List<Rezervasyon> TesiseVeAraligaGoreAktifleriGetir(int tesisId, DateTime aralikBaslangic, DateTime aralikBitis, int? haricRezervasyonId = null);
    bool CakismaVarMi(int sahaId, DateTime yeniBaslangic, DateTime yeniBitis, int? haricRezervasyonId = null);
    int Ekle(Rezervasyon rezervasyon);
    void Guncelle(Rezervasyon rezervasyon);
    void DurumGuncelle(int rezervasyonId, RezervasyonDurumu yeniDurum);
}
