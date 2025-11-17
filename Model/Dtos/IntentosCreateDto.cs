namespace PruebaTecnica.Model.Dtos
{
    public class IntentosCreateDto
    {
        public string Modalidad { get; set; } = string.Empty;
        public int Arranque { get; set; } = 0;
        public int Envion { get; set; } = 0;
        public int DeportistaId { get; set; }


        public DateTime CreateAt { get; set; } = DateTime.Now;


        public DateTime? UpdateAt { get; set; }
    }
}
