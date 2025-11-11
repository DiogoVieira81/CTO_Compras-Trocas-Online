using System.ComponentModel.DataAnnotations;

namespace Backend.Models.Enums
{
    public enum Approval
    {
        [Display(Name = "Aprovado")]
        aprovado,

        [Display(Name = "Rejeitado")]
        rejeitado,

        [Display(Name = "Em análise")]
        analise
    }
}