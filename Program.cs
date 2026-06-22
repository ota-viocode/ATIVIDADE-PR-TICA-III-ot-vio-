using ServicosTecnicos.Enums;
using ServicosTecnicos.Models;
using ServicosTecnicos.Services;

namespace ServicosTecnicos
{
    class Program
    {
        static Empresa _empresa = new Empresa();

        static void Main(string[] args)
        {
            bool executando = true;

            while (executando)
            {
                Console.Clear();
                ExibirCabecalho();
                ExibirMenu();

                string opcao = Console.ReadLine();

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            CadastrarCliente();
                            break;
                        case "2":
                            CadastrarTecnico();
                            break;
                        case "3":
                            AbrirOrdemManutencao();
                            break;
                        case "4":
                            AbrirOrdemInstalacao();
                            break;
                        case "5":
                            AbrirOrdemSuporte();
                            break;
                        case "6":
                            AtribuirTecnico();
                            break;
                        case "7":
                            FinalizarOrdem();
                            break;
                        case "8":
                            CancelarOrdem();
                            break;
                        case "9":
                            ListarClientes();
                            break;
                        case "10":
                            ListarTecnicos();
                            break;
                        case "11":
                            ListarOrdens();
                            break;
                        case "12":
                            ExibirDetalhesOrdem();
                            break;
                        case "0":
                            executando = false;
                            break;
                        default:
                            Console.WriteLine("\nOpcao invalida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro: {ex.Message}");
                }

                if (executando)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static void ExibirCabecalho()
        {
            Console.WriteLine("============================================");
            Console.WriteLine("   SERVICOS TECNICOS - POO II");
            Console.WriteLine("============================================");
        }

        static void ExibirMenu()
        {
            Console.WriteLine("\n1  - Cadastrar Cliente");
            Console.WriteLine("2  - Cadastrar Tecnico");
            Console.WriteLine("3  - Abrir Ordem (Manutencao)");
            Console.WriteLine("4  - Abrir Ordem (Instalacao)");
            Console.WriteLine("5  - Abrir Ordem (Suporte)");
            Console.WriteLine("6  - Atribuir Tecnico e Iniciar Execucao");
            Console.WriteLine("7  - Finalizar Ordem de Servico");
            Console.WriteLine("8  - Cancelar Ordem de Servico");
            Console.WriteLine("9  - Listar Clientes");
            Console.WriteLine("10 - Listar Tecnicos");
            Console.WriteLine("11 - Listar Ordens de Servico");
            Console.WriteLine("12 - Exibir Detalhes da Ordem");
            Console.WriteLine("0  - Sair");
            Console.Write("\nEscolha uma opcao: ");
        }

        static void CadastrarCliente()
        {
            Console.Write("\nNome: ");
            string nome = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Telefone (somente numeros, DDD + numero): ");
            string telefone = Console.ReadLine();

            Console.Write("Endereco: ");
            string endereco = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(email) || !email.ToLower().EndsWith("@gmail.com"))
            {
                Console.WriteLine("\nErro: Email invalido! Use um email @gmail.com");
                return;
            }

            if (string.IsNullOrWhiteSpace(telefone) || telefone.Length < 10)
            {
                Console.WriteLine("\nErro: Telefone deve ter pelo menos 10 digitos (DDD + numero)");
                return;
            }

            var cliente = _empresa.CadastrarCliente(nome, email, telefone, endereco);
            Console.WriteLine($"\nCliente cadastrado! ID: {cliente.Id}");
        }

        static void CadastrarTecnico()
        {
            Console.Write("\nNome: ");
            string nome = Console.ReadLine();

            Console.Write("Especialidade: ");
            string especialidade = Console.ReadLine();

            Console.Write("Registro Profissional: ");
            string registro = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(especialidade) || string.IsNullOrWhiteSpace(registro))
            {
                Console.WriteLine("\nErro: Todos os campos sao obrigatorios");
                return;
            }

            var tecnico = _empresa.CadastrarTecnico(nome, especialidade, registro);
            Console.WriteLine($"\nTecnico cadastrado! ID: {tecnico.Id}");
        }

        static void AbrirOrdemManutencao()
        {
            Console.Write("\nID do cliente: ");
            int idCliente = int.Parse(Console.ReadLine());

            Console.Write("Descricao: ");
            string descricao = Console.ReadLine();

            Console.Write("Equipamento: ");
            string equipamento = Console.ReadLine();

            Console.Write("Categoria (Preventiva/Corretiva): ");
            string categoria = Console.ReadLine();

            var servico = _empresa.CriarManutencao(descricao, equipamento, categoria);
            var ordem = _empresa.AbrirOrdem(idCliente, servico);
            Console.WriteLine($"\nOrdem aberta! ID: {ordem.Id} | Valor previsto: R$ {servico.CalcularValor():F2}");
        }

