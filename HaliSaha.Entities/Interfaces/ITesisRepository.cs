using HaliSaha.Entities.Entities;

namespace HaliSaha.Entities.Interfaces;

public interface ITesisRepository
{
    List<Tesis> TumunuGetir();
    Tesis? IdIleGetir(int tesisId);
}
