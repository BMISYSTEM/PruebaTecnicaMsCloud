namespace PruebaTecnica.Model.Dtos
{
    public class DeportistaDto
    {
        public string Nombre { get; set; }

        public int PaisId { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.Now;


        public DateTime? UpdateAt { get; set; }

    }
}
