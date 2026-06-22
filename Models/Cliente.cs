using ServicosTecnicos.Enums;

namespace ServicosTecnicos.Models
{
    public class Cliente
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string Telefone { get; private set; }
        public string Endereco { get; private set; }
        public List<OrdemServico> Ordens { get; private set; }

        public Cliente(int id, string nome, string email, string telefone, string endereco)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome obrigatorio");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email obrigatorio");

            if (!email.ToLower().EndsWith("@gmail.com"))
                throw new ArgumentException("Email deve ser do dominio @gmail.com");

            if (string.IsNullOrWhiteSpace(telefone) || telefone.Length < 10)
                throw new ArgumentException("Telefone deve ter pelo menos 10 digitos");

            if (string.IsNullOrWhiteSpace(endereco))
                throw new ArgumentException("Endereco obrigatorio");

            Id = id;
            Nome = nome;
            Email = email;
            Telefone = telefone;
            Endereco = endereco;
            Ordens = new List<OrdemServico>();
        }

        public OrdemServico AbrirOrdem(Servico servico)
        {
            if (servico == null)
                throw new ArgumentNullException(nameof(servico));

            var ordem = new OrdemServico(Ordens.Count + 1, this, servico);
            Ordens.Add(ordem);
            return ordem;
        }

        public List<OrdemServico> ObterOrdensAbertas()
        {
            return Ordens.Where(o => o.Status == StatusOrdem.Aberta).ToList();
        }

        public override string ToString()
        {
            return $"Cliente {Id}: {Nome} | {Email} | {Telefone} | Ordens: {Ordens.Count}";
        }
    }
}
