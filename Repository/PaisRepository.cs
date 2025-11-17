using PruebaTecnica.Data;
using PruebaTecnica.Model;
using PruebaTecnica.Model.Dtos;
using PruebaTecnica.Repository.IRepositorys;

namespace PruebaTecnica.Repository
{
    public class PaisRepository : IPaisRepository
    {
        private readonly AppDbContext _db;

        public PaisRepository(AppDbContext db)
        {
            _db = db;
        }

        public bool CreatePais(Pais pais)
        {

            var createPais = _db.Paises.Add(pais);
            return Save();
        }

        public bool DeletePais(Pais pais)
        {
            _db.Paises.Remove(pais);
            return Save();

        }

        public bool ExistePais(string nombre)
        {
            var existPais = _db.Paises.Any(p => p.Nombre == nombre);
            return existPais;
        }

        public bool ExistePais(int id)
        {
            var existPais = _db.Paises.FirstOrDefault(p => p.Id == id);
            if (existPais == null)
            {
                return false;
            }
            return true;
        }

        public Pais? getPais(int id)
        {
            var pais = _db.Paises.FirstOrDefault(p => p.Id == id);
            return pais;
        }

        public ICollection<Pais> GetPaises()
        {
            var paises = _db.Paises.OrderBy(p => p.Nombre).ToList();
            return paises;
        }

        public bool Save()
        {
            return _db.SaveChanges() > 0;
        }

        public bool UpdatePais(PaisDto paisDto)
        {
            if (!ExistePais(paisDto.Id))
            {
                return false;
            }
            var pais = new Pais()
            {
                Id = paisDto.Id,
                Iniciales = paisDto.Iniciales,
                Nombre = paisDto.Nombre,
                UpdateAt = DateTime.Now
            };
            _db.Paises.Update(pais);
            return Save();
        }
    }
}
