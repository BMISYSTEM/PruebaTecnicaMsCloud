using PruebaTecnica.Model;
using PruebaTecnica.Model.Dtos;

namespace PruebaTecnica.Repository.IRepositorys
{
    public interface IPaisRepository
    {
        bool ExistePais(string nombre);
        bool ExistePais(int id);

        bool CreatePais(Pais pais);

        ICollection<Pais> GetPaises();

        Pais? getPais(int id);

        bool DeletePais(Pais pais);

        bool UpdatePais(PaisDto paisDto);

        bool Save();

    }
}
