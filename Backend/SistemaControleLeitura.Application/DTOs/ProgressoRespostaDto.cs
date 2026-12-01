using System.ComponentModel.DataAnnotations;

namespace SistemaControleLeitura.Application.DTOs {
    public class ProgressoRespostaDto {

        public int Id { get; set; }
        public int LeituraId { get; set; }
        public int Pagina { get; set; }
        public DateTime DataRegistro { get; set; }
        public string PercentualConclusao { get; set; } = string.Empty;
    }
}
