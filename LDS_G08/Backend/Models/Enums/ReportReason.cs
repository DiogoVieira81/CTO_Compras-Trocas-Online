using System.ComponentModel.DataAnnotations;

namespace Backend.Models.Enums
{
    public enum ReportReason
    {
        [Display(Name = "Dados_de_vendedor_errados")]
        dadosErrados,

        [Display(Name = "Problemas com o artigo/serviço")]
        problemas,

        [Display(Name = "Anúncio enganoso(não fraudulento)")]
        anuncioEnganoso,

        [Display(Name = "Fraude")]
        fraude,

        [Display(Name = "Conteúdo ofensivo ou de mau gosto")]
        conteudoOfensivo
    }
}