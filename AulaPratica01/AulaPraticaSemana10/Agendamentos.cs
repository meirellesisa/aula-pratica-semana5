namespace AulaPratica01.AulaPraticaSemana10
{
    public class Agendamentos
    {
        public static void Executar()
        {
            var executando = true;

            var nomeCliente = "";
            List<string> agendamentos = [];

            while (executando)
            {
                Console.WriteLine();
                Console.WriteLine("===== SISTEMA DE AGENDAMENTO =====");
                Console.WriteLine("1 - Cadastrar cliente");
                Console.WriteLine("2 - Agendar atendimento");
                Console.WriteLine("3 - Listar agendamentos");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha uma opção: ");

                var opcaoValida = int.TryParse(Console.ReadLine(), out int opcao);

                if (!opcaoValida)
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                try
                {
                    switch (opcao)
                    {
                        case 1:
                            Console.Write("Nome: ");
                            var nome = Console.ReadLine() ?? "";

                            nome = nome.Trim();

                            if (nome.Length < 3)
                                throw new Exception("O nome precisa ter pelo menos 3 caracteres.");

                            nome = nome.Substring(0, 1).ToUpper() + nome.Substring(1).ToLower();

                            Console.Write("Email: ");
                            var email = Console.ReadLine() ?? "";

                            email = email.Trim().ToLower();

                            if(!email.Contains("@") || !email.EndsWith(".com"))
                            {
                                throw new Exception("Email inválido.");
                            }

                            Console.Write("Telefone: ");
                            var telefone = Console.ReadLine() ?? "";

                            telefone = telefone.Trim();

                            telefone = telefone.Replace("(", "")
                                               .Replace(")", "")
                                               .Replace("-", "")
                                               .Replace(" ", "");

                            if (telefone.Length < 10)
                                throw new Exception("Telefone inválido.");


                            Console.Write("Senha: ");
                            var senha = Console.ReadLine() ?? "";

                            if (senha.Length < 6)
                                throw new Exception("A senha precisa ter no mínimo 6 caracteres.");


                            nomeCliente = nome;
                            Console.WriteLine("Cliente cadastrado com sucesso!");
                            Console.WriteLine($"Nome: {nome}");
                            Console.WriteLine($"Email: {email}");
                            Console.WriteLine($"Telefone: {telefone}");

                            break;

                        case 2:

                            if (string.IsNullOrEmpty(nomeCliente))
                                throw new Exception("Cadastre um cliente antes de agendar.");

                            Console.Write("Digite a data e a hora do atendimento: ");
                            Console.WriteLine("Exemplo: 20/07/2026 14:30");
                            var dataDigitada = Console.ReadLine();

                            var dataValida = DateTime.TryParse(dataDigitada, out DateTime dataAtendimento);

                            if (!dataValida)
                                throw new Exception("Data inválida.");

                            if (dataAtendimento < DateTime.Now)
                                throw new Exception("Não é possivel agendar uma data no passado.");

                            if (dataAtendimento.DayOfWeek == DayOfWeek.Sunday)
                                throw new Exception("Não é permitido agendar aos Domingos.");

                            var agendamento = $"Cliente {nomeCliente} | Agendada dia {dataAtendimento}";

                            agendamentos.Add(agendamento);

                            Console.WriteLine("Atendimento agendado com sucesso!");
                            Console.WriteLine($"Cliente: {nomeCliente}");
                            Console.WriteLine($"Data: {dataAtendimento}");
                            Console.WriteLine($"Dia da semana: {dataAtendimento.DayOfWeek}");
              
                            break;
                        case 3:

                            if (agendamentos.Count == 0)
                            {
                                Console.WriteLine("Nenhum agendamento cadastrado.");
                                break;
                            }

                            Console.WriteLine("===== AGENDAMENTOS =====");

                            foreach (var item in agendamentos)
                            {
                                Console.WriteLine(item);
                            }

                            break;

                        case 4:
                            executando = false;
                            Console.WriteLine("Sistema encerrado.");
                            break;

                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }

        }
    }
}
