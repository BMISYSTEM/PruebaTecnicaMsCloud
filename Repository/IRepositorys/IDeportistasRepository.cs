using PruebaTecnica.Model;

namespace PruebaTecnica.Repository.IRepositorys
{
    public interface IDeportistasRepository
    {

        bool ExistDeportista(string nombre);
        bool ExistDeportista(int id);

        bool CreateDeportista(Deportista deportista);

        ICollection<Deportista> GetDeportistas();

        Deportista? getDeportista(int id);

        bool DeleteDeportista(Deportista deportista);

        bool UpdateDeportista(Deportista deportista);

        bool Save();
    }
}
