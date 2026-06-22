using ServicosTecnicos.Enums;

namespace ServicosTecnicos.Models
{
    public class Suporte : Servico
    {
        public override TipoServico Tipo => TipoServico.Suporte;
        public override decimal PrecoBase => 80.00m;
        public int HorasContratadas { get; private set; }
        public string NivelSuporte { get; private set; }

        public Suporte(int id, string descricao, int horasContratadas, string nivelSuporte)
            : base(id, descricao)
        {
            if (horasContratadas <= 0)
                throw new ArgumentException("Horas devem ser maiores que zero");

            if (string.IsNullOrWhiteSpace(nivelSuporte))
                throw new ArgumentException("Nivel de suporte obrigatorio");

            HorasContratadas = horasContratadas;
            NivelSuporte = nivelSuporte;
        }

        public override decimal CalcularValor()
        {
            return PrecoBase * HorasContratadas;
        }

        public override string ObterFormaExecucao()
        {
            return $"Atendimento {NivelSuporte} por {HorasContratadas}h via acesso remoto e/ou telefonema";
        }

        public override string ExibirResumo()
        {
            return base.ExibirResumo() + $" | {HorasContratadas}h ({NivelSuporte})";
        }
    }
}
