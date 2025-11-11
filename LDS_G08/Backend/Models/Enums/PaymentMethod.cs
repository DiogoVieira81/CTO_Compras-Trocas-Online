using System.ComponentModel.DataAnnotations;

namespace Backend.Models.Enums
{
    public enum PaymentMethod
    {
        [Display(Name = "Por selecionar")]
        porSelecionar,

        [Display(Name = "MBWay")]
        mbway,

        [Display(Name = "Cartao bancario")]
        cartao
    }
}