using ServicosTecnicos.Enums;

namespace ServicosTecnicos.Models
{
    public class OrdemServico
    {
        public int Id { get; private set; }
        public Cliente Cliente { get; private set; }
        public Tecnico Tecnico { get; private set; }
        public Servico Servico { get; private set; }
        public DateTime DataAbertura { get; private set; }
        public DateTime? DataFinalizacao { get; private set; }
        public StatusOrdem Status { get; private set; }
        public decimal Valor { get; private set; }
        public string Observacoes { get; private set; }

        public OrdemServico(int id, Cliente cliente, Servico servico)
        {
            Id = id;
            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
            Servico = servico ?? throw new ArgumentNullException(nameof(servico));
            DataAbertura = DateTime.Now;
            Status = StatusOrdem.Aberta;
            Valor = 0;
            Observacoes = "";
        }

        public void IniciarExecucao(Tecnico tecnico)
        {
            if (Status != StatusOrdem.Aberta)
                throw new InvalidOperationException("Ordem nao esta aberta");

            Tecnico = tecnico ?? throw new ArgumentNullException(nameof(tecnico));
            Status = StatusOrdem.EmExecucao;
        }

        public void Finalizar()
        {
            if (Status != StatusOrdem.EmExecucao)
                throw new InvalidOperationException("Ordem nao esta em execucao");

            Valor = Servico.CalcularValor();
            DataFinalizacao = DateTime.Now;
            Status = StatusOrdem.Finalizada;
        }

        public void Cancelar()
        {
            if (Status == StatusOrdem.Finalizada)
                throw new InvalidOperationException("Ordem finalizada nao pode ser cancelada");

            Status = StatusOrdem.Cancelada;
        }

        public void AdicionarObservacao(string observacao)
        {
            if (!string.IsNullOrWhiteSpace(observacao))
                Observacoes += observacao + " ";
        }

        public override string ToString()
        {
            string tecnico = Tecnico != null ? Tecnico.Nome : "Nao atribuido";
            string dataFin = DataFinalizacao.HasValue ? DataFinalizacao.Value.ToString("dd/MM/yyyy HH:mm") : "-";
            return $"OS {Id} | {Servico.Tipo} | Cliente: {Cliente.Nome} | Tecnico: {tecnico} | Status: {Status} | Valor: R$ {Valor:F2} | Abertura: {DataAbertura:dd/MM/yyyy} | Final: {dataFin}";
        }
    }
}
