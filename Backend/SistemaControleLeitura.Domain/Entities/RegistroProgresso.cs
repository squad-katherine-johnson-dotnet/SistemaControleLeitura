namespace SistemaControleLeitura.Domain.Entities {
    public class RegistroProgresso {

        public int Id { get; private set; }
        public int LeituraId { get; private set; }
        public int Pagina { get; private set; }
        public DateTime DataRegistro { get; private set; }

        public RegistroProgresso(int leituraId, int pagina, DateTime dataRegistro) {

            if (leituraId <= 0) throw new ArgumentException("O identificador de leitura deve ser maior que zero.");

            if (pagina <= 0) throw new ArgumentException("A página informada deve ser maior que zero.");

            if (dataRegistro == default) throw new ArgumentException("A data de registro deve ser informada.");

            LeituraId = leituraId;
            Pagina = pagina;
            DataRegistro = dataRegistro;
        }
    }
}
