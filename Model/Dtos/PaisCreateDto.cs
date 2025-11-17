using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Model.Dtos
{
    public class PaisCreateDto
    {
        [Required(ErrorMessage = "El nombre del pais es requerido")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "Las iniciales del pais son requeridas")]

        public string Iniciales { get; set; }


        public DateTime CreateAt { get; set; } = DateTime.Now;


        public DateTime? UpdateAt { get; set; }
    }
}
