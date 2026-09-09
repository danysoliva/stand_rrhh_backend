using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RRHH_WEB_API._Entidades.QuejasSugerenciasDenuncias
{
    public class QuejaSugerenciaDenunciaAccionCorrectiva
    {
        [Key]
        public int Id { get; set; }

        public int IdQuejaSugerenciaDenuncia { get; set; }

        [Required]
        public string DescripcionAccion { get; set; }

        public DateTime FechaImplementacion { get; set; }

        public int? IdUsuarioResponsable { get; set; }

        public bool Enable { get; set; }

        // Propiedad de navegación hacia las evidencias relacionadas
        public virtual ICollection<QuejaSugerenciaDenunciaEvidenciaAccion> Evidencias { get; set; } = new List<QuejaSugerenciaDenunciaEvidenciaAccion>();
    }
}
