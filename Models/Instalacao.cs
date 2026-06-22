using ServicosTecnicos.Enums;

namespace ServicosTecnicos.Models
{
    public class Instalacao : Servico
    {
        public override TipoServico Tipo => TipoServico.Instalacao;
        public override decimal PrecoBase => 200.00m;
        public int QuantidadePontos { get; private set; }
        public string LocalInstalacao { get; private set; }

        public Instalacao(int id, string descricao, int quantidadePontos, string localInstalacao)
            : base(id, descricao)
        {
            if (quantidadePontos <= 0)
                throw new ArgumentException("Quantidade de pontos deve ser maior que zero");

            if (string.IsNullOrWhiteSpace(localInstalacao))
                throw new ArgumentException("Local obrigatorio");

            QuantidadePontos = quantidadePontos;
            LocalInstalacao = localInstalacao;
        }

        public override decimal CalcularValor()
        {
            return PrecoBase * QuantidadePontos;
        }

        public override string ObterFormaExecucao()
        {
            return $"Instalacao em {QuantidadePontos} ponto(s) no local {LocalInstalacao}, com configuracao e testes";
        }

        public override string ExibirResumo()
        {
            return base.ExibirResumo() + $" | {QuantidadePontos} ponto(s) em {LocalInstalacao}";
        }
    }
}
