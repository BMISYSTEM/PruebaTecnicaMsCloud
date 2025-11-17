using PruebaTecnica.Data;
using PruebaTecnica.Model;
using PruebaTecnica.Model.Dtos;
using PruebaTecnica.Repository.IRepositorys;

namespace PruebaTecnica.Repository
{
    public class IntentosRepository : IIntentosRepository
    {
        private readonly AppDbContext _db;

        public IntentosRepository(AppDbContext db)
        {
            _db = db;
        }

        public bool CreateIntento(Intentos deportista)
        {
            var intento = _db.Intentos.Add(deportista);
            return Save();
        }

        public bool DeleteIntento(Intentos intento)
        {
            var delete = _db.Intentos.Remove(intento);
            return Save();
        }

        public bool ExistIntento(int id)
        {
            return _db.Intentos.Any(i => i.Id == id);
        }

        public Intentos? getIntento(int id)
        {
            var intento = _db.Intentos.FirstOrDefault(i => i.Id == id);
            return intento;
        }

        public ICollection<Intentos> GetIntentos()
        {
            var intentos = _db.Intentos.OrderBy(i => i.Id).ToList();
            return intentos;
        }

        public ICollection<ResumenIntentos> getResumenIntentos()
        {
            var intentos = (from i in _db.Intentos
                            join d in _db.Deportistas on i.DeportistaId equals d.Id
                            join p in _db.Paises on d.PaisId equals p.Id

                            select new ResumenIntentos
                            {
                                Id = d.Id,
                                Nombre = d.Nombre,
                                Pais = p.Iniciales,
                                Arranque = i.Arranque,
                                Envion = i.Envion,
                                TotalPeso = i.Arranque + i.Envion,
                            }
                            ).GroupBy(r => r.Id).Select(g => new ResumenIntentos
                            {
                                Id = g.Key,
                                Nombre = g.Select(s => s.Nombre).First().ToString(),
                                Pais = g.Select(n => n.Pais).First().ToString(),
                                Arranque = g.Sum(r => r.Arranque),
                                Envion = g.Sum(r => r.Arranque),
                                TotalPeso = g.Sum(r => r.Arranque) + g.Sum(r => r.Arranque),
                            }).ToList();

            return intentos;
        }

        public bool Save()
        {
            return _db.SaveChanges() >= 0;
        }

        public bool UpdateIntento(Intentos intento)
        {
            var update = _db.Intentos.Update(intento);
            return Save();
        }



    }
}
