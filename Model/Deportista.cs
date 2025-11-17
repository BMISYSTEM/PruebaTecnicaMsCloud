using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Model
{
    public class Deportista
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        public int PaisId { get; set; }
        [ForeignKey("PaisId")]

        public required Pais Pais { get; set; }


        public DateTime CreateAt { get; set; } = DateTime.Now;


        public DateTime? UpdateAt { get; set; }
    }
}
