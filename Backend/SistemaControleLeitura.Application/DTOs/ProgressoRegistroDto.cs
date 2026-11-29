using System.ComponentModel.DataAnnotations;

namespace SistemaControleLeitura.Application.DTOs {
    public class ProgressoRegistroDto {

        [Required(ErrorMessage = "A quantidade de páginas é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "A página deve ser maior que zero.")]
        public int Pagina { get; set; }

    }
}
