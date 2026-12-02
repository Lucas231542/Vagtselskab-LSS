using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace VagtLib
{
    public class VagtRapport
    {
    public int VagtRapportId { get; set; }
    public int VagtId { get; set; }
    public int BrugerId { get; set; }
    [Required(ErrorMessage = "Rapporten må ikke være tom")]
    [MinLength(40, ErrorMessage = "Rapporten skal være mindst 40 tegn")]


    public string Rapport { get; set; }
    
    }
}
