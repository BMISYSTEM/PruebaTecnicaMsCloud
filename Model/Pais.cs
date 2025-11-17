using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Model
{
    public class Pais
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Iniciales { get; set; }


        public DateTime CreateAt { get; set; } = DateTime.Now;


        public DateTime? UpdateAt { get; set; }



    }
}
