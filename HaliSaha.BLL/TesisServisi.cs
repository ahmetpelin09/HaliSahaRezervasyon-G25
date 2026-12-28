using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Interfaces;

namespace HaliSaha.BLL;

public class TesisServisi
{
    private readonly ITesisRepository _tesisRepository;
    private readonly ISahaRepository _sahaRepository;

    public TesisServisi(ITesisRepository tesisRepository, ISahaRepository sahaRepository)
    {
        _tesisRepository = tesisRepository;
        _sahaRepository = sahaRepository;
    }

    public List<Tesis> TumTesisleriGetir()
    {
        return _tesisRepository.TumunuGetir();
    }

    public Tesis? TesisGetir(int tesisId)
    {
        return _tesisRepository.IdIleGetir(tesisId);
    }

    public List<Saha> TesiseGoreSahalariGetir(int tesisId)
    {
        return _sahaRepository.TesiseGoreGetir(tesisId);
    }

    public List<Saha> TumSahalariGetir()
    {
        return _sahaRepository.TumunuGetir();
    }

    public Saha? SahaGetir(int sahaId)
    {
        return _sahaRepository.IdIleGetir(sahaId);
    }
}
