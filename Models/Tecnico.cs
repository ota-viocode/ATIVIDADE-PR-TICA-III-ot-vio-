using ServicosTecnicos.Enums;

namespace ServicosTecnicos.Models
{
    public class Tecnico
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public string Especialidade { get; private set; }
        public string RegistroProfissional { get; private set; }
        public List<OrdemServico> OrdensExecutadas { get; private set; }

        public Tecnico(int id, string nome, string especialidade, string registroProfissional)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome obrigatorio");

            if (string.IsNullOrWhiteSpace(especialidade))
                throw new ArgumentException("Especialidade obrigatoria");

            if (string.IsNullOrWhiteSpace(registroProfissional))
                throw new ArgumentException("Registro profissional obrigatorio");

            Id = id;
            Nome = nome;
            Especialidade = especialidade;
            RegistroProfissional = registroProfissional;
            OrdensExecutadas = new List<OrdemServico>();
        }

        public void ExecutarOrdem(OrdemServico ordem)
        {
            if (ordem == null)
                throw new ArgumentNullException(nameof(ordem));

            if (ordem.Status != StatusOrdem.Aberta)
                throw new InvalidOperationException("Apenas ordens abertas podem ser executadas");

            ordem.IniciarExecucao(this);
        }

        public void FinalizarOrdem(OrdemServico ordem)
        {
            if (ordem == null)
                throw new ArgumentNullException(nameof(ordem));

            if (ordem.Tecnico == null || ordem.Tecnico.Id != this.Id)
                throw new InvalidOperationException("Tecnico nao responsavel por esta ordem");

            ordem.Finalizar();

            if (!OrdensExecutadas.Contains(ordem))
                OrdensExecutadas.Add(ordem);
        }

        public override string ToString()
        {
            return $"Tecnico {Id}: {Nome} | {Especialidade} | Registro: {RegistroProfissional} | OS executadas: {OrdensExecutadas.Count}";
        }
    }
}
