using ServicosTecnicos.Enums;

namespace ServicosTecnicos.Models
{
    public class Manutencao : Servico
    {
        public override TipoServico Tipo => TipoServico.Manutencao;
        public override decimal PrecoBase => 150.00m;
        public string Equipamento { get; private set; }
        public string CategoriaManutencao { get; private set; }

        public Manutencao(int id, string descricao, string equipamento, string categoriaManutencao)
            : base(id, descricao)
        {
            if (string.IsNullOrWhiteSpace(equipamento))
                throw new ArgumentException("Equipamento obrigatorio");

            if (string.IsNullOrWhiteSpace(categoriaManutencao))
                throw new ArgumentException("Categoria obrigatoria");

            Equipamento = equipamento;
            CategoriaManutencao = categoriaManutencao;
        }

        public override decimal CalcularValor()
        {
            return PrecoBase + (PrecoBase * 0.10m);
        }

        public override string ObterFormaExecucao()
        {
            return $"Diagnostico do {Equipamento}, substituicao de pecas ({CategoriaManutencao}) e testes finais";
        }

        public override string ExibirResumo()
        {
            return base.ExibirResumo() + $" | Equip: {Equipamento} ({CategoriaManutencao})";
        }
    }
}
