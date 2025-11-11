using System.ComponentModel.DataAnnotations;

namespace Backend.Models.Enums
{
    public enum AdState
    {
        [Display(Name = "Novo")]
        novo,

        [Display(Name = "Em bom estado")]
        bomEstado,

        [Display(Name = "Usado")]
        usado
    }
}