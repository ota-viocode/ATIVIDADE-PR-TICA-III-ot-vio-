using ServicosTecnicos.Enums;

namespace ServicosTecnicos.Models
{
    public abstract class Servico
    {
        public int Id { get; private set; }
        public abstract TipoServico Tipo { get; }
        public abstract decimal PrecoBase { get; }
        public string Descricao { get; private set; }

        protected Servico(int id, string descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentException("Descricao obrigatoria");

            Id = id;
            Descricao = descricao;
        }

        public abstract decimal CalcularValor();
        public abstract string ObterFormaExecucao();

        public virtual string ExibirResumo()
        {
            return $"[{Id}] {Tipo} - {Descricao} | Preco base: R$ {PrecoBase:F2} | Valor: R$ {CalcularValor():F2}";
        }
    }
}
