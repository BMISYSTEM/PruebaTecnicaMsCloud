using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Model
{
    public class Logs
    {
        [Key]
        public int Id { get; set; }

        public string Mensaje { get; set; }

        public string Level { get; set; }


    }
}
