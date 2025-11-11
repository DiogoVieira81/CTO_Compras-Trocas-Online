using System.ComponentModel.DataAnnotations;

namespace Backend.Models.Enums
{
    public enum ReportState
    {
        [Display(Name = "Aprovada")]
        aprovada,

        [Display(Name = "Negada")]
        negada,

        [Display(Name = "Em analise")]
        analise
    }
}