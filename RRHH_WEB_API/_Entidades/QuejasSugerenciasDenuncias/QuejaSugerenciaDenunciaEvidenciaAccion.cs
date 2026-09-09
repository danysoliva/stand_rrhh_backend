using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RRHH_WEB_API._Entidades.QuejasSugerenciasDenuncias
{
    public class QuejaSugerenciaDenunciaEvidenciaAccion
    {
        [Key]
        public int Id { get; set; }

        public int IdAccionCorrectiva { get; set; }

        [Required]
        [StringLength(500)]
        public string RutaArchivo { get; set; }

        [StringLength(255)]
        public string NombreOriginal { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUnico { get; set; }

        public DateTime FechaSubida { get; set; }

        // Propiedad de navegación inversa y relación de Llave Foránea explicitada para EF Core
        [ForeignKey("IdAccionCorrectiva")]
        public virtual QuejaSugerenciaDenunciaAccionCorrectiva AccionCorrectiva { get; set; }
    }
}
