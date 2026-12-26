using HaliSaha.Entities.Entities;

namespace HaliSaha.Entities.Interfaces;

public interface ISahaRepository
{
    List<Saha> TumunuGetir();
    List<Saha> TesiseGoreGetir(int tesisId);
    Saha? IdIleGetir(int sahaId);
}
