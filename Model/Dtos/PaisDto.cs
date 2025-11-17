namespace PruebaTecnica.Model.Dtos
{
    public class PaisDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public string Iniciales { get; set; }


        public DateTime CreateAt { get; set; } = DateTime.Now;


        public DateTime? UpdateAt { get; set; }
    }
}
