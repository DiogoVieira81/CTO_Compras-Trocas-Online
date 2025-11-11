using System.ComponentModel.DataAnnotations;

namespace Backend.Models.Enums
{
    public enum TransactionState
    {
        [Display(Name = "Pendente")]
        pendente,

        [Display(Name = "Enviado para o armazem")]
        enviado,

        [Display(Name = "Recebido")]
        recebido
    }
}