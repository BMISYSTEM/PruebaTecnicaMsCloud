using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Model
{
    public class Intentos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Modalidad { get; set; }
        [Required]
        public int Arranque { get; set; } = 0;
        [Required]
        public int Envion { get; set; } = 0;

        public int DeportistaId { get; set; }
        [ForeignKey("DeportistaId")]


        public required Deportista Deportista { get; set; }


        public DateTime CreateAt { get; set; } = DateTime.Now;


        public DateTime? UpdateAt { get; set; }
    }
}
