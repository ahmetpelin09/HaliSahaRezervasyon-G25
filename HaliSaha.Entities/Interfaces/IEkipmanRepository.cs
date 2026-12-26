using HaliSaha.Entities.Entities;

namespace HaliSaha.Entities.Interfaces;

public interface IEkipmanRepository
{
    List<EkipmanTuru> TumTurleriGetir();
    EkipmanTuru? IdIleGetir(int ekipmanTuruId);
    EkipmanTuru? KodIleGetir(string kod);
}
