using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniJira.Models
{
    public class Tarea
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;
        
        public bool Completada { get; set; }

        [ForeignKey("Proyecto")]
        public int ProyectoId { get; set; }
        public Proyecto? Proyecto { get; set; }
    }
}