using PruebaTecnica.Model;
using PruebaTecnica.Model.Dtos;

namespace PruebaTecnica.Repository.IRepositorys
{
    public interface IIntentosRepository
    {
        bool ExistIntento(int id);

        bool CreateIntento(Intentos deportista);

        ICollection<Intentos> GetIntentos();

        Intentos? getIntento(int id);

        bool DeleteIntento(Intentos intento);

        bool UpdateIntento(Intentos intento);

        ICollection<ResumenIntentos> getResumenIntentos();

        bool Save();
    }
}
