using ServicosTecnicos.Enums;
using ServicosTecnicos.Models;

namespace ServicosTecnicos.Services
{
    public class Empresa
    {
        private List<Cliente> _clientes;
        private List<Tecnico> _tecnicos;
        private List<OrdemServico> _ordens;
        private int _proximoIdCliente;
        private int _proximoIdTecnico;
        private int _proximoIdServico;

        public Empresa()
        {
            _clientes = new List<Cliente>();
            _tecnicos = new List<Tecnico>();
            _ordens = new List<OrdemServico>();
            _proximoIdCliente = 1;
            _proximoIdTecnico = 1;
            _proximoIdServico = 1;
        }

        public Cliente CadastrarCliente(string nome, string email, string telefone, string endereco)
        {
            if (_clientes.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Email ja cadastrado");

            var cliente = new Cliente(_proximoIdCliente++, nome, email, telefone, endereco);
            _clientes.Add(cliente);
            return cliente;
        }

        public Tecnico CadastrarTecnico(string nome, string especialidade, string registroProfissional)
        {
            if (_tecnicos.Any(t => t.RegistroProfissional.Equals(registroProfissional, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Registro profissional ja cadastrado");

            var tecnico = new Tecnico(_proximoIdTecnico++, nome, especialidade, registroProfissional);
            _tecnicos.Add(tecnico);
            return tecnico;
        }

        public Manutencao CriarManutencao(string descricao, string equipamento, string categoria)
        {
            return new Manutencao(_proximoIdServico++, descricao, equipamento, categoria);
        }

        public Instalacao CriarInstalacao(string descricao, int pontos, string local)
        {
            return new Instalacao(_proximoIdServico++, descricao, pontos, local);
        }

        public Suporte CriarSuporte(string descricao, int horas, string nivel)
        {
            return new Suporte(_proximoIdServico++, descricao, horas, nivel);
        }

        public OrdemServico AbrirOrdem(int idCliente, Servico servico)
        {
            var cliente = BuscarClientePorId(idCliente);
            if (cliente == null)
                throw new InvalidOperationException("Cliente nao encontrado");

            var ordem = cliente.AbrirOrdem(servico);
            _ordens.Add(ordem);
            return ordem;
        }

        public void AtribuirTecnico(int idTecnico, OrdemServico ordem)
        {
            var tecnico = BuscarTecnicoPorId(idTecnico);
            if (tecnico == null)
                throw new InvalidOperationException("Tecnico nao encontrado");

            tecnico.ExecutarOrdem(ordem);
        }

        public void FinalizarOrdem(OrdemServico ordem)
        {
            if (ordem.Tecnico == null)
                throw new InvalidOperationException("Ordem sem tecnico atribuido");

            ordem.Tecnico.FinalizarOrdem(ordem);
        }

        public void CancelarOrdem(OrdemServico ordem)
        {
            ordem.Cancelar();
        }

        public List<Cliente> ListarClientes() => _clientes.ToList();
        public List<Tecnico> ListarTecnicos() => _tecnicos.ToList();
        public List<OrdemServico> ListarOrdens() => _ordens.ToList();

        public Cliente BuscarClientePorId(int id) => _clientes.FirstOrDefault(c => c.Id == id);
        public Tecnico BuscarTecnicoPorId(int id) => _tecnicos.FirstOrDefault(t => t.Id == id);
        public OrdemServico BuscarOrdemPorId(int id) => _ordens.FirstOrDefault(o => o.Id == id);
    }
}