        static void AbrirOrdemInstalacao()
        {
            Console.Write("\nID do cliente: ");
            int idCliente = int.Parse(Console.ReadLine());

            Console.Write("Descricao: ");
            string descricao = Console.ReadLine();

            Console.Write("Quantidade de pontos: ");
            int pontos = int.Parse(Console.ReadLine());

            Console.Write("Local da instalacao: ");
            string local = Console.ReadLine();

            var servico = _empresa.CriarInstalacao(descricao, pontos, local);
            var ordem = _empresa.AbrirOrdem(idCliente, servico);
            Console.WriteLine($"\nOrdem aberta! ID: {ordem.Id} | Valor previsto: R$ {servico.CalcularValor():F2}");
        }

        static void AbrirOrdemSuporte()
        {
            Console.Write("\nID do cliente: ");
            int idCliente = int.Parse(Console.ReadLine());

            Console.Write("Descricao: ");
            string descricao = Console.ReadLine();

            Console.Write("Horas contratadas: ");
            int horas = int.Parse(Console.ReadLine());

            Console.Write("Nivel (Basico/Avancado): ");
            string nivel = Console.ReadLine();

            var servico = _empresa.CriarSuporte(descricao, horas, nivel);
            var ordem = _empresa.AbrirOrdem(idCliente, servico);
            Console.WriteLine($"\nOrdem aberta! ID: {ordem.Id} | Valor previsto: R$ {servico.CalcularValor():F2}");
        }

        static void AtribuirTecnico()
        {
            Console.Write("\nID da ordem: ");
            int idOrdem = int.Parse(Console.ReadLine());

            var ordem = _empresa.BuscarOrdemPorId(idOrdem);
            if (ordem == null)
            {
                Console.WriteLine("\nOrdem nao encontrada.");
                return;
            }

            if (ordem.Status != StatusOrdem.Aberta)
            {
                Console.WriteLine($"\nOrdem nao esta aberta. Status atual: {ordem.Status}");
                return;
            }

            Console.Write("ID do tecnico: ");
            int idTecnico = int.Parse(Console.ReadLine());

            _empresa.AtribuirTecnico(idTecnico, ordem);
            Console.WriteLine("\nTecnico atribuido e execucao iniciada!");
        }

        static void FinalizarOrdem()
        {
            Console.Write("\nID da ordem: ");
            int idOrdem = int.Parse(Console.ReadLine());

            var ordem = _empresa.BuscarOrdemPorId(idOrdem);
            if (ordem == null)
            {
                Console.WriteLine("\nOrdem nao encontrada.");
                return;
            }

            if (ordem.Status != StatusOrdem.EmExecucao)
            {
                Console.WriteLine($"\nOrdem nao esta em execucao. Status atual: {ordem.Status}");
                return;
            }

            _empresa.FinalizarOrdem(ordem);
            Console.WriteLine($"\nOrdem finalizada! Valor a pagar: R$ {ordem.Valor:F2}");
        }

        static void CancelarOrdem()
        {
            Console.Write("\nID da ordem: ");
            int idOrdem = int.Parse(Console.ReadLine());

            var ordem = _empresa.BuscarOrdemPorId(idOrdem);
            if (ordem == null)
            {
                Console.WriteLine("\nOrdem nao encontrada.");
                return;
            }

            _empresa.CancelarOrdem(ordem);
            Console.WriteLine("\nOrdem cancelada.");
        }

        static void ListarClientes()
        {
            var clientes = _empresa.ListarClientes();
            if (clientes.Count == 0)
            {
                Console.WriteLine("\nNenhum cliente cadastrado.");
                return;
            }

            Console.WriteLine("\n--- Clientes ---");
            foreach (var c in clientes)
                Console.WriteLine(c);
        }

        static void ListarTecnicos()
        {
            var tecnicos = _empresa.ListarTecnicos();
            if (tecnicos.Count == 0)
            {
                Console.WriteLine("\nNenhum tecnico cadastrado.");
                return;
            }

            Console.WriteLine("\n--- Tecnicos ---");
            foreach (var t in tecnicos)
                Console.WriteLine(t);
        }

        static void ListarOrdens()
        {
            var ordens = _empresa.ListarOrdens();
            if (ordens.Count == 0)
            {
                Console.WriteLine("\nNenhuma ordem cadastrada.");
                return;
            }

            Console.WriteLine("\n--- Ordens de Servico ---");
            foreach (var o in ordens)
                Console.WriteLine(o);
        }

        static void ExibirDetalhesOrdem()
        {
            Console.Write("\nID da ordem: ");
            int idOrdem = int.Parse(Console.ReadLine());

            var ordem = _empresa.BuscarOrdemPorId(idOrdem);
            if (ordem == null)
            {
                Console.WriteLine("\nOrdem nao encontrada.");
                return;
            }

            Console.WriteLine("\n=== Detalhes da Ordem ===");
            Console.WriteLine(ordem);
            Console.WriteLine($"Servico: {ordem.Servico.ExibirResumo()}");
            Console.WriteLine($"Forma de execucao: {ordem.Servico.ObterFormaExecucao()}");

            if (ordem.Tecnico != null)
                Console.WriteLine($"Tecnico: {ordem.Tecnico.Nome} - {ordem.Tecnico.Especialidade}");

            if (ordem.DataFinalizacao.HasValue)
                Console.WriteLine($"Finalizada em: {ordem.DataFinalizacao:dd/MM/yyyy HH:mm}");
        }
    }
}
