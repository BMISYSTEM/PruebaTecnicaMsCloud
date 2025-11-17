using PruebaTecnica.Data;
using PruebaTecnica.Model;
using PruebaTecnica.Repository.IRepositorys;

namespace PruebaTecnica.Repository
{
    public class DeportistaRepository : IDeportistasRepository
    {
        private readonly AppDbContext _db;

        public DeportistaRepository(AppDbContext db)
        {
            _db = db;
        }

        public bool CreateDeportista(Deportista deportista)
        {
            if (deportista == null)
            {
                return false;
            }
            var deportistaCreate = _db.Deportistas.Add(deportista);
            return Save();
        }

        public bool DeleteDeportista(Deportista deportista)
        {
            var deportistaDelete = _db.Deportistas.Remove(deportista);
            return Save();
        }

        public bool ExistDeportista(string nombre)
        {
            var exist = _db.Deportistas.Any(d => d.Nombre == nombre);
            return exist;
        }

        public bool ExistDeportista(int id)
        {
            var exist = _db.Deportistas.Any(d => d.Id == id);
            return exist;
        }

        public Deportista? getDeportista(int id)
        {
            var deportista = _db.Deportistas.FirstOrDefault(d => d.Id == id);
            return deportista;
        }

        public ICollection<Deportista> GetDeportistas()
        {
            var deportistas = _db.Deportistas.OrderBy(d => d.Nombre).ToList();
            return deportistas;
        }

        public bool Save()
        {
            return _db.SaveChanges() >= 0;
        }

        public bool UpdateDeportista(Deportista deportista)
        {
            var deportistaUpdate = _db.Deportistas.Update(deportista);
            return Save();
        }
    }
}
